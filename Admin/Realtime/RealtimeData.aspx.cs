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
using System.Web.Services;
using System.Diagnostics;
using System.Data.SqlClient;

namespace APCWeb.Admin
{
    public partial class RealtimeData : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        string UploadPath = System.Configuration.ConfigurationManager.AppSettings["UploadPath"].ToString() + "RealtimeData/";
        DateTime dfrom;
        DateTime dto;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;
        int colHeaderDesc = 1;
        int colHeader = 2;
        int colY = 3;
        int colUnit = 4;
        int colFileName = 5;
        int colStatus = 13;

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
                LoadStationList();
                LoadParameterList();
                BindData();
            }
        }

        #region TestAjax Dropdownlist
        [WebMethod]
        public static Dictionary<string, object> GetValidations(string Param)
        {
            try
            {
                string query;
                string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
                DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();

                if (Param == "0")
                {
                    query = @"SELECT distinct [Parameter] FROM [DataMap] ORDER BY  [Parameter]";
                }
                else
                {
                    query = string.Format("SELECT distinct [Parameter] FROM [DataMap] WHERE [Location]='{0}' ORDER BY [Parameter]", Param.Replace("'", "''"));
                }

                DataTable table = new DataTable();
                table = objDB.AddDataset(constr, query, "Parameter").Tables[0];
                return APCWeb.Classes.CommonLib.ToJson(table);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        #endregion

        private void LoadStationList()
        {
            //lstParams.Items.Clear();
            string query = @"SELECT distinct [Location] FROM [DataMap] ORDER BY  [Location]";
            DataTable table = new DataTable();
            table = objDB.AddDataset(constr, query, "Location").Tables[0];
            lstStation.DataSource = table;
            lstStation.DataBind();
        }

        private void LoadParameterList()
        {
            string station = lstStation.SelectedValue;

            if (station == "0")
            {
                query = @"SELECT distinct [Parameter] FROM [DataMap] ORDER BY  [Parameter]";
            }
            else
            {
                query = string.Format("SELECT distinct [Parameter] FROM [DataMap] WHERE [Location]='{0}' ORDER BY [Parameter]", station.Replace("'", "''"));
            }

            lstParams.Items.Clear();
            lstParams.Items.Add(new ListItem("All parameters", "0"));
            DataTable table = new DataTable();
            table = objDB.AddDataset(constr, query, "Parameter").Tables[0];
            lstParams.DataSource = table;
            lstParams.DataBind();
        }


        private void BindData_bak()
        {
            string station = lstStation.SelectedValue;
            string param = lstParams.SelectedValue;
            string strWhere = "Where 1=1";
            string strBegin;
            string strEnd;
            string sql = "";
            float minValue = 0;
            float maxValue = 0;
            float avgValue = 0;
            float ConversionShift = 0;
            float ConversionFactor = 0;
            Classes.CommonLib.DataStatus dataStatus;
            string strBaddata = "";
            string strField;
            string strFile;
            double dblMin, dblMax, dblGap, dblRate;

            DateTime StartTime;
            DateTime CurrTime;

            string LogTime;

            try
            {
                if (station != "0")
                {
                    strWhere += string.Format(" and [Location]='{0}'", station.Replace("'", "''"));
                }
                if (param != "0")
                {
                    strWhere += string.Format(" and [Parameter]='{0}'", param.Replace("'", "''"));
                }

                //convert utc time
                int iHour = 0;
                string strUTC = "UTC";
                if (rdTimeCST.Checked)
                {
                    iHour = -6;// APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.CST);
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                }
                else if (rdTimeCDT.Checked)
                {
                    iHour = -5;// APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.DST);
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                }
                //strUTC = strUTC + " between ''" + DateTime.Parse(txtFrom.Text + " 00:00:00").AddHours(iHour) + "'' and ''" + DateTime.Parse(txtTo.Text + " 23:59:59").AddHours(iHour) + "''";
                strBegin = txtFrom.Text + " 00:00:00";
                strEnd = txtTo.Text + " 23:59:59";
                strUTC = strUTC + " between ''" + strBegin + "'' and ''" + strEnd + "''";
             
                if (rdRawData.Checked)
                {
                    strWhere += " and [ShowRaw]=1";
                    //                    sql = string.Format(@"SELECT [Header],HeaderDesc,Units,[FileName],[Location] as myStation
                    //                                    ,0 AS Active,MinVal,MaxVal,[Gap],[Rate],'' Status,cast('1900/01/01' as DATE) MinDate,cast('1900/01/01' as DATE) MaxDate,
                    //                                    'SELECT t1.MinDate,t1.MaxDate,t1.MinValue,t1.MaxValue,t1.AvgValue, t2.badpoints, t2.goodpoints,t2.totalpoints
                    //                                    FROM
                    //                                    (Select Min({0}) MinDate,Max({0}) MaxDate,Min('+ [Header] +') MinValue,Max(' + Header +') MaxValue,Avg(' + Header +') AvgValue
                    //                                    from ' + [FileName] + ' where ' + Header + ' is not null and ' + Header + ' not in (-99,-999,-9999) and {1}) t1,
                    //
                    //                                    (Select SUM(Case when '+ [Header] +' is NULL or '+ [Header] +'=-99  or '+ [Header] +'=-999 or '+ [Header] +'=-9999
                    //                                                                            or '+ [Header] +'_Q=1 or '+ [Header] +'_Q=2 then 1 else 0 end) badpoints,
                    //                                            SUM(Case when '+ [Header] +' is NULL or '+ [Header] +'=-99  or '+ [Header] +'=-999 or '+ [Header] +'=-9999
                    //                                                                            or '+ [Header] +'_Q=1 or '+ [Header] +'_Q=2 then 0 else 1 end) goodpoints,
                    //                                            count([UTC]) totalpoints
                    //                                    from ' + [FileName] + ' where {1}) t2
                    //                                    ' as sqlCommand FROM [DataMap] "
                    //                                    + strWhere + " ORDER BY HeaderDesc", string.Format("DATEADD(HOUR,{0},UTC)", iHour), strUTC);

                    sql = string.Format(@"SELECT [Header],HeaderDesc,Units,[FileName],[Location] as myStation
                                    ,0 AS Active,MinVal,MaxVal,[Gap],[Rate],'' Status,cast('1900/01/01' as DATE) MinDate,cast('1900/01/01' as DATE) MaxDate,
                                    'SELECT t1.MinDate,t1.MaxDate,t1.MinValue,t1.MaxValue,t1.AvgValue, t2.totalpoints-t1.goodpoints badpoints, t1.goodpoints,t2.totalpoints
                                    FROM
                                    (Select Min({0}) MinDate,Max({0}) MaxDate,Min('+ [Header] +') MinValue,Max(' + Header +') MaxValue,Avg(' + Header +') AvgValue,
                                    count([UTC]) as goodpoints
                                    from ' + [FileName] + ' where ' + Header + ' is not null and ' + Header + ' not in (-99,-999,-9999) and {1}) t1,
                                    (Select count([UTC]) totalpoints
                                    from ' + [FileName] + ' where {1}) t2
                                    ' as sqlCommand FROM [DataMap] "
                                   + strWhere + " ORDER BY HeaderDesc", string.Format("DATEADD(HOUR,{0},UTC)", iHour), strUTC);
                }
                else if (rdProcessedData.Checked)
                {
                    strWhere += " and [ShowProcessed]=1";
                    //                    sql = string.Format(@"SELECT FieldName as Header,HeaderDesc,ConversionFactor,ConversionShift,ConversionUnits as Units,[FileName],[Location] as myStation
                    //                                    ,0 AS Active,MinVal,MaxVal,[Gap],[Rate],'' Status,cast('1900/01/01' as DATE) MinDate,cast('1900/01/01' as DATE) MaxDate,
                    //                                    'SELECT t1.MinDate,t1.MaxDate,t1.MinValue,t1.MaxValue,t1.AvgValue, t2.badpoints, t2.goodpoints,t2.totalpoints
                    //                                    FROM
                    //                                    (Select Min({0}) MinDate,Max({0}) MaxDate,Min('+ [FieldName] +') MinValue,Max(' + FieldName +') MaxValue,Avg(' + FieldName +') AvgValue
                    //                                    from ' + [FileName] + ' where ' + Header + ' is not null and ' + Header + ' not in (-99,-999,-9999) and {1}) t1,
                    //
                    //                                    (Select SUM(Case when '+ [FieldName] +' is NULL or '+ [FieldName] +'=-99  or '+ [FieldName] +'=-999 or '+ [FieldName] +'=-9999
                    //                                                                            or '+ [FieldName] +'_Q=1 or '+ [FieldName] +'_Q=2 then 1 else 0 end) badpoints,
                    //                                            SUM(Case when '+ [FieldName] +' is NULL or '+ [FieldName] +'=-99  or '+ [FieldName] +'=-999 or '+ [FieldName] +'=-9999
                    //                                                                            or '+ [FieldName] +'_Q=1 or '+ [FieldName] +'_Q=2 then 0 else 1 end) goodpoints,
                    //                                            count([UTC]) totalpoints
                    //                                    from ' + [FileName] + ' where {1}) t2
                    //                                    ' as sqlCommand FROM [DataMap] "
                    //                                    + strWhere + " ORDER BY HeaderDesc", string.Format("DATEADD(HOUR,{0},UTC)", iHour), strUTC);

                    sql = string.Format(@"SELECT FieldName as Header,HeaderDesc,ConversionFactor,ConversionShift,ConversionUnits as Units,[FileName],[Location] as myStation
                                    ,0 AS Active,MinVal,MaxVal,[Gap],[Rate],'' Status,cast('1900/01/01' as DATE) MinDate,cast('1900/01/01' as DATE) MaxDate,
                                    'SELECT t1.MinDate,t1.MaxDate,t1.MinValue,t1.MaxValue,t1.AvgValue, t2.totalpoints-t1.goodpoints badpoints, t1.goodpoints,t2.totalpoints
                                    FROM
                                    (Select Min({0}) MinDate,Max({0}) MaxDate,Min('+ [FieldName] +') MinValue,Max(' + FieldName +') MaxValue,Avg(' + FieldName +') AvgValue,
                                    count([UTC]) as goodpoints
                                    from ' + [FileName] + ' where ' + Header + ' is not null and ' + Header + ' not in (-99,-999,-9999) and {1}) t1,
                                    (Select count([UTC]) totalpoints
                                    from ' + [FileName] + ' where {1}) t2
                                    ' as sqlCommand FROM [DataMap] "
                                    + strWhere + " ORDER BY HeaderDesc", string.Format("DATEADD(HOUR,{0},UTC)", iHour), strUTC);

                }

                StartTime = DateTime.Now;
                LogTime = "StartTime: " + StartTime + " ===================================================================================";
                Debug.WriteLine(LogTime);
                CurrTime = DateTime.Now;

                DataTable dt = objDB.AddDataset(constr, sql, "DataMap").Tables[0];
                dt.Columns.Add(new DataColumn("MinValue", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("MaxValue", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("AvgValue", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("badpoints", typeof(System.Int32)));
                dt.Columns.Add(new DataColumn("goodpoints", typeof(System.Int32)));
                dt.Columns.Add(new DataColumn("totalpoints", typeof(System.Int32)));

                LogTime = "Get Parent Data:" + DateTime.Now + "(" + DateTime.Now.Subtract(StartTime).TotalSeconds + ")";
                Debug.WriteLine(LogTime);
                CurrTime = DateTime.Now;

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    try
                    {
                        DataTable dtTemp = objDB.AddDataset(constr, dt.Rows[i]["sqlCommand"].ToString(), "MinMaxValue").Tables[0];

                        LogTime = dt.Rows[i]["FileName"].ToString() + "," + dt.Rows[i]["Header"].ToString() + ": " + DateTime.Now + "(" + DateTime.Now.Subtract(CurrTime).TotalSeconds + ")";
                        Debug.WriteLine(LogTime);
                        CurrTime = DateTime.Now;

                        if (dtTemp.Rows.Count > 0)
                        {
                            //Get min/max date, min/max value
                            dt.Rows[i]["MinDate"] = dtTemp.Rows[0]["MinDate"];
                            dt.Rows[i]["MaxDate"] = dtTemp.Rows[0]["MaxDate"];
                            dt.Rows[i]["MinValue"] = dtTemp.Rows[0]["MinValue"];
                            dt.Rows[i]["MaxValue"] = dtTemp.Rows[0]["MaxValue"];
                            dt.Rows[i]["AvgValue"] = dtTemp.Rows[0]["AvgValue"];
                            dt.Rows[i]["badpoints"] = dtTemp.Rows[0]["badpoints"];
                            dt.Rows[i]["goodpoints"] = dtTemp.Rows[0]["goodpoints"];
                            dt.Rows[i]["totalpoints"] = dtTemp.Rows[0]["totalpoints"];

                            //get status
                            if (dtTemp.Rows[0]["MinValue"] == System.DBNull.Value)
                            {
                                dt.Rows[i]["Status"] = Classes.CommonLib.DataStatus.NoData.ToString();
                            }
                            else if (long.Parse(dt.Rows[i]["badpoints"].ToString()) > long.Parse(dt.Rows[i]["goodpoints"].ToString()))
                            {
                                dt.Rows[i]["Status"] = "Bad (Lack)";
                            }
                            else
                            {
                                minValue = float.Parse(dtTemp.Rows[0]["MinValue"].ToString());
                                maxValue = float.Parse(dtTemp.Rows[0]["MaxValue"].ToString());
                                avgValue = float.Parse(dtTemp.Rows[0]["AvgValue"].ToString());

                                strField = dt.Rows[i]["Header"].ToString();
                                strFile = dt.Rows[i]["FileName"].ToString();

                                if (dt.Rows[i]["MinVal"] != System.DBNull.Value && dt.Rows[i]["MaxVal"] != System.DBNull.Value)
                                {
                                    dblMin = float.Parse(dt.Rows[i]["MinVal"].ToString());
                                    dblMax = float.Parse(dt.Rows[i]["MaxVal"].ToString());
                                }
                                else
                                {
                                    dblMin = -999;
                                    dblMax = -999;
                                }

                                if (dt.Rows[i]["Gap"] != System.DBNull.Value)
                                {
                                    dblGap = float.Parse(dt.Rows[i]["Gap"].ToString());
                                }
                                else
                                {
                                    dblGap = -999;
                                }

                                if (dt.Rows[i]["Rate"] != System.DBNull.Value)
                                {
                                    dblRate = float.Parse(dt.Rows[i]["Rate"].ToString());
                                }
                                else
                                {
                                    dblRate = -999;
                                }

                                if (rdProcessedData.Checked)
                                {
                                    if (dblMin != -999)
                                    {
                                        if (dt.Rows[i]["ConversionFactor"] != System.DBNull.Value && dt.Rows[i]["ConversionShift"] != System.DBNull.Value)
                                        {
                                            ConversionFactor = float.Parse(dt.Rows[i]["ConversionFactor"].ToString());
                                            ConversionShift = float.Parse(dt.Rows[i]["ConversionShift"].ToString());
                                        }
                                        else
                                        {
                                            ConversionFactor = 1;
                                            ConversionShift = 0;
                                        }

                                        dblMin = dblMin * ConversionFactor + ConversionShift;
                                        dblMax = dblMax * ConversionFactor + ConversionShift;
                                    }
                                }

                                dataStatus = CheckDataStatus(strBegin, strEnd, strField, strFile, dblMin, dblMax, dblGap, dblRate, out strBaddata);
                                if (dataStatus == Classes.CommonLib.DataStatus.Bad)
                                {
                                    dt.Rows[i]["Status"] = "Bad (" + strBaddata + ")";
                                }
                                else
                                {
                                    dt.Rows[i]["Status"] = Classes.CommonLib.DataStatus.Good.ToString();
                                }
                            }
                        }
                    }
                    catch
                    {
                        LogTime = dt.Rows[i]["FileName"].ToString() + "," + dt.Rows[i]["Header"].ToString() + ", Error: " + DateTime.Now + "(" + DateTime.Now.Subtract(CurrTime).TotalSeconds + ")";
                        Debug.WriteLine(LogTime);
                        Debug.WriteLine(dt.Rows[i]["sqlCommand"].ToString());
                        CurrTime = DateTime.Now;

                        // unverify data
                        dt.Rows[i]["Status"] = Classes.CommonLib.DataStatus.Unverified.ToString();
                    }
                }



                grdParameters.DataSource = dt;
                grdParameters.DataBind();

                LogTime = "BindGrid: " + DateTime.Now + "(" + DateTime.Now.Subtract(CurrTime).TotalSeconds + ")";
                Debug.WriteLine(LogTime);
                CurrTime = DateTime.Now;

                LogTime = "Total: " + DateTime.Now + "(" + DateTime.Now.Subtract(StartTime).TotalSeconds + ")";
                Debug.WriteLine(LogTime);

                //this.col.BindToControl = this.grdParameters;
                //this.col.DataSource = table.DefaultView;
                //this.grdParameters.DataSource = this.col.DataSourcePaged;
                lblStatus.Visible = false;
            }
            catch (Exception ex)
            {
                lblStatus.Visible = true;
                lblStatus.Text = ex.Message;
            }
        }

        private void BindData()
        {
            string station = lstStation.SelectedValue;
            string param = lstParams.SelectedValue;
            string strWhere = "Where 1=1";
            string strBegin;
            string strEnd;
            string sql = "";
            float minValue = 0;
            float maxValue = 0;
            float avgValue = 0;
            float ConversionShift = 0;
            float ConversionFactor = 0;
            Classes.CommonLib.DataStatus dataStatus;
            string strBaddata = "";
            string strField;
            string strFile;
            double dblMin, dblMax, dblGap, dblRate;

            DateTime StartTime;
            DateTime CurrTime;

            string LogTime;

            try
            {
                if (station != "0")
                {
                    strWhere += string.Format(" and [Location]='{0}'", station.Replace("'", "''"));
                }
                if (param != "0")
                {
                    strWhere += string.Format(" and [Parameter]='{0}'", param.Replace("'", "''"));
                }

                //convert utc time
                int iHour = 0;
                string strUTC = "UTC";
                if (rdTimeCST.Checked)
                {
                    iHour = -6;// APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.CST);
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                }
                else if (rdTimeCDT.Checked)
                {
                    iHour = -5;// APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.DST);
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                }
                //strUTC = strUTC + " between ''" + DateTime.Parse(txtFrom.Text + " 00:00:00").AddHours(iHour) + "'' and ''" + DateTime.Parse(txtTo.Text + " 23:59:59").AddHours(iHour) + "''";
                strBegin = txtFrom.Text + " 00:00:00";
                strEnd = txtTo.Text + " 23:59:59";
                strUTC = strUTC + " between ''" + strBegin + "'' and ''" + strEnd + "''";
                
                StartTime = DateTime.Now;
                LogTime = "StartTime: " +StartTime + " ======================================================================================";
                Debug.WriteLine(LogTime);
                CurrTime = DateTime.Now;

                if (rdRawData.Checked)
                {
                    strWhere += " and [ShowRaw]=1";

                    sql = string.Format(@"SELECT [Header],HeaderDesc,Units,[FileName],[Location] as myStation
                                    ,0 AS Active,MinVal,MaxVal,[Gap],[Rate],'' Status,cast('1900/01/01' as DATE) MinDate,cast('1900/01/01' as DATE) MaxDate,
                                    'SELECT t1.MinDate,t1.MaxDate,t1.MinValue,t1.MaxValue,t1.AvgValue, t2.totalpoints-t1.goodpoints badpoints, t1.goodpoints,t2.totalpoints
                                    FROM
                                    (Select Min({0}) MinDate,Max({0}) MaxDate,Min('+ [Header] +') MinValue,Max(' + Header +') MaxValue,Avg(' + Header +') AvgValue,
                                    count([UTC]) as goodpoints
                                    from ' + [FileName] + ' where ' + Header + ' is not null and ' + Header + ' not in (-99,-999,-9999) and {1}) t1,
                                    (Select count([UTC]) totalpoints
                                    from ' + [FileName] + ' where {1}) t2
                                    ' as sqlCommand FROM [DataMap] "
                                   + strWhere + " ORDER BY HeaderDesc", string.Format("DATEADD(HOUR,{0},UTC)", iHour), strUTC);
                }
                else if (rdProcessedData.Checked)
                {
                    strWhere += " and [ShowProcessed]=1";
                    sql = string.Format(@"SELECT FieldName as Header,HeaderDesc,ConversionFactor,ConversionShift,ConversionUnits as Units,[FileName],[Location] as myStation
                                    ,0 AS Active,MinVal,MaxVal,[Gap],[Rate],'' Status,cast('1900/01/01' as DATE) MinDate,cast('1900/01/01' as DATE) MaxDate,
                                    'SELECT t1.MinDate,t1.MaxDate,t1.MinValue,t1.MaxValue,t1.AvgValue, t2.totalpoints-t1.goodpoints badpoints, t1.goodpoints,t2.totalpoints
                                    FROM
                                    (Select Min({0}) MinDate,Max({0}) MaxDate,Min('+ [FieldName] +') MinValue,Max(' + FieldName +') MaxValue,Avg(' + FieldName +') AvgValue,
                                    count([UTC]) as goodpoints
                                    from ' + [FileName] + ' where ' + Header + ' is not null and ' + Header + ' not in (-99,-999,-9999) and {1}) t1,
                                    (Select count([UTC]) totalpoints
                                    from ' + [FileName] + ' where {1}) t2
                                    ' as sqlCommand FROM [DataMap] "
                                    + strWhere + " ORDER BY HeaderDesc", string.Format("DATEADD(HOUR,{0},UTC)", iHour), strUTC);

                }

                DataTable dt = new DataTable(); // objDB.AddDataset(constr, sql, "DataMap").Tables[0];
                dt.Columns.Add(new DataColumn("Header", typeof(System.String)));
                dt.Columns.Add(new DataColumn("HeaderDesc", typeof(System.String)));
                if (rdProcessedData.Checked)
                {
                    dt.Columns.Add(new DataColumn("ConversionFactor", typeof(System.Single)));
                    dt.Columns.Add(new DataColumn("ConversionShift", typeof(System.Single)));
                }
                dt.Columns.Add(new DataColumn("Units", typeof(System.String)));
                dt.Columns.Add(new DataColumn("FileName", typeof(System.String)));
                dt.Columns.Add(new DataColumn("myStation", typeof(System.String)));
                dt.Columns.Add(new DataColumn("Active", typeof(System.Int16)));
                dt.Columns.Add(new DataColumn("MinVal", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("MaxVal", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("Gap", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("Rate", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("Status", typeof(System.String)));

                dt.Columns.Add(new DataColumn("MinDate", typeof(System.DateTime)));
                dt.Columns.Add(new DataColumn("MaxDate", typeof(System.DateTime)));
                dt.Columns.Add(new DataColumn("MinValue", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("MaxValue", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("AvgValue", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("badpoints", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("goodpoints", typeof(System.Single)));
                dt.Columns.Add(new DataColumn("totalpoints", typeof(System.Single)));
               

                using (SqlConnection cnn = new SqlConnection(constr))
                {
                    cnn.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, cnn))
                    {
                        SqlDataReader reader = cmd.ExecuteReader();

                        LogTime = "Get Parent Data:" + DateTime.Now + "(" + DateTime.Now.Subtract(StartTime).TotalSeconds + ")";
                        Debug.WriteLine(LogTime);
                        CurrTime = DateTime.Now;

                        while (reader.Read())
                        {
                            DataRow newRow = dt.NewRow();
                            try
                            {
                                using (SqlConnection cnn2 = new SqlConnection(constr))
                                {
                                    cnn2.Open();
                                    using (SqlCommand cmd2 = new SqlCommand(reader["sqlCommand"].ToString(), cnn2))
                                    {
                                        SqlDataReader reader2 = cmd2.ExecuteReader();

                                        LogTime = reader["FileName"].ToString() + "," + reader["Header"].ToString() + ": " + DateTime.Now + "(" + DateTime.Now.Subtract(CurrTime).TotalSeconds + ")";
                                        Debug.WriteLine(LogTime);
                                        CurrTime = DateTime.Now;

                                        while (reader2.Read())
                                        {
                                                newRow["Header"] = reader["Header"];
                                                newRow["HeaderDesc"] = reader["HeaderDesc"];
                                                if (rdProcessedData.Checked)
                                                {
                                                    newRow["ConversionFactor"] = reader["ConversionFactor"];
                                                    newRow["ConversionShift"] = reader["ConversionShift"];
                                                }
                                                newRow["Units"] = reader["Units"];
                                                newRow["FileName"] = reader["FileName"];
                                                newRow["myStation"] = reader["myStation"];
                                                newRow["Active"] = reader["Active"];
                                                newRow["MinVal"] = reader["MinVal"];
                                                newRow["MaxVal"] = reader["MaxVal"];
                                                newRow["Gap"] = reader["Gap"];
                                                newRow["Rate"] = reader["Rate"];
                                                newRow["Status"] = reader["Status"];

                                                //Get min/max date, min/max value
                                                newRow["MinDate"] = reader2["MinDate"];
                                                newRow["MaxDate"] = reader2["MaxDate"];
                                                newRow["MinValue"] = reader2["MinValue"];
                                                newRow["MaxValue"] = reader2["MaxValue"];
                                                newRow["AvgValue"] = reader2["AvgValue"];
                                                newRow["badpoints"] = reader2["badpoints"];
                                                newRow["goodpoints"] = reader2["goodpoints"];
                                                newRow["totalpoints"] = reader2["totalpoints"];

                                                //get status
                                                if (reader2["MinValue"] == System.DBNull.Value)
                                                {
                                                    newRow["Status"] = Classes.CommonLib.DataStatus.NoData.ToString();
                                                }
                                                else if (long.Parse(newRow["badpoints"].ToString()) > long.Parse(newRow["goodpoints"].ToString()))
                                                {
                                                    newRow["Status"] = "Bad (Lack)";
                                                }
                                                else
                                                {
                                                    minValue = float.Parse(reader2["MinValue"].ToString());
                                                    maxValue = float.Parse(reader2["MaxValue"].ToString());
                                                    avgValue = float.Parse(reader2["AvgValue"].ToString());

                                                    strField = newRow["Header"].ToString();
                                                    strFile = newRow["FileName"].ToString();

                                                    if (newRow["MinVal"] != System.DBNull.Value && newRow["MaxVal"] != System.DBNull.Value)
                                                    {
                                                        dblMin = float.Parse(newRow["MinVal"].ToString());
                                                        dblMax = float.Parse(newRow["MaxVal"].ToString());
                                                    }
                                                    else
                                                    {
                                                        dblMin = -999;
                                                        dblMax = -999;
                                                    }

                                                    if (newRow["Gap"] != System.DBNull.Value)
                                                    {
                                                        dblGap = float.Parse(newRow["Gap"].ToString());
                                                    }
                                                    else
                                                    {
                                                        dblGap = -999;
                                                    }

                                                    if (newRow["Rate"] != System.DBNull.Value)
                                                    {
                                                        dblRate = float.Parse(newRow["Rate"].ToString());
                                                    }
                                                    else
                                                    {
                                                        dblRate = -999;
                                                    }

                                                    if (rdProcessedData.Checked)
                                                    {
                                                        if (dblMin != -999)
                                                        {
                                                            if (newRow["ConversionFactor"] != System.DBNull.Value && newRow["ConversionShift"] != System.DBNull.Value)
                                                            {
                                                                ConversionFactor = float.Parse(newRow["ConversionFactor"].ToString());
                                                                ConversionShift = float.Parse(newRow["ConversionShift"].ToString());
                                                            }
                                                            else
                                                            {
                                                                ConversionFactor = 1;
                                                                ConversionShift = 0;
                                                            }

                                                            dblMin = dblMin * ConversionFactor + ConversionShift;
                                                            dblMax = dblMax * ConversionFactor + ConversionShift;
                                                        }
                                                    }

                                                    dataStatus = CheckDataStatus(strBegin, strEnd, strField, strFile, dblMin, dblMax, dblGap, dblRate, out strBaddata);
                                                    if (dataStatus == Classes.CommonLib.DataStatus.Bad)
                                                    {
                                                        newRow["Status"] = "Bad (" + strBaddata + ")";
                                                    }
                                                    else
                                                    {
                                                        newRow["Status"] = Classes.CommonLib.DataStatus.Good.ToString();
                                                    }
                                                }
                                           
                                        }//end reader2
                                        reader2.Close();
                                    }//end cmd2
                                }//end conn2
                                dt.Rows.Add(newRow);
                            }
                            catch
                            {
                                LogTime = reader["FileName"].ToString() + "," + reader["Header"].ToString() + ", Error: " + DateTime.Now + "(" + DateTime.Now.Subtract(CurrTime).TotalSeconds + ")";
                                Debug.WriteLine(LogTime);
                                Debug.WriteLine(reader["sqlCommand"].ToString());
                                CurrTime = DateTime.Now;

                                // unverify data
                                newRow["Status"] = Classes.CommonLib.DataStatus.Unverified.ToString();
                            }
                            
                        } //end reader
                        reader.Close();
                    }//end cmd
                }//end conn


                grdParameters.DataSource = dt;
                grdParameters.DataBind();

                LogTime = "BindGrid: " + DateTime.Now + "(" + DateTime.Now.Subtract(CurrTime).TotalSeconds + ")";
                Debug.WriteLine(LogTime);
                CurrTime = DateTime.Now;

                LogTime = "Total: " + DateTime.Now + "(" + DateTime.Now.Subtract(StartTime).TotalSeconds + ")";
                Debug.WriteLine(LogTime);

                //this.col.BindToControl = this.grdParameters;
                //this.col.DataSource = table.DefaultView;
                //this.grdParameters.DataSource = this.col.DataSourcePaged;
                lblStatus.Visible = false;
            }
            catch (Exception ex)
            {
                lblStatus.Visible = true;
                lblStatus.Text = ex.Message;
            }
        }

        private Classes.CommonLib.DataStatus CheckDataStatus(string strBegin, string strEnd, string strField, string strFile
                                             , double dblMin, double dblMax, double dblGap, double dblRate, out string strBad)
        {
            Classes.CommonLib.DataStatus dataStatus = Classes.CommonLib.DataStatus.Unverified;
            DataTable dtCheck = new DataTable();
            string strSQL;

            dataStatus = Classes.CommonLib.DataStatus.Good;
            strBad = "";

            //Range.
            if (dblMin != -999 && dblMin != -999)
            {
                strSQL = "SELECT [UTC],[" + strField + "] FROM [" + strFile + "] " +
                         "WHERE ([UTC] BETWEEN '" + strBegin + "' AND '" + strEnd + "') AND ([" + strField + "]>-99) AND ([" + strField + "_Q]=0) AND (([" + strField + "]<"
                         + dblMin.ToString() + ") OR ([" + strField + "]>" + dblMax.ToString() + "))";
                dtCheck = objDB.AddDataset(constr, strSQL, "Range").Tables[0];
                if (dtCheck.Rows.Count > 0)
                {
                    strBad = "Range";
                    dataStatus = Classes.CommonLib.DataStatus.Bad;
                }
            }

            //Gap
            if (dblGap != -999)
            {
                strSQL = "; WITH TMP AS (SELECT [UTC],[" + strField + "],ROW_NUMBER() OVER (ORDER BY [UTC]) AS RN " +
                        "FROM [" + strFile + "] WHERE ([UTC] BETWEEN '" + strBegin + "' AND '" + strEnd + "') AND ([" + strField + "]>-99) AND ([" + strField + "_Q]=0)) " +
                        "SELECT A.[UTC],B.[UTC],(1440*CAST(B.[UTC]-A.[UTC] AS REAL)) AS [Gap] " +
                        "FROM TMP AS A LEFT JOIN TMP AS B ON B.RN=A.RN+1 " +
                        "WHERE ((1440*CAST(B.[UTC]-A.[UTC] AS FLOAT))>" + dblGap.ToString() + ");";
                dtCheck = objDB.AddDataset(constr, strSQL, "Gap").Tables[0];
                if (dtCheck.Rows.Count > 0)
                {
                    if (strBad != "")
                    {
                        strBad = strBad + "/Gap";
                    }
                    else
                    {
                        strBad = "Gap";
                    }

                    dataStatus = Classes.CommonLib.DataStatus.Bad;
                }
            }

            //Rate
            if (dblRate != -999)
            {
                strSQL = "; WITH TMP AS (SELECT [UTC],[" + strField + "],ROW_NUMBER() OVER (ORDER BY [UTC]) AS RN " +
                    "FROM [" + strFile + "] WHERE ([UTC] BETWEEN '" + strBegin + "' AND '" + strEnd + "') AND ([" + strField + "]>-99) AND ([" + strField + "_Q]=0)) " +
                    "SELECT A.[UTC],B.[UTC],A.[" + strField + "],B.[" + strField + "],ABS(B.[" + strField + "]-A.[" + strField + "])/(1440*CAST(B.[UTC]-A.[UTC] AS REAL)) " +
                    "FROM TMP AS A LEFT JOIN TMP AS B ON B.RN=A.RN+1 " +
                    "WHERE (ABS(B.[" + strField + "]-A.[" + strField + "])/(1440*CAST(B.[UTC]-A.[UTC] AS FLOAT))>" + dblRate + ")";
                dtCheck = objDB.AddDataset(constr, strSQL, "Gap").Tables[0];
                if (dtCheck.Rows.Count > 0)
                {
                    if (strBad != "")
                    {
                        strBad = strBad + "/Rate";
                    }
                    else
                    {
                        strBad = "Rate";
                    }

                    dataStatus = Classes.CommonLib.DataStatus.Bad;
                }
            }

            return dataStatus;
        }

        private void LoadChartData()
        {
            int i;
            int k;
            string header;
            string arrHeader;
            string units = "";
            string filename;
            //bool status;
            string query;
            
            string queryInterval="";
            int Interval=0;
            Double minY = Double.MaxValue;
            Double maxY = Double.MinValue;
            Double minY2 = Double.MaxValue;
            Double maxY2 = Double.MinValue;
            string strTitle = "";
            string strUTC;
            string timeType = "Date Time (UTC)"; ;
            int countHeader = 0;
            int iHour = 0;
            timeType = "UTC Time";
            bool bSecondYAxis = false;
            string unitY;
            string unitY2;
            bool bSameUnitY;
            bool bSameUnitY2;

            try
            {
                //convert utc time
                strUTC = "UTC";
                dfrom = DateTime.Parse(txtFrom.Text + " 00:00:00");
                dto = DateTime.Parse(txtTo.Text + " 23:59:59");
                if (rdTimeCST.Checked)
                {
                    timeType = "Date Time (CST)";
                    iHour = -6;// APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.CST);
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                }
                else if (rdTimeCDT.Checked)
                {
                    iHour = -5;// APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.DST);
                    timeType = "Date Time (CDT)";
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                }


                //Chart1.Titles.Add("Title1");
                if (lstStation.SelectedValue != "0")
                {
                    strTitle = lstStation.SelectedValue;
                }

                if (lstParams.SelectedValue != "0")
                {
                    if (strTitle == "")
                    {
                        strTitle = lstParams.SelectedValue;
                    }
                    else
                    {
                        strTitle = lstParams.SelectedValue + " (" + strTitle + ")";
                    }
                }

                Chart1.Titles["Title1"].Text = strTitle;
                Chart1.ChartAreas["ChartAreas1"].AxisX.Title = timeType;

                if (dto.Subtract(dfrom).Days < 3)
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisX.LabelStyle.Format = "yyyy-MM-dd HH:mm";
                }
                else
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisX.LabelStyle.Format = "yyyy-MM-dd";
                }

                //  *** fixed X axis
                Chart1.ChartAreas[0].AxisX.Minimum = dfrom.ToOADate();
                Chart1.ChartAreas[0].AxisX.Maximum = dto.ToOADate();

                if (grdParameters.Rows.Count > 0)
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Title = lstParams.SelectedValue.ToString() + " (" + grdParameters.Rows[0].Cells[colUnit].Text + ")";
                }
                else
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Title = lstParams.SelectedValue.ToString();
                }

                arrHeader = "";
                bSecondYAxis = false;
                unitY = "";
                unitY2 = "";
                bSameUnitY = true;
                bSameUnitY2 = true;

                for (k = 0; k < grdParameters.Rows.Count; k++)
                {
                    CheckBox ckb = ((CheckBox)grdParameters.Rows[k].FindControl("chkStatus"));

                    if (ckb.Checked)
                    {
                        header = grdParameters.Rows[k].Cells[colHeader].Text;
                        arrHeader = arrHeader + "," + header;
                        units += grdParameters.Rows[k].Cells[colHeader].Text + " (" + grdParameters.Rows[k].Cells[colUnit].Text + ")  ";
                        countHeader++;
                        filename = grdParameters.Rows[k].Cells[colFileName].Text;

                        //  get only good points
                        // data points
                        query = " SELECT {0} UTC," + header;
                        query += " FROM " + filename;
                        query += " WHERE (" + header + "_Q=0 or " + header + "_Q=3) AND ({0} between '" + dfrom.ToString(CommonLib.gFormatDatetime) + "' and '" + dto.ToString(CommonLib.gFormatDatetime) + "')";
                        query += " AND (" + header + " IS NOT NULL)";
                        query += " AND (" + header + " not in (-99,-999,-9999))";
                        query += " ORDER BY UTC";
                        query = string.Format(query, strUTC);

                        
                        // get interval data
                        queryInterval = " SELECT ROW_NUMBER() OVER(ORDER BY UTC) AS Row,UTC";
                        queryInterval += " FROM " + filename;
                        queryInterval += " WHERE (" + header + "_Q=0 or " + header + "_Q=3) AND ({0} between '" + dfrom.ToString(CommonLib.gFormatDatetime) + "' and '" + dto.ToString(CommonLib.gFormatDatetime) + "')";
                        queryInterval += " AND (" + header + " IS NOT NULL)";
                        queryInterval += " AND (" + header + " not in (-99,-999,-9999))";
                        queryInterval = string.Format(queryInterval, strUTC);

                        DataTable dt = objDB.AddDataset(constr, query, "DataMap").Tables[0];
                        DataTable dtNew = dt.Clone();

                        //  *** deal with missing points
                        try
                        {
                            query = @"SELECT datediff(minute,t1.UTC,t2.UTC) as delta,count(*) as countdelta
                                     FROM
                                     ({0}) t1
                                     INNER JOIN
                                     ({1}) t2
                                     ON t2.Row=t1.Row+1
                                     GROUP BY datediff(minute,t1.UTC,t2.UTC)
                                     ORDER BY datediff(minute,t1.UTC,t2.UTC)";
                            query = string.Format(query, queryInterval, queryInterval);
                            DataTable dtInterval = objDB.AddDataset(constr, query, "DataMapInterval").Tables[0];
                            if (dtInterval.Rows.Count > 0)
                            {
                                Interval = int.Parse(dtInterval.Rows[0][0].ToString());

                                DateTime startTime;
                                DateTime endTime;
                                DataRow rowNew;


                                for (i = 0; i < dt.Rows.Count - 1; i++)
                                {
                                    startTime = (DateTime)dt.Rows[i]["UTC"];
                                    endTime = (DateTime)dt.Rows[i + 1]["UTC"];

                                    //if (startTime > DateTime.Parse("4/19/2014 2:58:00 AM"))
                                    //{
                                    //    startTime = startTime;
                                    //}

                                    dtNew.ImportRow(dt.Rows[i]);
                                    while (endTime.Subtract(startTime).TotalMinutes > Interval)
                                    {
                                        startTime = startTime.AddMinutes(Interval);
                                        rowNew = dtNew.NewRow();
                                        rowNew["UTC"] = startTime;
                                        rowNew[1] = double.NaN;
                                        dtNew.Rows.Add(rowNew);
                                    }

                                    if (i == dt.Rows.Count - 2)
                                    {
                                        dtNew.ImportRow(dt.Rows[i + 1]);
                                    }
                                }

                                //Chart1.DataManipulator.InsertEmptyPoints(Interval, IntervalType.Minutes, header);
                                //Chart1.DataManipulator.InsertEmptyPoints(1, IntervalType.Hours, 0.5, IntervalType.Hours, header);
                            }
                        }
                        catch
                        {

                        }

                        // Convert UTC time in data table base on time mode
                        //ConvertDataByTimeType(ref dt);

                        //  Bind data
                        Chart1.Series.Add(header);
                        //Chart1.Series[header].Points.DataBindXY(dv, "UTC", dv, header);
                        //Chart1.Series[header].Points.DataBind(dv,"UTC", header,"Tooltip=" + header + ",Label=" + header + "_Q");
                        //Chart1.Series[header].Points.DataBind(dt.DefaultView, "UTC", header, "Tooltip=" + header);

                        if (dtNew.Rows.Count > dt.Rows.Count)
                        {
                            Chart1.Series[header].Points.DataBind(dtNew.DefaultView, "UTC", header, "Tooltip=" + header);
                        }
                        else
                        {
                            Chart1.Series[header].Points.DataBind(dt.DefaultView, "UTC", header, "Tooltip=" + header);
                        }

                        Chart1.Series[header].BorderWidth = 2;
                        Chart1.Series[header].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;
                        Chart1.Series[header].LegendText = grdParameters.Rows[k].Cells[colHeaderDesc].Text;
                       

                        CheckBox chkAxisY = ((CheckBox)grdParameters.Rows[k].FindControl("chkY"));
                        if (chkAxisY.Checked)
                        {
                            bSecondYAxis = true;
                            Chart1.Series[header].YAxisType = AxisType.Secondary;

                            if (unitY2 == "")
                            {
                                unitY2 = grdParameters.Rows[k].Cells[colUnit].Text;
                            }
                            else
                            {
                                if (unitY2 != grdParameters.Rows[k].Cells[colUnit].Text)
                                {
                                    bSameUnitY2 = false;
                                }
                            }
                        }
                        else
                        {
                            Chart1.Series[header].YAxisType = AxisType.Primary;
                            if (unitY == "")
                            {
                                unitY = grdParameters.Rows[k].Cells[colUnit].Text;
                            }
                            else
                            {
                                if (unitY != grdParameters.Rows[k].Cells[colUnit].Text)
                                {
                                    bSameUnitY = false;
                                }
                            }
                        }
                    }
                }
                
                //  *** Enable axis Y2
                if (bSecondYAxis)
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY2.Enabled = AxisEnabled.True;
                    Chart1.ChartAreas["ChartAreas1"].AxisY2.LabelStyle.Enabled = true;
                    
                }

                //  *** verify the Header to Y,Y2 Axis
                if (countHeader == 1)
                {
                    if (bSecondYAxis)
                    {
                        Chart1.ChartAreas["ChartAreas1"].AxisY2.Title = units;
                    }
                    else
                    {
                        Chart1.ChartAreas["ChartAreas1"].AxisY.Title = units;
                    }
                }
                else
                {
                    if (bSameUnitY)
                    {
                        Chart1.ChartAreas["ChartAreas1"].AxisY.Title = unitY;
                    }
                    else
                    {
                        Chart1.ChartAreas["ChartAreas1"].AxisY.Title = "";
                    }
                    if (bSecondYAxis)
                    {
                        if (bSameUnitY2)
                        {
                            Chart1.ChartAreas["ChartAreas1"].AxisY2.Title = unitY2;
                        }
                        else
                        {
                            Chart1.ChartAreas["ChartAreas1"].AxisY2.Title = "";
                        }
                    }
                }

                arrHeader = arrHeader.Substring(1, arrHeader.Length - 1);

                //  *** verify max,min for Y,Y2 axis
                foreach (Series series in Chart1.Series)
                {
                    if (series.Enabled)
                    {
                        foreach (DataPoint dp in series.Points)
                        {
                            if (!dp.IsEmpty)
                            {
                                double value = dp.YValues[0];

                                if (series.YAxisType == AxisType.Primary)
                                {
                                    if (value < minY)
                                        minY = value;
                                    if (value > maxY)
                                        maxY = value;
                                }
                                else
                                {
                                    if (value < minY2)
                                        minY2 = value;
                                    if (value > maxY2)
                                        maxY2 = value;
                                }
                            }
                        }
                    }
                }

                if ( minY != maxY)
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Minimum = minY - ((maxY - minY) / 100) * 5;
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Maximum = maxY + ((maxY - minY) / 100) * 5;
                }

                if (bSecondYAxis && minY2 != maxY2)
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY2.Minimum = minY2 - ((maxY2 - minY2) / 100) * 5;
                    Chart1.ChartAreas["ChartAreas1"].AxisY2.Maximum = maxY2 + ((maxY2 - minY2) / 100) * 5;
                }
                // Zoom in
                //Chart1.ChartAreas["ChartAreas1"].AxisX.ScaleView.IsZoomed 
                //  *** bind chart
                Chart1.DataBind();
                //Chart1.ChartAreas["ChartAreas1"].AxisX.MinorTickMark.Enabled = true;
                Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.Enabled = false;
                Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.Enabled = false;
                //Chart1.ChartAreas["ChartAreas1"].AxisY.MinorTickMark.Enabled = true;
                lblStatus.Visible = false;
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                lblStatus.Visible = true;
            }
        }
        public void ExportToFile(string strFileName)
        {
            try
            {
                using (StreamWriter fo = new StreamWriter(strFileName))
                {
                    fo.WriteLine("* Exported from EEMS at {0:yyyy-MM-dd HH:mm:ss}", DateTime.Now);
                    fo.WriteLine("$Format=1.0");

                    int ns = Chart1.Series.Where(s => s.Enabled).ToList().Count;
                    fo.WriteLine("$NumberOfSeries={0}", ns);
                    int count = 1;
                    foreach (Series series in Chart1.Series)
                    {
                        if (series.Enabled)
                        {
                            fo.WriteLine("$SeriesNumber={0}", count++);
                            //if (m_model != null) { fo.WriteLine("$BaseDate={0}", m_model.Timing.DateBase.ToString(StringConstants.FormatDate)); }
                            fo.WriteLine("$Column1={0} ({1})", series.LegendText, Chart1.ChartAreas["ChartAreas1"].AxisX.Title);
                            fo.WriteLine("$Column2={0} ({1})", series.LegendText, Chart1.ChartAreas["ChartAreas1"].AxisX.Title);                           
                            fo.WriteLine("{0}\t{1}", series.Points.Count, series.LegendText);
                            foreach (DataPoint pt in series.Points)
                            {
                                if (!pt.IsEmpty) fo.WriteLine("{0}\t{1}", pt.XValue, pt.YValues[0]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //CommonLib.ShowReadWriteFileError(strFileName, ex);
            }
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

        protected void grdParameters_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if ((string.IsNullOrEmpty(e.Row.Cells[colStatus].Text) != true) ||
                           (e.Row.Cells[colStatus].Text != "&nbsp;"))
                {
                    string result = e.Row.Cells[colStatus].Text;
                    if (result.IndexOf(Classes.CommonLib.DataStatus.Good.ToString()) != -1)
                    {
                        //e.Row.Cells[colStatus].Text = Classes.CommonLib.DataStatus.Good.ToString();
                        e.Row.BackColor = Classes.CommonLib.GetColorForDataStatus(Classes.CommonLib.DataStatus.Good);
                    }
                    else if (result.IndexOf(Classes.CommonLib.DataStatus.Bad.ToString()) != -1)
                    {
                        //e.Row.Cells[colStatus].Text = Classes.CommonLib.DataStatus.Bad.ToString();
                        e.Row.BackColor = Classes.CommonLib.GetColorForDataStatus(Classes.CommonLib.DataStatus.Bad);
                        //e.Row.BackColor = System.Drawing.Color.Aqua;

                    }
                    else if (result.IndexOf(Classes.CommonLib.DataStatus.NoData.ToString()) != -1)
                    {
                        //e.Row.Cells[colStatus].Text = Classes.CommonLib.DataStatus.NoData.ToString();
                        e.Row.BackColor = Classes.CommonLib.GetColorForDataStatus(Classes.CommonLib.DataStatus.NoData);
                        //e.Row.BackColor = System.Drawing.Color.Cornsilk;
                    }
                    else if (result.IndexOf(Classes.CommonLib.DataStatus.NoData.ToString()) != -1)
                    {
                        //e.Row.Cells[colStatus].Text = Classes.CommonLib.DataStatus.Unverified.ToString();
                        e.Row.BackColor = Classes.CommonLib.GetColorForDataStatus(Classes.CommonLib.DataStatus.Unverified);
                        //e.Row.BackColor = System.Drawing.Color.Cornsilk;
                    }
                }
            }
        }

        protected void lstStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadParameterList();
            //BindData();
        }

        protected void btnDownload_Click(object sender, ImageClickEventArgs e)
        {
            string header;
            string filename;
            string strTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            string strDirectory = UploadPath + strTime + "/";
            string strUTC = "UTC";
            try
            {
                dfrom = DateTime.Parse(txtFrom.Text + " 00:00:00");
                dto = DateTime.Parse(txtTo.Text + " 23:59:59");

                //convert utc time
                if (rdTimeCST.Checked)
                {
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", -6);
                }
                else if (rdTimeCDT.Checked)
                {
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", -5);
                }

                Directory.CreateDirectory(Server.MapPath(strDirectory));

                ZipFile zip = new ZipFile();

                for (int k = 0; k < grdParameters.Rows.Count; k++)
                {
                    CheckBox ckb = ((CheckBox)grdParameters.Rows[k].FindControl("chkStatus"));

                    if (ckb.Checked)
                    {
                        try
                        {
                            header = grdParameters.Rows[k].Cells[colHeader].Text;
                            filename = grdParameters.Rows[k].Cells[colFileName].Text;

                            query = " SELECT convert(varchar(16)," + strUTC + ",120) as Date_Time," + header;
                            query += " FROM " + filename;
                            query += " WHERE (" + header + "_Q=0 or " + header + "_Q=3) AND (" + strUTC + " between '" + dfrom.ToString(CommonLib.gFormatDatetime) + "' and '" + dto.ToString(CommonLib.gFormatDatetime) + "')";
                            query += " AND (" + header + " IS NOT NULL)";
                            query += " AND (" + header + " not in (-99,-999,-9999))";
                            query += " ORDER BY UTC";

                            DataTable dt = objDB.AddDataset(constr, query, "DataMap").Tables[0];

                            // Convert UTC time in data table base on time mode
                            //ConvertDataByTimeType(ref dt);

                            // create csv files in folder
                            Classes.CommonLib.Export2CSV(dt, strDirectory + header + "-" + filename + ".csv");

                            // add to zip file
                            zip.AddFile(Server.MapPath(strDirectory + header + "-" + filename + ".csv"), "RealTime");
                        }
                        catch (Exception ex1)
                        {
                            lblStatus.Text = ex1.Message;
                        }
                    }
                }

                //Download the zip files 
                HttpContext.Current.Response.Clear();
                //HttpContext.Current.Response.BufferOutput = false;
                string zipName = String.Format("RealTime{0}.zip", strTime);
                HttpContext.Current.Response.ContentType = "application/zip";
                HttpContext.Current.Response.AddHeader("content-disposition", "attachment; filename=" + zipName);
                zip.Save(HttpContext.Current.Response.OutputStream);
                Response.End();
                lblStatus.Text = "Download sucessfully";
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
            finally
            {
                if (Directory.Exists(Server.MapPath(strDirectory)))
                {
                    //In here, start looping and modify the path to create to add a number
                    //until you get the value needed
                    Directory.Delete(Server.MapPath(strDirectory), true);
                }
            }
        }

        /// <summary>
        /// Export DataTable to CSV
        /// </summary>
        /// <param name="searchResultsTable"></param>
        /// <param name="filename"></param>
        private void ExportTableToCSV(DataTable toExcel, string filename)
        {

            try
            {
                //HttpContext.Current.Response.Clear();
                //HttpContext.Current.Response.ClearHeaders();
                //HttpContext.Current.Response.ClearContent();
                //Loop through data table columns and output
                foreach (DataColumn column in toExcel.Columns)
                {
                    HttpContext.Current.Response.Write(column.ColumnName + ",");

                }
                HttpContext.Current.Response.Write(Environment.NewLine);

                //Loop through rows and output
                foreach (DataRow row in toExcel.Rows)
                {

                    for (int i = 0; i < toExcel.Columns.Count; i++)
                    {
                        HttpContext.Current.Response.Write(row[i].ToString().Replace(",", string.Empty) + ",");

                    }

                    HttpContext.Current.Response.Write(Environment.NewLine);

                }

                //output the csv file
                HttpContext.Current.Response.ContentType = "text/csv";
                HttpContext.Current.Response.AppendHeader(@"Content-Disposition", "attachment; filename=" + filename.Replace(",", "") + ";");
                HttpContext.Current.Response.End();
                //HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }

        protected void btnSearch_Click(object sender, ImageClickEventArgs e)
        {
            BindData();
        }

        protected void btnSubmit_Click(object sender, ImageClickEventArgs e)
        {
            LoadChartData();
            //Session["chart"] = Chart1;
            //Chart result = (Chart)Session["chart"];
            //Application["chart"] = Chart1;
            //mpe.Show();
        }

        protected void grdParameters_RowCreated(object sender, GridViewRowEventArgs e)
        {
            e.Row.Cells[colHeader].Visible = false;
            e.Row.Cells[colFileName].Visible = false;
        }

        protected void btnExportData_Click(object sender, EventArgs e)
        {
            string strDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            //Directory.CreateDirectory(Server.MapPath(strDirectory));
            //Chart result = (Chart)Session["chart"];
                Chart result = (Chart)Application["chart"];
            string fileName= strDirectory + "\\" + Chart1.Titles["Title1"].Text + ".dat";
            ExportToFile(fileName);                  
            
        }
    }
}