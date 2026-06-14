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

namespace APCWeb.Admin
{
    public partial class RTModelPerformance : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        string UploadPath = System.Configuration.ConfigurationManager.AppSettings["UploadPath"].ToString() + "RealtimeData/";
        DateTime dfrom;
        DateTime dto;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HttpContext.Current.Response.Clear();

                if (txtFrom.Text.Trim() == "")
                {
                    txtFrom.Text = DateTime.Now.AddDays(-7).ToString("yyyy-MM-dd");
                    CalendarExtenderFrom.SelectedDate = DateTime.Now.AddDays(-7);
                    txtTo.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    CalendarExtenderTo.SelectedDate = DateTime.Now;
                }
                BindData();

                //Load default Bouy
                BindChart("18");
            }
        }

        private void BindData()
        {

            int i;
            int j;
            //int iParam = 0;
            int iHour = 0;
            string strUTC;
            string sql = "";
            DateTime dBeginMonth;

            try
            {
                lblDailyReport.Visible = false;
                grdDailyReport.Visible = false;

                dfrom = DateTime.Parse(txtFrom.Text + " 00:00:00");
                dto = DateTime.Parse(txtTo.Text + " 23:59:59");
                dBeginMonth = new DateTime(dto.Year, dto.Month, 1, 0, 0, 0);

                //convert utc time
                strUTC = "UTC";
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


                //iParam = -1;
                //txtFrom.Text = DateTime.Parse("1900/01/01") .ToString("yyyy-MM-dd");
                //txtTo.Text = DateTime.Now.ToString("yyyy-MM-dd");

                //out-put data
                //rem for remove radio WaterTemperature and WaterSurface
                //                sql = string.Format(@"select t1.Name,t1.FieldName,t1.TableName,t1.ParID,t2.ID, MIN(t2.UTC) Starting,MAX(t2.UTC) Ending
                //                                    from Stations t1,Output_RT t2
                //                                    where t1.ID=t2.ID and t1.IsUsed=1 and t1.FieldName<>'' and t1.TableName<>'' and t1.ParID={0} and ({3} between '{1}' and '{2}')
                //                                    Group by t1.Name,t1.FieldName,t1.TableName,t1.ParID,t2.ID", iParam, dfrom, dto,strUTC.Replace("UTC","t2.UTC"));

                sql = string.Format(@"select t1.Name,t1.FieldName,t1.TableName,t1.ParID,t2.ID, MIN({0}) Starting,MAX({0}) Ending
                                    ,case when t1.ParID=-1 then 'Water Elevation (ft)' when t1.ParID=2 then 'Temperature (Deg. F)' end ParName
                                    from Stations t1,Output_RT t2
                                    where t1.ID=t2.ID and t1.IsUsed=1 and t1.FieldName<>'' and t1.TableName<>'' and (t1.ParID={3} or t1.ParID={4}) and ({0} between '{1}' and '{2}')
                                    Group by t1.Name,t1.FieldName,t1.TableName,t1.ParID,t2.ID
                                    Order by t1.Name
                                    ", strUTC.Replace("UTC", "t2.UTC"), dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime),(int)CommonLib.Calibration.WaterSurface,(int)CommonLib.Calibration.WaterTemperature);

                DataTable dt = objDB.AddDataset(constr, sql, "Output_RT").Tables[0];
                dt.Columns.Add(new DataColumn("Pairs", typeof(System.Int16)));
                dt.Columns.Add(new DataColumn("RMSError", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("DataAverage", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("ModelAverage", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("DiffAverage", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("DataAverage_Month", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("ModelAverage_Month", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("DiffAverage_Month", typeof(System.Double)));

                //mapping data
                DataTable dtCompare;
                //double RMSError;
                //double realtimevalue;
                //double realtimetotal;
                //double outputvalue;
                //double outputtotal;
                //int pairs;
                string fieldName = "";
                string tableName = "";
                string strID = "";
                if (dt.Rows.Count > 0)
                {
                    for (i = 0; i < dt.Rows.Count; i++)
                    {
                        fieldName = dt.Rows[i]["FieldName"].ToString();
                        tableName = dt.Rows[i]["TableName"].ToString();
                        strID = dt.Rows[i]["ID"].ToString();
                        try
                        {
                            //Average
                            query = string.Format(@"SELECT COUNT(M.[UTC]) AS [Pairs],SQRT(AVG(POWER(D.{0}-M.[Value],2))) AS RMSE,
                                                        AVG(D.{0}) AS [AvgData],AVG(M.[Value]) AS [AvgModel],(AVG(M.[Value])-AVG(D.{0})) AS [AvgDiff]
                                                        FROM [Output_RT] AS M INNER JOIN {1} AS D ON M.[UTC]=D.[UTC]
                                                        WHERE (M.[ID]={2}) AND (D.{0} IS NOT NULL) AND ({0} not in (-99,-999,-9999))
                                                        AND (DATEADD(HOUR,-5,M.[UTC]) BETWEEN '{3}' AND '{4}')", fieldName,tableName,strID,dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime));
                            
                            dtCompare = objDB.AddDataset(constr, query, "Realtime").Tables[0];
                            if (dtCompare.Rows.Count > 0)
                            {
                                dt.Rows[i]["Pairs"] = dtCompare.Rows[0]["Pairs"];
                                dt.Rows[i]["RMSError"] = Math.Round(double.Parse(dtCompare.Rows[0]["RMSE"].ToString()), 2);
                                dt.Rows[i]["DataAverage"] = Math.Round(double.Parse(dtCompare.Rows[0]["AvgData"].ToString()), 2);
                                dt.Rows[i]["ModelAverage"] = Math.Round(double.Parse(dtCompare.Rows[0]["AvgModel"].ToString()), 2);
                                dt.Rows[i]["DiffAverage"] = Math.Round(double.Parse(dtCompare.Rows[0]["AvgDiff"].ToString()), 2);
                            }

                            //Month-to-Date Average
                            query = string.Format(@"SELECT 
                                                        AVG(D.{0}) AS [AvgData],AVG(M.[Value]) AS [AvgModel],(AVG(M.[Value])-AVG(D.{0})) AS [AvgDiff]
                                                        FROM [Output_RT] AS M INNER JOIN {1} AS D ON M.[UTC]=D.[UTC]
                                                        WHERE (M.[ID]={2}) AND (D.{0} IS NOT NULL) AND ({0} not in (-99,-999,-9999))
                                                        AND (DATEADD(HOUR,-5,M.[UTC]) BETWEEN '{3}' AND '{4}')", fieldName, tableName, strID, dBeginMonth.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime));

                            dtCompare = objDB.AddDataset(constr, query, "Realtime").Tables[0];
                            if (dtCompare.Rows.Count > 0)
                            {
                                dt.Rows[i]["DataAverage_Month"] = Math.Round(double.Parse(dtCompare.Rows[0]["AvgData"].ToString()), 2);
                                dt.Rows[i]["ModelAverage_Month"] = Math.Round(double.Parse(dtCompare.Rows[0]["AvgModel"].ToString()), 2);
                                dt.Rows[i]["DiffAverage_Month"] = Math.Round(double.Parse(dtCompare.Rows[0]["AvgDiff"].ToString()), 2);
                            }


                            // - Update pairs/RMSError
//                            query = string.Format(@"select {5} as UTC,t1.Value output,t2.{1} Realtime FROM Output_RT t1,{0} t2
//                                            where t1.UTC=t2.UTC and t1.ID='{2}'
//                                            and ({5} between '{3}' and '{4}') and t2.{1} is not null and t2.{1} not in (-99,-999,-9999)", tableName, fieldName, strID, dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime), strUTC.Replace("UTC", "t1.UTC"));
//                            dtCompare = objDB.AddDataset(constr, query, "Realtime").Tables[0];
//                            RMSError = 0;
//                            realtimetotal = 0;
//                            outputtotal = 0;
//                            realtimevalue = 0;
//                            outputvalue = 0;
//                            if (dtCompare.Rows.Count > 0)
//                            {
//                                // summary report
//                                pairs = dtCompare.Rows.Count;
//                                for (j = 0; j < dtCompare.Rows.Count; j++)
//                                {
//                                    if (!System.DBNull.Value.Equals(dtCompare.Rows[i]["Realtime"]))
//                                    {
//                                        realtimevalue = (double)dtCompare.Rows[i]["Realtime"];
//                                        realtimetotal += realtimevalue;
//                                    }

//                                    if (!System.DBNull.Value.Equals(dtCompare.Rows[i]["output"]))
//                                    {
//                                        outputvalue = (double)dtCompare.Rows[i]["output"];
//                                        outputtotal += outputvalue;
//                                    }

//                                    RMSError += Math.Pow(outputvalue - realtimevalue, 2);
//                                }

//                                RMSError = Math.Sqrt(RMSError / pairs);
//                                dt.Rows[i]["Pairs"] = pairs;

//                                dt.Rows[i]["RMSError"] = Math.Round(RMSError, 2);
//                                dt.Rows[i]["DataAverage"] = Math.Round(realtimetotal / pairs, 2);
//                                dt.Rows[i]["ModelAverage"] = Math.Round(outputtotal / pairs, 2);
//                                dt.Rows[i]["DiffAverage"] =Math.Round( Math.Abs((double)dt.Rows[i]["ModelAverage"] - (double)dt.Rows[i]["DataAverage"]),2);
//                            }

                        }
                        catch (Exception ex1)
                        {
                            lblStatus.Visible = true;
                            lblStatus.Text = ex1.Message;
                        }
                    }
                    lblStatus.Visible = false;
                }
                else
                {
                    lblStatus.Visible = true;
                    lblStatus.Text = "There is not any data at this time.";
                }
                grdParameters.DataSource = dt;
                grdParameters.DataBind();
            }
            catch (Exception ex)
            {
                lblStatus.Visible = true;
                lblStatus.Text = ex.Message;
            }
        }

        private void BindDailyReport(string stationID)
        {

            try
            {
                string strUTC;
                int iHour = 0;
                dfrom = DateTime.Parse(txtFrom.Text + " 00:00:00");
                dto = DateTime.Parse(txtTo.Text + " 23:59:59");
                int ParID = 0;
                //convert utc time
                strUTC = "UTC";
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

                //mapping data
                DataTable dtStation = objDB.AddDataset(constr, string.Format("select [Name],[FieldName],[TableName],[IsUsed],ParID from [Stations] where isused=1 and ID='{0}'", stationID), "Stations").Tables[0];
                if (dtStation.Rows.Count > 0)
                {
                    // daily report
                    query = string.Format(@"SELECT CONVERT(VARCHAR(10),{5},111) UTC,AVG(t1.Value) output,AVG(t2.{1}) Realtime 
                                            , AVG(t1.Value) - AVG(t2.{1}) Comparison 
                                            FROM Output_RT t1,{0} t2
                                            WHERE t1.UTC=t2.UTC and t1.ID='{2}' and (t1.UTC between '{3}' and '{4}') and t2.{1} not in (-99,-999,-9999)
                                            GROUP BY CONVERT(VARCHAR(10),{5},111)"
                                        , dtStation.Rows[0]["TableName"].ToString(), dtStation.Rows[0]["FieldName"].ToString(), stationID, dfrom.ToString(CommonLib.gFormatDatetime), dto.ToString(CommonLib.gFormatDatetime), strUTC.Replace("UTC", "t1.UTC"));
                    DataTable dtDailyReport = objDB.AddDataset(constr, query, "DailyReport").Tables[0];
                    grdDailyReport.Visible = true;
                    grdDailyReport.DataSource = dtDailyReport;
                    grdDailyReport.DataBind();
                    lblStatus.Visible = false;

                    lblDailyReport.Visible = true;
                    ParID = int.Parse(dtStation.Rows[0]["ParID"].ToString());
                    if (ParID == (int)CommonLib.Calibration.WaterSurface)
                    {
                        lblDailyReport.Text = "Daily average at " + dtStation.Rows[0]["Name"].ToString();
                    }
                    else if (ParID == (int)CommonLib.Calibration.WaterTemperature)
                    {
                        lblDailyReport.Text = "Daily average Temperature at " + dtStation.Rows[0]["Name"].ToString();
                    }
                }

            }
            catch (Exception ex)
            {
                lblStatus.Visible = true;
                lblStatus.Text = ex.Message;
            }
        }


        protected void btnSubmit_Click(object sender, ImageClickEventArgs e)
        {
            BindData();
        }

        private void ConvertDataByTimeType(ref DataTable dt)
        {
            if (rdTimeCST.Checked)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["UTC"] = Classes.CommonLib.ToUTC(DateTime.Parse(dt.Rows[i]["UTC"].ToString()), Classes.CommonLib.TypeDate.CST);
                }
            }
            else if (rdTimeCDT.Checked)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dt.Rows[i]["UTC"] = Classes.CommonLib.ToUTC(DateTime.Parse(dt.Rows[i]["UTC"].ToString()), Classes.CommonLib.TypeDate.DST);
                }
            }
        }

        private void LoadChartData(string stationID)
        {
            string header;
            string query;
            string paramType;
            string AxisYTitle;
            string timeType = "Date Time (UTC)";
            string fieldName;
            string tableName;
            string strUTC;
            int iHour = 0;
            int ParID = 0;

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

                    dfrom = DateTime.Parse(txtFrom.Text + " 00:00:00");
                    dto = DateTime.Parse(txtTo.Text + " 23:59:59");

                    //convert utc time
                    strUTC = "UTC";
                    if (rdTimeCST.Checked)
                    {
                        iHour = APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.CST);
                        strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                        timeType = "Date Time (CST)";
                    }
                    else if (rdTimeCDT.Checked)
                    {
                        iHour = APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.DST);
                        strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                        timeType = "Date Time (CDT)";
                    }


                    // Chart Setting 
                    Chart1.Titles["Title1"].Text = paramType;
                    Chart1.ChartAreas["ChartAreas1"].AxisX.Title = timeType; // +" (days)";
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

                    //1 Bind Output 
                    Chart1.Titles["Title1"].Text = paramType + " at " + header;

                   

                    //1.1 Bind realtime data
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

                    Chart1.Series.Add(header + "-Data");
                    Chart1.Series[header + "-Data"].Points.DataBind(dtRealtime.DefaultView, "UTC", "Value", "Tooltip=Value");
                    Chart1.Series[header + "-Data"].BorderWidth = 2;
                    Chart1.Series[header + "-Data"].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;
                     //Chart1.ChartAreas[0].AxisX.Interval

                    if (rdDaily.Checked)
                    {
                        //Chart1.DataManipulator.InsertEmptyPoints(1, IntervalType.Days, header + "-Data");
                    }
                    else
                    {
                        Chart1.DataManipulator.InsertEmptyPoints(1, IntervalType.Hours, header + "-Data");
                    }

                    //1.2. Data from Model (output)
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

                    Chart1.Series.Add(header + "-Model");
                    Chart1.Series[header + "-Model"].Points.DataBind(dtModel.DefaultView, "UTC", "Value", "Tooltip=Value");
                    Chart1.Series[header + "-Model"].BorderWidth = 2;
                    Chart1.Series[header + "-Model"].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;

                    Chart1.DataBind();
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

        protected void grdParameters_SelectedIndexChanged(object sender, EventArgs e)
        {
            string stationID = grdParameters.SelectedDataKey.Value.ToString();
            BindChart(stationID);
        }

        private void BindChart(string stationID)
        {
            if (stationID.Trim() != "")
            {
                LoadChartData(stationID);
                if (rdHourly.Checked)
                {
                    lblDailyReport.Visible = false;
                    grdDailyReport.Visible = false;
                }
                else if (rdDaily.Checked)
                {

                    BindDailyReport(stationID);
                }

                mpe.Show();
            }
        }
    }
}