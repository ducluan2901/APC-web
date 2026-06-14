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
    public partial class ScenarioData : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        string UploadPath = System.Configuration.ConfigurationManager.AppSettings["UploadPath"].ToString() + "RealtimeData/";
        DateTime dfrom;
        DateTime dto;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;
        
        int colHeaderDesc = 1;
        int colHeader = 2;
        int colUnit = 3;
        int colFileName = 4;
        int colStatus = 11;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                HttpContext.Current.Response.Clear();

                if (txtFrom.Text.Trim() == "")
                {
                    txtFrom.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    CalendarExtenderFrom.SelectedDate = DateTime.Now;
                    txtTo.Text = DateTime.Now.AddDays(7).ToString("yyyy-MM-dd");
                    CalendarExtenderTo.SelectedDate = DateTime.Now.AddDays(7);
                }
                LoadStationList();
                LoadParameterList();
                BindData();
            }
        }


        private void LoadStationList()
        {
            //lstParams.Items.Clear();
            string query = @"SELECT distinct [Location] FROM [ProjectedData] ORDER BY  [Location]";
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
                query = @"SELECT distinct [Parameter] FROM [ProjectedData] ORDER BY  [Parameter]";
            }
            else
            {
                query = string.Format("SELECT distinct [Parameter] FROM [ProjectedData] WHERE [Location]='{0}' ORDER BY [Parameter]", station.Replace("'", "''"));
            }

            lstParams.Items.Clear();
            lstParams.Items.Add(new ListItem("All parameters", "0"));
            DataTable table = new DataTable();
            table = objDB.AddDataset(constr, query, "Parameter").Tables[0];
            lstParams.DataSource = table;
            lstParams.DataBind();
        }

        private void BindData()
        {
            string station = lstStation.SelectedValue;
            string param = lstParams.SelectedValue;
            string strWhere = "Where 1=1";

            string sql = "";
            float minRange = 0;
            float maxRange = 0;
            float minValue = 0;
            float maxValue = 0;
            float avgValue = 0;
            float ConversionShift = 0;
            float ConversionFactor = 0;
            bool isOK;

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
                    iHour = APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.CST);
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                }
                else if (rdTimeCDT.Checked)
                {
                    iHour = APCWeb.Classes.CommonLib.GetHourFromUTC(dfrom, Classes.CommonLib.TypeDate.DST);
                    strUTC = string.Format("DATEADD(HOUR,{0},UTC)", iHour);
                }
                strUTC = strUTC + " between ''" + txtFrom.Text + " 00:00:00" + "'' and ''" + txtTo.Text + " 23:59:59" + "''";
                

                if (rdRawData.Checked)
                {
                    strWhere += " and [ShowRaw]=1";
                    sql = string.Format(@"SELECT [Header],HeaderDesc,Units,[FileName],[Location] as myStation,0 AS Active,MinVal,MaxVal,0 Status,cast('1900/01/01' as DATE) MinDate,cast('1900/01/01' as DATE) MaxDate,
                                    'Select Min({0}) MinDate,Max({0}) MaxDate,Min('+ [Header] +') MinValue,Max(' + Header +') MaxValue,Avg(' + Header +') AvgValue from ' + [FileName] 
                                    + ' where ' + Header + ' is not null and ' + Header + ' not in (-99,-999,-9999) and {1} "
                                    + "' as sqlCommand FROM [ProjectedData] " + strWhere + " ORDER BY HeaderDesc", string.Format("DATEADD(HOUR,{0},UTC)", iHour), strUTC);
                }
                else if (rdProcessedData.Checked)
                {
                    strWhere += " and [ShowProcessed]=1";
                    sql = string.Format(@"SELECT FieldName as Header,HeaderDesc,ConversionFactor,ConversionShift,ConversionUnits as Units,[FileName],[Location] as myStation,0 AS Active,MinVal,MaxVal,0 Status,cast('1900/01/01' as DATE) MinDate,cast('1900/01/01' as DATE) MaxDate,
                                    'Select Min({0}) MinDate,Max({0}) MaxDate,Min('+ [FieldName] +') MinValue,Max(' + FieldName +') MaxValue,Avg(' + FieldName +') AvgValue from ' + [FileName] 
                                    + ' where ' + FieldName + ' is not null and ' + FieldName + ' not in (-99,-999,-9999) "
                                    + "' as sqlCommand FROM [ProjectedData] " + strWhere + " ORDER BY HeaderDesc", string.Format("DATEADD(HOUR,{0},UTC)", iHour), strUTC);
                }
                DataTable dt = objDB.AddDataset(constr, sql, "ProjectedData").Tables[0];
                dt.Columns.Add(new DataColumn("MinValue", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("MaxValue", typeof(System.Double)));
                dt.Columns.Add(new DataColumn("AvgValue", typeof(System.Double)));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataTable dtTemp = objDB.AddDataset(constr, dt.Rows[i]["sqlCommand"].ToString(), "MinMaxValue").Tables[0];

                    if (dtTemp.Rows.Count > 0)
                    {
                        //Get min/max date, min/max value
                        dt.Rows[i]["MinDate"] = dtTemp.Rows[0]["MinDate"];
                        dt.Rows[i]["MaxDate"] = dtTemp.Rows[0]["MaxDate"];
                        dt.Rows[i]["MinValue"] = dtTemp.Rows[0]["MinValue"];
                        dt.Rows[i]["MaxValue"] = dtTemp.Rows[0]["MaxValue"];
                        dt.Rows[i]["AvgValue"] = dtTemp.Rows[0]["AvgValue"];

                        //get status
                        try
                        {
                            isOK = true;
                            if (dtTemp.Rows[0]["MinValue"] == System.DBNull.Value)
                            {
                                dt.Rows[i]["Status"] = Classes.CommonLib.DataStatus.Unverified;
                                isOK = false;
                            }
                            else
                            {
                                minRange = float.Parse(dt.Rows[i]["MinVal"].ToString());
                                maxRange = float.Parse(dt.Rows[i]["MaxVal"].ToString());
                            }

                            if (dtTemp.Rows[0]["MinValue"] == System.DBNull.Value)
                            {
                                dt.Rows[i]["Status"] = Classes.CommonLib.DataStatus.NoData;
                                isOK = false;
                            }
                            else
                            {
                                minValue = float.Parse(dtTemp.Rows[0]["MinValue"].ToString());
                                maxValue = float.Parse(dtTemp.Rows[0]["MaxValue"].ToString());
                            }

                            if (isOK)
                            {
                                if (rdProcessedData.Checked)
                                {
                                    ConversionFactor = float.Parse(dt.Rows[i]["ConversionFactor"].ToString());
                                    ConversionShift = float.Parse(dt.Rows[i]["ConversionShift"].ToString());
                                    minRange = minRange * ConversionFactor + ConversionShift;
                                    maxRange = maxRange * ConversionFactor + ConversionShift;
                                }

                                if (minValue >= minRange && maxValue >= minRange && minValue <= maxRange && maxValue <= maxRange)
                                {
                                    // Good data
                                    dt.Rows[i]["Status"] = Classes.CommonLib.DataStatus.Good;
                                }
                                else
                                {
                                    // Bad data
                                    dt.Rows[i]["Status"] = Classes.CommonLib.DataStatus.Bad;
                                }
                            }
                        }
                        catch
                        {
                            // unverify data
                            dt.Rows[i]["Status"] = Classes.CommonLib.DataStatus.Unverified;
                        }
                    }
                }

                grdParameters.DataSource = dt;
                grdParameters.DataBind();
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

        public void btnSubmit_Click(object sender, EventArgs e)
        {
            LoadChartData();
            mpe.Show();
        }

        private void LoadChartData()
        {
            int k;
            string header;
            string arrHeader;
            string units = "";
            string filename;
            //bool status;
            string query;
            Double min = Double.MaxValue;
            Double max = Double.MinValue;
            string strTitle = "";
            int countHeader = 0;
            string strUTC;
            int iHour = 0;
            string timeType = "Date Time (UTC)";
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
                //Chart1.ChartAreas.Add("ChartAreas1");
                //Chart1.ChartAreas["ChartAreas1"].AxisX.Title = timeType;
                //Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor = System.Drawing.Color.Red;
                //Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor = System.Drawing.Color.Gray;
                //Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.DashDotDot;
                //Chart1.ChartAreas["ChartAreas1"].AxisX.LabelStyle.Format = "yyyy-MM-dd";
                if (grdParameters.Rows.Count > 0)
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Title = lstParams.SelectedValue.ToString() + " (" + grdParameters.Rows[0].Cells[colUnit].Text + ")";
                }
                else
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Title = lstParams.SelectedValue.ToString();
                }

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

                //Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor = System.Drawing.Color.Blue;
                ////Chart1.ChartAreas["ChartAreas1"].AxisY.Minimum = 0;
                //Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor = System.Drawing.Color.Gray;
                //Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.DashDotDot;
                //Chart1.ChartAreas["ChartAreas1"].AxisY.LabelStyle.Format = "F2";
                ////Chart1.ChartAreas["ChartAreas1"].AxisY.Maximum = 200;

                arrHeader = "";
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

                        query = " SELECT {0} UTC," + header;
                        query += " FROM " + filename;
                        query += " WHERE ({0} between '" + dfrom.ToString(CommonLib.gFormatDatetime) + "' and '" + dto.ToString(CommonLib.gFormatDatetime) + "')";
                        query += " AND (" + header + " IS NOT NULL)";
                        query += " AND (" + header + " not in (-99,-999,-9999))";
                        query += " ORDER BY UTC";
                        query = string.Format(query, strUTC);

                        DataTable dt = objDB.AddDataset(constr, query, "ProjectedData").Tables[0];

                        // Convert UTC time in data table base on time mode
                        //ConvertDataByTimeType(ref dt);

                        Chart1.Series.Add(header);
                        //Chart1.Series[header].Points.DataBindXY(dv, "UTC", dv, header);
                        //Chart1.Series[header].Points.DataBind(dv,"UTC", header,"Tooltip=" + header + ",Label=" + header + "_Q");
                        Chart1.Series[header].Points.DataBind(dt.DefaultView, "UTC", header, "Tooltip=" + header);
                        Chart1.Series[header].BorderWidth = 2;
                        Chart1.Series[header].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;
                        Chart1.Series[header].LegendText = grdParameters.Rows[k].Cells[colHeaderDesc].Text;

                        //deal with missing points
                        Chart1.DataManipulator.InsertEmptyPoints(1, IntervalType.Hours, header);
                    }
                }

                if (countHeader == 1)
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Title = units;
                }
                else
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Title = "";
                }

                arrHeader = arrHeader.Substring(1, arrHeader.Length - 1);

                foreach (Series series in Chart1.Series)
                {
                    if (series.Enabled)
                    {
                        foreach (DataPoint dp in series.Points)
                        {
                            double value = dp.YValues[0];
                            if (value < min)
                                min = value;
                            if (value > max)
                                max = value;
                        }
                    }
                }

                if (min != 0 && max != 0 && min != max)
                {
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Minimum = min - ((max - min) / 100) * 5;
                    Chart1.ChartAreas["ChartAreas1"].AxisY.Maximum = max + ((max - min) / 100) * 5;

                    Chart1.DataBind();
                }

                lblStatus.Visible = false;
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                lblStatus.Visible = true;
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
                    int result = Convert.ToInt32(e.Row.Cells[colStatus].Text);
                    if (result == (int)Classes.CommonLib.DataStatus.Good)
                    {
                        e.Row.Cells[colStatus].Text = Classes.CommonLib.DataStatus.Good.ToString();
                        e.Row.BackColor = Classes.CommonLib.GetColorForDataStatus(Classes.CommonLib.DataStatus.Good);
                    }
                    else if (result == (int)Classes.CommonLib.DataStatus.Bad)
                    {
                        e.Row.Cells[colStatus].Text = Classes.CommonLib.DataStatus.Bad.ToString();
                        e.Row.BackColor = Classes.CommonLib.GetColorForDataStatus(Classes.CommonLib.DataStatus.Bad);
                        //e.Row.BackColor = System.Drawing.Color.Aqua;

                    }
                    else if (result == (int)Classes.CommonLib.DataStatus.NoData)
                    {
                        e.Row.Cells[colStatus].Text = Classes.CommonLib.DataStatus.NoData.ToString();
                        e.Row.BackColor = Classes.CommonLib.GetColorForDataStatus(Classes.CommonLib.DataStatus.NoData);
                        //e.Row.BackColor = System.Drawing.Color.Cornsilk;
                    }
                    else if (result == (int)Classes.CommonLib.DataStatus.Unverified)
                    {
                        e.Row.Cells[colStatus].Text = Classes.CommonLib.DataStatus.Unverified.ToString();
                        e.Row.BackColor = Classes.CommonLib.GetColorForDataStatus(Classes.CommonLib.DataStatus.Unverified);
                        //e.Row.BackColor = System.Drawing.Color.Cornsilk;
                    }
                }
            }
        }

        protected void lstStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadParameterList();
          
        }

        protected void btnDownload_Click(object sender, ImageClickEventArgs e)
        {
            string header;
            string filename;
            string strTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            string strDirectory = UploadPath + strTime + "/";
            string strUTC="UTC";
            int iHour;
            try
            {
                dfrom = DateTime.Parse(txtFrom.Text + " 00:00:00");
                dto = DateTime.Parse(txtTo.Text + " 23:59:59");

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

                            query = " SELECT convert(varchar(16),{0},120) Date_Time," + header;
                            query += " FROM " + filename;
                            query += " WHERE ({0} between '" + dfrom.ToString(CommonLib.gFormatDatetime) + "' and '" + dto.ToString(CommonLib.gFormatDatetime) + "')";
                            query += " AND (" + header + " IS NOT NULL)";
                            query += " AND (" + header + " not in (-99,-999,-9999))";
                            query += " ORDER BY UTC";
                            query = string.Format(query, strUTC);

                            DataTable dt = objDB.AddDataset(constr, query, "ProjectedData").Tables[0];

                            // Convert UTC time in data table base on time mode
                            //ConvertDataByTimeType(ref dt);

                            // create csv files in folder
                            Classes.CommonLib.Export2CSV(dt, strDirectory + header + "-" + filename + ".csv");

                            // add to zip file
                            zip.AddFile(Server.MapPath(strDirectory + header + "-" + filename + ".csv"), "Scenario");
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
                string zipName = String.Format("Scenario{0}.zip", strTime);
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

        protected void grdParameters_RowCreated(object sender, GridViewRowEventArgs e)
        {
            e.Row.Cells[colHeader].Visible = false;
            e.Row.Cells[colFileName].Visible = false;
        }
    }
}