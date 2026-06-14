using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using System.Web.UI.DataVisualization.Charting;
using System.IO;
using Ionic.Zip;
using APCWeb.Classes;
using System.Web.UI.HtmlControls;

namespace APCWeb.Admin
{
    public partial class ScenariosAnalysis : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        string UploadPath = System.Configuration.ConfigurationManager.AppSettings["UploadPath"].ToString() + "RealtimeData/";
        const int gLoopDays = 7;
        const string SevenDayAverage = "7 Day Average";
        const string MonthToDateAverage = "Month-To-Date Average";

        DateTime dfrom;
        DateTime dto;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;
        int stationID = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HttpContext.Current.Response.Clear();

                //if send url
                if (Request.QueryString["from"] != null)
                {
                    try
                    {
                        txtFrom.Text = DateTime.Now.ToString(Request.QueryString["from"].ToString());
                    }
                    catch
                    {
                        txtFrom.Text = DateTime.Now.ToString(CommonLib.gFormatDate);
                    }
                }
                else
                {
                    txtFrom.Text = DateTime.Now.ToString(CommonLib.gFormatDate);
                }

                LoadStationList();

                try
                {
                    stationID = int.Parse(lstStation.SelectedValue);
                    BindData(stationID);
                    LoadChartData(stationID);
                }
                catch
                {

                }
            }
        }


        private void LoadStationList()
        {
            //lstParams.Items.Clear();
            string query = @"SELECT ID,Name FROM [Stations]";
            DataTable table = new DataTable();
            table = objDB.AddDataset(constr, query, "Location").Tables[0];
            lstStation.DataSource = table;
            lstStation.DataBind();

            //set default
            lstStation.SelectedValue = "18"; //BUOY
        }

        private void BindData(int stationID)
        {
            DataTable dtTemp;
            DataTable dtRet = new DataTable("ScenarioSummary");
            DataRow dr;
            bool addRow;
            string fieldName;
            string tableName;
            double valueTmp = 0;

            try
            {
                query = string.Format(@"select ID,[Name],[FieldName],[TableName],[IsUsed],MinVal,MaxVal,ParID from [Stations]
                                        where IsUsed=1 and FieldName<>'' and TableName<>'' and ID={0}", stationID);
                DataTable dtStation = objDB.AddDataset(constr, query, "Stations").Tables[0];

                if (dtStation.Rows.Count > 0)
                {

                    fieldName = dtStation.Rows[0]["FieldName"].ToString();
                    tableName = dtStation.Rows[0]["TableName"].ToString();

                    //convert utc time
                    int iHour = 0;
                    string strUTC = "UTC";
                    if (rdTimeCST.Checked)
                    {
                        iHour = APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.CST);
                        strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                    }
                    else if (rdTimeCDT.Checked)
                    {
                        iHour = APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.DST);
                        strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                    }

                    DataColumn dc = new DataColumn("Date", typeof(String));
                    dtRet.Columns.Add(dc);

                    dc = new DataColumn("Observed Data", typeof(Double));
                    dtRet.Columns.Add(dc);

                    dc = new DataColumn("Real-time Model", typeof(Double));
                    dtRet.Columns.Add(dc);

                    query = string.Format(@" SELECT t1.ID,case  
                                                when t2.Description ='Unit Commitment' then 'Unit Commitment (' + CONVERT(CHAR(5),t1.LaunchedAt, 114) + ')'
                                                else t2.Description  + ' (' + CONVERT(CHAR(5),t1.LaunchedAt, 114) + ')'
                                                end as Description    
                                             FROM ScenarioLaunch t1,
                                                (select 0 as ID,0 as Name,'Unit Commitment' as Description from ScenarioList
                                                union
                                                select ID,Name,Description from ScenarioList) t2
                                                WHERE t1.ScenarioID=t2.ID and t1.status=6 and t1.StartTime='{0}'
                                             ORDER BY t1.ScenarioID", txtFrom.Text);

                    DataTable dtScenario = objDB.AddDataset(constr, query, "Scenario").Tables[0];
                    for (int i = 0; i < dtScenario.Rows.Count; i++)
                    {
                        dc = new DataColumn("R" + dtScenario.Rows[i]["ID"].ToString(), typeof(Double));
                        dtRet.Columns.Add(dc);
                    }

                    dfrom = DateTime.Parse(txtFrom.Text).AddDays(-gLoopDays);
                    dto = DateTime.Parse(txtFrom.Text).AddDays(gLoopDays);

                    DateTime dto_realtime = DateTime.Parse(txtFrom.Text);

                    while (dfrom <= dto)
                    {
                        addRow = false;
                        dr = dtRet.NewRow();
                        dr["Date"] = dfrom.ToString("yyyy-MM-dd");

                        if (dfrom < dto_realtime)
                        {
                            //1.Get real-time
                            query = string.Format(@"SELECT dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0) AS UTC, Avg({1}) Value
                                                    FROM {2}
                                                    where {1} is not null and {1} not in (-99,-999,-9999) and (dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0)= '{3}')
                                                    GROUP BY dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0)
                                                    ", iHour, fieldName, tableName, dfrom.ToString(CommonLib.gFormatDatetime));
                            dtTemp = objDB.AddDataset(constr, query, "Realtime").Tables[0];
                            if (dtTemp.Rows.Count > 0)
                            {
                                valueTmp = double.Parse(dtTemp.Rows[0][1].ToString());
                                dr["Observed Data"] = Math.Round(valueTmp, 2);  //Math.Round((double)dtTemp.Rows[0][1], 2);
                                addRow = true;
                            }

                            //2.Get model 
                            query = string.Format(@"SELECT   dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0) AS UTC, Avg(Value) Value
                                                FROM  Output_RT
                                                where ID={1} and Value is not null and Value not in (-99,-999,-9999) and dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0)= '{2}'
                                                GROUP BY dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0) 
                                                    ", iHour, stationID, dfrom.ToString(CommonLib.gFormatDatetime));
                            dtTemp = objDB.AddDataset(constr, query, "Model").Tables[0];
                            if (dtTemp.Rows.Count > 0)
                            {
                                valueTmp = double.Parse(dtTemp.Rows[0][1].ToString());
                                dr["Real-time Model"] = Math.Round(valueTmp, 2);
                                addRow = true;
                            }
                        }

                        if (dfrom >= dto_realtime)
                        {
                            //3.Get scenario
                            //3.1 Scenario 0

                            //3.2 Scenario Builder
                            for (int i = 0; i < dtScenario.Rows.Count; i++)
                            {
                                query = string.Format(@"SELECT   dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0) AS UTC, Avg(Value) Value
                                                FROM  Output_Scenario
                                                where ID={1} and Value is not null and Value not in (-99,-999,-9999) and dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0)= '{2}' and ScenarioLaunchID={3}
                                                GROUP BY dateadd(d, datediff(d,0, DATEADD(HOUR,{0},UTC)), 0) 
                                                    ", iHour, stationID, dfrom.ToString(CommonLib.gFormatDatetime), dtScenario.Rows[i]["ID"].ToString());
                                dtTemp = objDB.AddDataset(constr, query, "Scenario" + (i + 1)).Tables[0];
                                if (dtTemp.Rows.Count > 0)
                                {
                                    valueTmp = double.Parse(dtTemp.Rows[0][1].ToString());
                                    dr["R" + dtScenario.Rows[i]["ID"].ToString()] = Math.Round(valueTmp, 2); //Math.Round((double)dtTemp.Rows[0][1], 2);
                                    addRow = true;
                                }
                            }
                        }

                        if (addRow)
                        {
                            dtRet.Rows.Add(dr);
                        }
                        //else
                        //{
                        //    dtRet.Rows.Remove(dr);
                        //}

                        dfrom = dfrom.AddDays(1);
                    }

                    GetAvgReport(ref dtRet, fieldName, tableName, iHour, stationID, DateTime.Parse(txtFrom.Text), dtScenario);

                    grdSummary.DataSource = dtRet;
                    grdSummary.DataBind();
                    //grdSummary.Rows[gLoopDays].Font.Bold = true;
                    //grdSummary.Rows[gLoopDays+1].Font.Bold = true;

                    lblStatus.Visible = false;
                }

            }
            catch (Exception ex)
            {
                lblStatus.Visible = true;
                lblStatus.Text = ex.Message;
                lblStatus.Visible = true;
            }
        }

        private void GetAvgReport(ref DataTable dtRet, string fieldName, string tableName, Int32 iHour, Int32 stationID, DateTime reportDate, DataTable dtScenario)
        {
            DataTable dtTemp = new DataTable();
            DateTime dStart;
            DateTime dEnd;
            DataRow dr;
            double model_avg7days = 0;
            double model_avgMonths = 0;
            double scenario_avgMonth = 0;
            double valueTmp = 0;

            try
            {
                //I. 7 Day Average
                dr = dtRet.NewRow();
                dr["Date"] = SevenDayAverage;

                //1. Get avg realtime
                double realtime_avg7days = 0;
                double realtime_avgMonths = 0;
                //1.1 7days
                dStart = reportDate.AddDays(-gLoopDays);
                dStart = new DateTime(dStart.Year, dStart.Month, dStart.Day, 0, 0, 0);
                dEnd = reportDate.AddDays(-1);
                dEnd = new DateTime(reportDate.Year, reportDate.Month, reportDate.Day, 23, 59, 59);
                query = string.Format(@"SELECT Avg({0}) Avg7days
                                    FROM {1}
                                    where {0} is not null and {0} not in (-99,-999,-9999) 
                                    and (DATEADD(HOUR,{2},UTC) between '{3}' and '{4}')"
                                        , fieldName, tableName, iHour, dStart.ToString(CommonLib.gFormatDatetime), dEnd.ToString(CommonLib.gFormatDatetime));
                dtTemp = objDB.AddDataset(constr, query, "Realtime7days").Tables[0];
                if (dtTemp.Rows.Count > 0)
                {
                    if ((dtTemp.Rows[0][0]).ToString() != "")
                    {
                        valueTmp = double.Parse(dtTemp.Rows[0][0].ToString());
                        realtime_avg7days = Math.Round(valueTmp, 2);
                        dr["Observed Data"] = realtime_avg7days;
                    }
                }
                //1.2 months
                dEnd = reportDate.AddDays(-1);
                dStart = new DateTime(dEnd.Year, dEnd.Month, 1, 0, 0, 0);
                dEnd = new DateTime(dEnd.Year, dEnd.Month, dEnd.Day, 23, 59, 59);
                query = string.Format(@"SELECT Avg({0}) months
                                    FROM {1}
                                    where {0} is not null and {0} not in (-99,-999,-9999) 
                                    and (DATEADD(HOUR,{2},UTC) between '{3}' and '{4}')"
                                      , fieldName, tableName, iHour, dStart.ToString(CommonLib.gFormatDatetime), dEnd.ToString(CommonLib.gFormatDatetime));
                dtTemp = objDB.AddDataset(constr, query, "Realtime7days").Tables[0];
                if (dtTemp.Rows.Count > 0)
                {
                    if ((dtTemp.Rows[0][0]).ToString() != "")
                    {
                        valueTmp = double.Parse(dtTemp.Rows[0][0].ToString());
                        realtime_avgMonths = Math.Round(valueTmp, 2);
                    }
                }

                //2. Get avg model
                //1.1 7days
                dStart = reportDate.AddDays(-gLoopDays);
                dStart = new DateTime(dStart.Year, dStart.Month, dStart.Day, 0, 0, 0);
                dEnd = reportDate.AddDays(-1);
                dEnd = new DateTime(reportDate.Year, reportDate.Month, reportDate.Day, 23, 59, 59);
                query = string.Format(@"SELECT Avg(Value) Avg7days
                                    FROM  Output_RT
                                    where ID={0} and Value is not null and Value not in (-99,-999,-9999)
                                    and (DATEADD(HOUR,{1},UTC) between '{2}' and '{3}')"
                                        , stationID, iHour, dStart.ToString(CommonLib.gFormatDatetime), dEnd.ToString(CommonLib.gFormatDatetime));
                dtTemp = objDB.AddDataset(constr, query, "Realtime7days").Tables[0];
                if (dtTemp.Rows.Count > 0)
                {
                    if ((dtTemp.Rows[0][0]).ToString() != "")
                    {
                        valueTmp = double.Parse(dtTemp.Rows[0][0].ToString());
                        model_avg7days = Math.Round(valueTmp, 2);
                        dr["Real-time Model"] = model_avg7days;
                    }
                }
                //1.2 months
                dEnd = reportDate.AddDays(-1);
                dStart = new DateTime(dEnd.Year, dEnd.Month, 1, 0, 0, 0);
                dEnd = new DateTime(dEnd.Year, dEnd.Month, dEnd.Day, 23, 59, 59);
                query = string.Format(@"SELECT Avg(Value) months
                                    FROM  Output_RT
                                    where ID={0} and Value is not null and Value not in (-99,-999,-9999)
                                    and (DATEADD(HOUR,{1},UTC) between '{2}' and '{3}')"
                                        , stationID, iHour, dStart.ToString(CommonLib.gFormatDatetime), dEnd.ToString(CommonLib.gFormatDatetime));
                dtTemp = objDB.AddDataset(constr, query, "Realtime7days").Tables[0];
                if (dtTemp.Rows.Count > 0)
                {
                    if ((dtTemp.Rows[0][0]).ToString() != "")
                    {
                        valueTmp = double.Parse(dtTemp.Rows[0][0].ToString());
                        model_avgMonths = Math.Round(valueTmp, 2);
                    }
                }

                //3. Get avg Scenario
                dStart = reportDate;
                dStart = new DateTime(dStart.Year, dStart.Month, dStart.Day, 0, 0, 0);
                dEnd = reportDate.AddDays(gLoopDays);
                dEnd = new DateTime(dEnd.Year, dEnd.Month, dEnd.Day, 23, 59, 59);

                for (int i = 0; i < dtScenario.Rows.Count; i++)
                {
                    //                    query = string.Format(@"SELECT Avg(Value) Avg7days
                    //                                        FROM  Output_Scenario
                    //                                        where ID={0} and Value is not null and Value not in (-99,-999,-9999)
                    //                                        and (DATEADD(HOUR,{1},UTC) between '{2}' and '{3}')
                    //                                        and ScenarioLaunchID={4}"
                    //                                        , stationID, iHour, dStart.ToString(CommonLib.gFormatDatetime), dEnd.ToString(CommonLib.gFormatDatetime)
                    //                                        ,dtScenario.Rows[i]["ID"].ToString());
                    query = @"SELECT AVG(AvgDay) Avg7days FROM
                                (
                                select dateadd(d, datediff(d,0, DATEADD(HOUR,{1},UTC)), 0) UTC, Avg(Value) AvgDay
                                from  Output_Scenario
                                where ID={0} and Value is not null and Value not in (-99,-999,-9999)
                                and (DATEADD(HOUR,{1},UTC) between '{2}' and '{3}')
                                and ScenarioLaunchID={4}
                                group by dateadd(d, datediff(d,0, DATEADD(HOUR,{1},UTC)), 0)
                                ) A";


                    query = string.Format(query
                                        , stationID, iHour, dStart.ToString(CommonLib.gFormatDatetime), dEnd.ToString(CommonLib.gFormatDatetime)
                                        , dtScenario.Rows[i]["ID"].ToString());

                    dtTemp = objDB.AddDataset(constr, query, "Scenario" + (i + 1)).Tables[0];
                    if (dtTemp.Rows.Count > 0)
                    {
                        if ((dtTemp.Rows[0][0]).ToString() != "")
                        {
                            valueTmp = double.Parse(dtTemp.Rows[0][0].ToString());
                            dr["R" + dtScenario.Rows[i]["ID"].ToString()] = Math.Round(valueTmp, 2);
                        }
                    }
                }
                dtRet.Rows.Add(dr);


                //II. Month-To-Date Average
                dr = dtRet.NewRow();
                dr["Date"] = MonthToDateAverage;
                dr["Observed Data"] = realtime_avgMonths;
                dr["Real-time Model"] = model_avgMonths;

                //add avg months for scenario
                dEnd = reportDate.AddDays(gLoopDays);
                dStart = new DateTime(dEnd.Year, dEnd.Month, 1, 0, 0, 0);
                dEnd = new DateTime(dEnd.Year, dEnd.Month, dEnd.Day, 23, 59, 59);

                for (int i = 0; i < dtScenario.Rows.Count; i++)
                {
                    query = @"SELECT AVG(AvgDay) AvgMonth FROM
                                (
                                select dateadd(d, datediff(d,0, DATEADD(HOUR,{1},UTC)), 0) UTC, Avg(Value) AvgDay
                                from  Output_Scenario
                                where ID={0} and Value is not null and Value not in (-99,-999,-9999)
                                and (DATEADD(HOUR,{1},UTC) between '{2}' and '{3}')
                                and ScenarioLaunchID={4}
                                group by dateadd(d, datediff(d,0, DATEADD(HOUR,{1},UTC)), 0)
                                ) A";


                    query = string.Format(query
                                        , stationID, iHour, dStart.ToString(CommonLib.gFormatDatetime), dEnd.ToString(CommonLib.gFormatDatetime)
                                        , dtScenario.Rows[i]["ID"].ToString());
                    dtTemp = objDB.AddDataset(constr, query, "Scenario" + (i + 1)).Tables[0];
                    if (dtTemp.Rows.Count > 0)
                    {
                        if ((dtTemp.Rows[0][0]).ToString() != "")
                        {
                            if (reportDate.AddDays(-1).Month == dEnd.Month)
                            {
                                scenario_avgMonth = (model_avgMonths * reportDate.AddDays(-1).Day + Math.Round((double)dtTemp.Rows[0][0], 2) * gLoopDays) / (reportDate.AddDays(-1).Day + gLoopDays);
                                dr["R" + dtScenario.Rows[i]["ID"].ToString()] = Math.Round(scenario_avgMonth, 2);
                            }
                            else
                            {
                                valueTmp = double.Parse(dtTemp.Rows[0][0].ToString());
                                dr["R" + dtScenario.Rows[i]["ID"].ToString()] = Math.Round(valueTmp, 2);
                            }
                        }
                    }
                }

                dtRet.Rows.Add(dr);
            }
            catch (Exception ex)
            {
                lblStatus.Visible = true;
                lblStatus.Text = ex.Message;
                lblStatus.Visible = true;
            }
        }

        private bool ListItemChecked(string value)
        {
            bool bChecked = false;
            foreach (System.Web.UI.WebControls.ListItem li in cblSubTitle.Items)
            {
                if (li.Selected)
                {
                    if (li.Value == value)
                    {
                        bChecked = true;
                        break;
                    }
                }
            }
            return bChecked;
        }

        private void LoadChartData(int stationID, bool bRefresh = false)
        {
            string header;
            string query;
            string paramType;
            string AxisYTitle;
            string timeType = "Date (UTC)";
            string fieldName;
            string tableName;
            string strUTC;
            int iHour = 0;
            int ParID = 0;
            int i = 0;
            string SerieName = "";
            string strSubTitle = "";

            try
            {
                query = string.Format(@"select ID,[Name],[FieldName],[TableName],[IsUsed],MinVal,MaxVal,ParID from [Stations]
                                        where IsUsed=1 and FieldName<>'' and TableName<>'' and ID={0}", stationID);
                DataTable dtStation = objDB.AddDataset(constr, query, "Stations").Tables[0];

                if (dtStation.Rows.Count > 0)
                {
                    ParID = int.Parse(dtStation.Rows[0]["ParID"].ToString());

                    // Get some caption for interface
                    header = "";
                    paramType = "";
                    AxisYTitle = "";
                    if (ParID == (int)CommonLib.Calibration.WaterSurface)
                    {
                        paramType = "Water level";
                        AxisYTitle = "Water Elevation (ft)";
                    }
                    else if (ParID == (int)CommonLib.Calibration.WaterTemperature)
                    {
                        paramType = "Temperature";
                        AxisYTitle = "Temperature (Deg. F)";
                    }

                    if (rdDaily.Checked)
                    {
                        paramType = "Daily average " + paramType;
                    }

                    //for Realtime
                    dto = DateTime.Parse(txtFrom.Text + " 23:59:59").AddDays(-1);
                    dfrom = DateTime.Parse(txtFrom.Text + " 00:00:00").AddDays(-7);

                    //convert utc time
                    strUTC = "UTC";
                    if (rdTimeCST.Checked)
                    {
                        iHour = APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.CST);
                        strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                        timeType = "Date (CST)";
                    }
                    else if (rdTimeCDT.Checked)
                    {
                        iHour = APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.DST);
                        strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                        timeType = "Date (CDT)";
                    }

                    // Chart Setting 

                    Chart1.ChartAreas["ChartAreas1"].AxisX.Title = timeType;

                    Chart1.ChartAreas["ChartAreas1"].AxisY.Title = AxisYTitle;

                    if (dto.Subtract(dfrom).Days < 3)
                    {
                        Chart1.ChartAreas["ChartAreas1"].AxisX.LabelStyle.Format = "yyyy-MM-dd HH:mm";
                    }
                    else
                    {
                        Chart1.ChartAreas["ChartAreas1"].AxisX.LabelStyle.Format = "yyyy-MM-dd";
                    }

                    header = dtStation.Rows[0]["Name"].ToString();
                    fieldName = dtStation.Rows[0]["FieldName"].ToString();
                    tableName = dtStation.Rows[0]["TableName"].ToString();

                    //0. Format Chart
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Minimum = int.Parse(dtStation.Rows[0]["MinVal"].ToString());
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Maximum = int.Parse(dtStation.Rows[0]["MaxVal"].ToString());


                    //Chart1.Titles["Title1"].Text =header + " " + paramType + " Model Results - Scenario Predictions (" + DateTime.Parse(txtFrom.Text).ToString("MMM dd") + " - " + DateTime.Parse(txtTo.Text).ToString("MMM dd") +")" ;
                    txtTitle.Text = header + " " + paramType + " Model Results - Scenario Predictions (" + DateTime.Parse(txtFrom.Text).ToString("MMM dd") + " - " + DateTime.Parse(txtFrom.Text).AddDays(gLoopDays).ToString("MMM dd") + ")";

                    if (!bRefresh)
                    {
                        cblSubTitle.Items.Clear();
                    }

                    //1. Bind Observed data
                    if (!bRefresh)
                    {
                        cblSubTitle.Items.Add(new System.Web.UI.WebControls.ListItem("    Observed data", "1"));
                        cblSubTitle.Items[cblSubTitle.Items.Count-1].Selected = true;
                    }

                    if (!bRefresh || ListItemChecked("1"))
                    {
                        if (rdDaily.Checked)
                        {
                            query = string.Format(@"SELECT CAST(CAST(DATEPART(year, {4}) AS varchar(10)) + '-' + CAST(DATEPART(month, {4}) AS varchar(10)) 
                                                    + '-' + CAST(DATEPART(day, {4}) AS varchar(10)) + ' 12:00:00' AS datetime) AS UTC, Avg({0}) Value
                                                    FROM {1}
                                                    where {0} not in (-99,-999,-9999) and ({4} between '{2}' and '{3}')
                                                    GROUP BY DATEPART(year, {4}), DATEPART(month, {4}), DATEPART(day, {4})
                                                    ORDER BY DATEPART(year, {4}), DATEPART(month, {4}), DATEPART(day, {4})", fieldName, tableName, dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime), strUTC);
                        }
                        else
                        {
                            query = string.Format(@"select {4} as UTC,{0} as Value from {1}
                                                where {0} not in (-99,-999,-9999) and ({4} between '{2}' and '{3}') Order by UTC", fieldName, tableName, dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime), strUTC);
                        }


                        DataTable dtRealtime = objDB.AddDataset(constr, query, "Realtime").Tables[0];
                        SerieName = "Observed Data";
                        Chart1.Series.Add(SerieName);
                        Chart1.Series[SerieName].Points.DataBind(dtRealtime.DefaultView, "UTC", "Value", "Tooltip=Value");
                        Chart1.Series[SerieName].BorderWidth = 2;
                        Chart1.Series[SerieName].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;
                    }

                    // 2. Bind Real-time Model 
                    if (!bRefresh)
                    {
                        cblSubTitle.Items.Add(new System.Web.UI.WebControls.ListItem("    Real-time Mode", "2", true));
                        cblSubTitle.Items[cblSubTitle.Items.Count - 1].Selected = true;
                    }

                    if (!bRefresh||ListItemChecked("2"))
                    {
                        if (rdDaily.Checked)
                        {
                            query = string.Format(@"SELECT     CAST(CAST(DATEPART(year, {3}) AS varchar(10)) + '-' + CAST(DATEPART(month, {3}) AS varchar(10)) 
                                                    + '-' + CAST(DATEPART(day, {3}) AS varchar(10)) + ' 12:00:00' AS datetime) AS UTC, Avg(Value) Value
                                                    FROM         Output_RT
                                                    where ID='{0}' and ({3} between '{1}' and '{2}')
                                                    GROUP BY DATEPART(year, {3}), DATEPART(month, {3}), DATEPART(day, {3})
                                                    ORDER BY DATEPART(year, {3}), DATEPART(month, {3}), DATEPART(day, {3})", stationID, dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime), strUTC);
                        }
                        else //Hourly checked
                        {
                            query = string.Format(@"select {3} as UTC,Value from Output_RT
                                                where ID='{0}' and ({3} between '{1}' and '{2}')  Order by UTC", stationID, dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime), strUTC);
                        }

                        DataTable dtModel = objDB.AddDataset(constr, query, "Output_RT").Tables[0];
                        SerieName = "Real-time Model";
                        Chart1.Series.Add(SerieName);
                        Chart1.Series[SerieName].Points.DataBind(dtModel.DefaultView, "UTC", "Value", "Tooltip=Value");
                        Chart1.Series[SerieName].BorderWidth = 2;
                        Chart1.Series[SerieName].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;
                    }

                    //3. Bind scenario data
                    //for scenario
                    dfrom = DateTime.Parse(txtFrom.Text + " 00:00:00");
                    dto = DateTime.Parse(txtFrom.Text + " 23:59:59").AddDays(gLoopDays);

                    strSubTitle = "Real-time Model – Previous weeks weather and actual generation<br/>";

                    query = string.Format(@" SELECT t1.ID,case  
                                                when t2.Description ='Unit Commitment' then 'Unit Commitment (' + CONVERT(CHAR(5),t1.LaunchedAt, 114) + ')'
                                                else t2.Description  + ' (' + CONVERT(CHAR(5),t1.LaunchedAt, 114) + ')'
                                                end as Description    
                                             FROM ScenarioLaunch t1,
                                                (select 0 as ID,0 as Name,'Unit Commitment' as Description from ScenarioList
                                                union
                                                select ID,Name,Description from ScenarioList) t2
                                                WHERE t1.ScenarioID=t2.ID and t1.status=6 and t1.StartTime='{0}'
                                             ORDER BY t1.ScenarioID", txtFrom.Text);

                    DataTable dtScenario = objDB.AddDataset(constr, query, "Scenario").Tables[0];

                    for (i = 0; i < dtScenario.Rows.Count; i++)
                    {
                        //SerieName = "Scenario " + i.ToString();
                        SerieName = "R" + dtScenario.Rows[i]["ID"].ToString();

                        if (!bRefresh)
                        {
                            cblSubTitle.Items.Add(new System.Web.UI.WebControls.ListItem("    " + SerieName + " - " + dtScenario.Rows[i]["Description"].ToString(), dtScenario.Rows[i]["ID"].ToString(), true));
                            cblSubTitle.Items[cblSubTitle.Items.Count - 1].Selected = true;
                        }

                        if (!bRefresh||ListItemChecked(dtScenario.Rows[i]["ID"].ToString()))
                        {
                            // Data from Model (output)
                            if (rdDaily.Checked)
                            {
                                query = string.Format(@"SELECT     CAST(CAST(DATEPART(year, {3}) AS varchar(10)) + '-' + CAST(DATEPART(month, {3}) AS varchar(10)) 
                                                    + '-' + CAST(DATEPART(day, {3}) AS varchar(10)) + ' 12:00:00' AS datetime) AS UTC, Avg(Value) Value
                                                    FROM         Output_Scenario
                                                    where ID='{0}' and ({3} between '{1}' and '{2}') and ScenarioLaunchID={4}
                                                    GROUP BY DATEPART(year, {3}), DATEPART(month, {3}), DATEPART(day, {3})
                                                    ORDER BY DATEPART(year, {3}), DATEPART(month, {3}), DATEPART(day, {3})", stationID, dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime), strUTC, dtScenario.Rows[i]["ID"].ToString());
                            }
                            else //Hourly checked
                            {
                                query = string.Format(@"select {3} as UTC,Value from Output_Scenario
                                                where ID='{0}' and ({3} between '{1}' and '{2}') and ScenarioLaunchID={4} Order by UTC", stationID, dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime), strUTC, dtScenario.Rows[i]["ID"].ToString());
                            }

                           

                            strSubTitle = strSubTitle + SerieName + " - " + dtScenario.Rows[i]["Description"].ToString() + "<br/>";

                            DataTable dtScenarioResult = objDB.AddDataset(constr, query, "ScenarioResult").Tables[0];
                            Chart1.Series.Add(SerieName);
                            Chart1.Series[SerieName].Points.DataBind(dtScenarioResult.DefaultView, "UTC", "Value", "Tooltip=Value");
                            Chart1.Series[SerieName].BorderWidth = 2;
                            Chart1.Series[SerieName].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;
                        }
                    }

                    Chart1.DataBind();

                    //add for exporting image
                    string tmpChartName = "exportImage.png";
                    string imgPath = HttpContext.Current.Request.PhysicalApplicationPath + tmpChartName;
                    Chart1.SaveImage(imgPath, ChartImageFormat.Png);

                    txtSubTitle.Text = strSubTitle;

                    //cblSubTitle.DataSource = dtScenario;
                    //cblSubTitle.DataTextField = "Description";
                    //cblSubTitle.DataValueField = "ID";
                    //cblSubTitle.DataBind();

                    lblStatus.Visible = false;
                }
                else
                {
                    lblStatus.Text = "There is no data for this station";
                    lblStatus.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                lblStatus.Visible = true;
            }
        }

        protected void btnSubmit_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                stationID = int.Parse(lstStation.SelectedValue);
                BindData(stationID);
                LoadChartData(stationID);
            }
            catch
            {

            }
        }

        #region Export to Word file
        private void Export2Word()
        {
            try
            {
                //add for exporting image
                string imgPath2 = Request.Url.GetLeftPart(UriPartial.Authority) + VirtualPathUtility.ToAbsolute("~/exportImage.png");

                Response.Clear();
                Response.ContentType = "application/ms-word";
                Response.AddHeader("Content-Disposition", "attachment; filename=ScenarioAnalysis.doc;");
                Response.Charset = "";

                StringWriter stringWrite = new StringWriter();
                HtmlTextWriter htmlWrite = new HtmlTextWriter(stringWrite);

                PrepareGridViewForExport(grdSummary);


                Table tb = new Table();

                TableStyle headerStyle = new TableStyle();
                headerStyle.HorizontalAlign = HorizontalAlign.Center;
                headerStyle.Font.Size = 14;
                headerStyle.Font.Name = "Verdana";
                headerStyle.Font.Bold = true;
                TableRow tr1 = new TableRow();
                TableCell cell1 = new TableCell();
                cell1.Text = txtTitle.Text;
                cell1.ApplyStyle(headerStyle);
                tr1.Cells.Add(cell1);
                tb.Rows.Add(tr1);

                TableRow tr1blank = new TableRow();
                TableCell cell1blank = new TableCell();
                cell1blank.Text = "&nbsp;";
                tr1blank.Cells.Add(cell1blank);
                tb.Rows.Add(tr1blank);

                TableRow tr2 = new TableRow();
                TableCell cell2 = new TableCell();
                cell2.Text = txtSubTitle.Text;
                tr2.Cells.Add(cell2);
                tb.Rows.Add(tr2);

                TableRow tr3 = new TableRow();
                TableCell cell3 = new TableCell();
                cell3.Text = "<img src='" + imgPath2 + @"' \>";
                tr3.Cells.Add(cell3);
                tb.Rows.Add(tr3);

                TableRow tr4 = new TableRow();
                TableCell cell4 = new TableCell();
                cell4.Controls.Add(grdSummary);
                tr4.Cells.Add(cell4);
                tb.Rows.Add(tr4);

                //HtmlForm frm = new HtmlForm();
                //grdSummary.Parent.Controls.Add(frm);
                //frm.Attributes["runat"] = "server";
                //frm.Controls.Add(grdSummary);

                tb.RenderControl(htmlWrite);
                Response.Write(stringWrite.ToString());


                Response.End();

            }
            catch (Exception ex)
            {
                //Response.Write(ex.Message);
            }
        }

        public override void VerifyRenderingInServerForm(Control control)
        {

        }


        protected void btnDownload_Click(object sender, ImageClickEventArgs e)
        {
            Export2Word();
        }

        private void PrepareGridViewForExport(Control gv)
        {
            LinkButton lb = new LinkButton();

            Literal l = new Literal();

            string name = String.Empty;

            for (int i = 0; i < gv.Controls.Count; i++)
            {

                if (gv.Controls[i].GetType() == typeof(LinkButton))
                {

                    l.Text = (gv.Controls[i] as LinkButton).Text;

                    gv.Controls.Remove(gv.Controls[i]);

                    gv.Controls.AddAt(i, l);

                }

                else if (gv.Controls[i].GetType() == typeof(DropDownList))
                {

                    l.Text = (gv.Controls[i] as DropDownList).SelectedItem.Text;

                    gv.Controls.Remove(gv.Controls[i]);

                    gv.Controls.AddAt(i, l);

                }

                else if (gv.Controls[i].GetType() == typeof(CheckBox))
                {

                    l.Text = (gv.Controls[i] as CheckBox).Checked ? "True" : "False";

                    gv.Controls.Remove(gv.Controls[i]);

                    gv.Controls.AddAt(i, l);

                }

                if (gv.Controls[i].HasControls())
                {
                    PrepareGridViewForExport(gv.Controls[i]);
                }
            }
        }

        #endregion

        protected void grdSummary_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    if (e.Row.Cells[0].Text == SevenDayAverage)
                    {
                        e.Row.Font.Bold = true;
                        //e.Row.ForeColor = Color.LightGreen;
                        e.Row.BackColor =System.Drawing.Color.LightGreen;
                    }
                    else if (e.Row.Cells[0].Text == MonthToDateAverage)
                    {
                        e.Row.Font.Bold = true;
                        //e.Row.ForeColor = Color.LightSkyBlue;
                        e.Row.BackColor = System.Drawing.Color.LightGreen;
                    }
                }
            }
            catch
            {

            }
        }

        protected void btnRefresh_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                stationID = int.Parse(lstStation.SelectedValue);
                BindData(stationID);
                LoadChartData(stationID,true);
            }
            catch
            {

            }
        }
    }
}