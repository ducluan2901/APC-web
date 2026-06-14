using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using APCWeb.Classes;
using System.Drawing;

namespace APCWeb.Admin
{
    public partial class ScenarioAtmospheric : System.Web.UI.Page
    {
        private DataTable dtData;
        const string sessionURLPath = "sessionURLPath";
        const string sessionFilePath = "sessionFilePath";
        const string sessionFileName = "sessionFileName";
        string UploadPath = System.Configuration.ConfigurationManager.AppSettings["UploadPath"].ToString() + "AtmosphericData/";
        string constr = APCWeb.Classes.CommonLib.APCConnectionString; //System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();

        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetStartingTime();
                ScenarioHeader.funtionType = CommonLib.ScenarioFunction.Atmospheric;
                InitData();
            }
        }

        private void GetStartingTime()
        {
            string UserLogin = Page.User.Identity.Name;
            DateTime startTime = DateTime.MinValue;
            double numDays = 0;
            //get StartTime from database
            Classes.DBClass clsDB = new Classes.DBClass();
            clsDB.getScenarioTime(UserLogin, ref startTime, ref numDays);

            //exit if there is no data
            if (startTime == DateTime.MinValue || numDays == 0) return;

            htmlFrom.InnerText = startTime.ToString(CommonLib.gFormatDatetime);
            htmlTo.InnerText = startTime.AddDays(numDays).ToString(CommonLib.gFormatDatetime);
        }

        protected void btnViewData_Click(object sender, EventArgs e)
        {
            if (rdCSVfile.Checked)
            {
                BindCSVFile();
            }
            else if (rdRealtime.Checked)
            {
                BindRealtimeData();
            }
        }

        private void BindCSVFile()
        {
            string fileName;
            string UserLogin = Page.User.Identity.Name;
            tbMapping.Visible = true;

            if (fuCSV.PostedFile.FileName == string.Empty)
            {
                lblMsg.Visible = true;
                return;
            }
            else
            {
                //save the file 
                //restrict user to upload other file extenstion
                string[] FileExt = fuCSV.FileName.Split('.');
                string FileEx = FileExt[FileExt.Length - 1];
                if (FileEx.ToLower() == "csv")
                {
                    fileName = UploadPath + string.Format("T{0}.{1}", DateTime.Now.ToString("yyyyMMddHHmmss"), "csv");
                    Page.Session[sessionURLPath] = fileName;
                    Page.Session[sessionFilePath] = Server.MapPath(fileName);
                    Page.Session[sessionFileName] = fuCSV.FileName;
                    lblCSVFileName.Text = fuCSV.FileName;
                    fuCSV.SaveAs(Server.MapPath(fileName));
                }
                else
                {
                    lblMsg.Visible = true;
                    return;
                }
            }

            //create object for CSVReader and pass the stream
            CSVReader reader = new CSVReader(fuCSV.PostedFile.InputStream);

            //get the header
            string[] headers = reader.GetCSVLine();
            dtData = new DataTable();

            //add headers
            List<string> listHeader = new List<string>();
            //listHeader.Add("None");
            foreach (string strHeader in headers)
            {
                dtData.Columns.Add(strHeader);
                listHeader.Add(strHeader);
            }

            //bind dropdownlist
            BindDropdownlist(listHeader);

            string[] data;
            while ((data = reader.GetCSVLine()) != null)
                dtData.Rows.Add(data);
            Page.Session["dtData"] = dtData;

            //bind gridview: display only top 3 rows
            gvData.DataSource = dtData.Rows.Cast<System.Data.DataRow>().Take(5).CopyToDataTable(); // dt.Rows.Cast<DataRow>().Reverse().Take(5);
            gvData.DataBind();
        }

        private void BindCSVFileInit(string filename)
        {
            tbMapping.Visible = true;

            //create object for CSVReader and pass the stream
            CSVReader reader = new CSVReader(filename);

            //get the header
            string[] headers = reader.GetCSVLine();
            dtData = new DataTable();

            //add headers
            List<string> listHeader = new List<string>();
            //listHeader.Add("None");
            foreach (string strHeader in headers)
            {
                dtData.Columns.Add(strHeader);
                listHeader.Add(strHeader);
            }

            //bind dropdownlist
            BindDropdownlist(listHeader);

            string[] data;
            while ((data = reader.GetCSVLine()) != null)
                dtData.Rows.Add(data);
            //Page.Session["dtData"] = dtData;

            //bind gridview: display only top 3 rows
            gvData.DataSource = dtData.Rows.Cast<System.Data.DataRow>().Take(5).CopyToDataTable(); // dt.Rows.Cast<DataRow>().Reverse().Take(5);
            gvData.DataBind();
        }

        private void BindDropdownlist(List<string> listHeader)
        {
            ddlCloud.DataSource = listHeader;
            ddlCloud.DataBind();
            ddlCloud.SelectedIndex = 0;

            ddlEvap.DataSource = listHeader;
            ddlEvap.DataBind();
            ddlEvap.SelectedIndex = 0;

            ddlPatm.DataSource = listHeader;
            ddlPatm.DataBind();
            ddlPatm.SelectedIndex = 0;

            ddlRain.DataSource = listHeader;
            ddlRain.DataBind();
            ddlRain.SelectedIndex = 0;

            ddlSolsr.DataSource = listHeader;
            ddlSolsr.DataBind();
            ddlSolsr.SelectedIndex = 0;

            ddlTdry.DataSource = listHeader;
            ddlTdry.DataBind();
            ddlTdry.SelectedIndex = 0;

            ddlTwet.DataSource = listHeader;
            ddlTwet.DataBind();
            ddlTwet.SelectedIndex = 0;

            ddlUTC.DataSource = listHeader;
            ddlUTC.DataBind();
            ddlUTC.SelectedIndex = 0;

            ddlWindd.DataSource = listHeader;
            ddlWindd.DataBind();
            ddlWindd.SelectedIndex = 0;

            ddlWinds.DataSource = listHeader;
            ddlWinds.DataBind();
            ddlWinds.SelectedIndex = 0;
        }

        private void BindRealtimeData()
        {
            tbMapping.Visible = false;
            lblMsg.Visible = false;

            query = @"SELECT  UTC, MET_BAR_PAS AS [Atmospheric pressure (mh)], MET_TDRY_C AS [Air Temperature (C)], MET_HUM_PER AS [Humidity (%)], MET_RAIN_IN AS Rain, 
		                    MET_EVAP_IN AS [Evaporation], MET_RAD_WM2 AS [Solar Radiation], CLOUD,MET_SPD_MPS AS [Wind speed], MET_DIR_DEGTO AS [Wind direction]
                    FROM         dbo.GASMET
                    WHERE CONVERT(VARCHAR(10),UTC,104)=(select CONVERT(VARCHAR(10),MAX(UTC),104) from GASMET)";
            DataTable dt = objDB.AddDataset(constr, query, "Realtimedata").Tables[0];
            gvData.DataSource = dt.Rows.Cast<System.Data.DataRow>().Take(5).CopyToDataTable(); // dt.Rows.Cast<DataRow>().Reverse().Take(5);
            gvData.DataBind();
        }

        private bool isValidData()
        {
            DateTime validMin;
            DateTime validMax;
            try
            {
                if (rdRealtime.Checked) return true;

                validMin = DateTime.Parse(htmlFrom.InnerHtml);
                validMax = DateTime.Parse(htmlTo.InnerHtml);

                DataTable dtData = (DataTable)Page.Session["dtData"];
                DateTime[] dateUTC = dtData.Rows.Cast<DataRow>()
                                     .Where(row => row[ddlUTC.SelectedValue] != DBNull.Value)
                                                .Select(row => DateTime.Parse(row[ddlUTC.SelectedValue].ToString()))
                                                .ToArray<DateTime>();
                if (!(validMin >= dateUTC.Min() && validMax >= dateUTC.Min() && validMin <= dateUTC.Max() && validMax <= dateUTC.Max()))
                {
                    lblStatus.Text = "The time of imported data is out of valid range.";
                    return false;
                }
                
                double[] arrTdry = dtData.Rows.Cast<DataRow>()
                                         .Where(row => row[ddlTdry.SelectedValue] != DBNull.Value)
                                                    .Select(row => double.Parse(row[ddlTdry.SelectedValue].ToString()))
                                                    .ToArray<double>();

                double[] arrRain = dtData.Rows.Cast<DataRow>()
                                    .Where(row => row[ddlRain.SelectedValue] != DBNull.Value)
                                               .Select(row => double.Parse(row[ddlRain.SelectedValue].ToString()))
                                               .ToArray<double>();

                double[] arrSolsr = dtData.Rows.Cast<DataRow>()
                                   .Where(row => row[ddlSolsr.SelectedValue] != DBNull.Value)
                                              .Select(row => double.Parse(row[ddlSolsr.SelectedValue].ToString()))
                                              .ToArray<double>();

                double[] arrWinds = dtData.Rows.Cast<DataRow>()
                   .Where(row => row[ddlWinds.SelectedValue] != DBNull.Value)
                              .Select(row => double.Parse(row[ddlWinds.SelectedValue].ToString()))
                              .ToArray<double>();

                double[] arrPatm = dtData.Rows.Cast<DataRow>()
                                   .Where(row => row[ddlPatm.SelectedValue] != DBNull.Value)
                                              .Select(row => double.Parse(row[ddlPatm.SelectedValue].ToString()))
                                              .ToArray<double>();

                double[] arrTwet = dtData.Rows.Cast<DataRow>()
                                   .Where(row => row[ddlTwet.SelectedValue] != DBNull.Value)
                                              .Select(row => double.Parse(row[ddlTwet.SelectedValue].ToString()))
                                              .ToArray<double>();

                double[] arrEvap = dtData.Rows.Cast<DataRow>()
                      .Where(row => row[ddlEvap.SelectedValue] != DBNull.Value)
                                 .Select(row => double.Parse(row[ddlEvap.SelectedValue].ToString()))
                                 .ToArray<double>();

                double[] arrCloud = dtData.Rows.Cast<DataRow>()
                                  .Where(row => row[ddlCloud.SelectedValue] != DBNull.Value)
                                             .Select(row => double.Parse(row[ddlCloud.SelectedValue].ToString()))
                                             .ToArray<double>();

                double[] arrWindd = dtData.Rows.Cast<DataRow>()
                                   .Where(row => row[ddlWindd.SelectedValue] != DBNull.Value)
                                              .Select(row => double.Parse(row[ddlWindd.SelectedValue].ToString()))
                                              .ToArray<double>();


            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                return false;
            }
            return true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string UserLogin = Page.User.Identity.Name;
            string serverPath = "";
            string filePath = "";
            string fileName = "";
            bool IsExisted = false;

            //check data import valid or not
            if (!isValidData()) return;

            try
            {
                query = String.Format(@"Select * from ScenarioAtmospheric Where UserName='{0}'", UserLogin);
                DataTable dtExist = objDB.AddDataset(constr, query, "Exist").Tables[0];
                if (dtExist.Rows.Count > 0) IsExisted = true;

                if (rdRealtime.Checked)
                {
                    if (IsExisted)
                    {
                        query = String.Format(@"Update ScenarioAtmospheric set IsRealtime={0},UserName='{1}' where UserName='{2}'", "1", UserLogin, UserLogin);
                    }
                    else
                    {
                        query = String.Format(@"Insert into ScenarioAtmospheric(IsRealtime,UserName) values({0},'{1}')", "1", UserLogin);
                    }
                }
                else if (rdCSVfile.Checked)
                {
                    if (Page.Session[sessionFilePath] != null)
                    {
                        filePath = Page.Session[sessionFilePath].ToString();
                    }

                    if (Page.Session[sessionURLPath] != null)
                    {
                        serverPath = Page.Session[sessionURLPath].ToString();
                    }
                    if (Page.Session[sessionURLPath] != null)
                    {
                        fileName = Page.Session[sessionFileName].ToString();
                    }

                    if (IsExisted)
                    {
                        if (filePath == "")
                        {
                            query = String.Format(@"Update ScenarioAtmospheric set IsRealtime='{0}',UTC='{1}',Tdry='{2}',Rain='{3}',Solsr='{4}',Winds='{5}'
                                              ,Patm='{6}',Twet='{7}',Evap='{8}',Cloud='{9}',Windd='{10}' where UserName='{11}'",
                                                  "0",  ddlUTC.SelectedValue, ddlTdry.SelectedValue, ddlRain.SelectedValue, ddlSolsr.SelectedValue, ddlWinds.SelectedValue,
                                                  ddlPatm.SelectedValue, ddlTwet.SelectedValue, ddlEvap.SelectedValue, ddlCloud.SelectedValue, ddlWindd.SelectedValue, UserLogin);
                        }
                        else
                        {
                            query = String.Format(@"Update ScenarioAtmospheric set IsRealtime='{0}',URLFilePath='{1}',UTC='{2}',Tdry='{3}',Rain='{4}',Solsr='{5}',Winds='{6}'
                                              ,Patm='{7}',Twet='{8}',Evap='{9}',Cloud='{10}',Windd='{11}',FilePath='{12}',FileName='{13}' where UserName='{14}'",
                                                  "0", serverPath, ddlUTC.SelectedValue, ddlTdry.SelectedValue, ddlRain.SelectedValue, ddlSolsr.SelectedValue, ddlWinds.SelectedValue,
                                                  ddlPatm.SelectedValue, ddlTwet.SelectedValue, ddlEvap.SelectedValue, ddlCloud.SelectedValue, ddlWindd.SelectedValue, filePath, fileName, UserLogin);
                        }
                    }
                    else
                    {
                        query = String.Format(@"Insert into ScenarioAtmospheric
                                                (IsRealtime,
                                                URLFilePath,
                                                UTC,
                                                Tdry,
                                                Rain,
                                                Solsr,
                                                Winds,
                                                Patm,
                                                Twet,   
                                                Evap,
                                                Cloud,
                                                Windd,
                                                UserName,
                                                FilePath,
                                                [FileName]) Values ({0},'{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')",
                                                "0", 
                                                serverPath, 
                                                ddlUTC.SelectedValue, 
                                                ddlTdry.SelectedValue, 
                                                ddlRain.SelectedValue, 
                                                ddlSolsr.SelectedValue, 
                                                ddlWinds.SelectedValue,
                                                ddlPatm.SelectedValue, 
                                                ddlTwet.SelectedValue, 
                                                ddlEvap.SelectedValue, 
                                                ddlCloud.SelectedValue, 
                                                ddlWindd.SelectedValue, 
                                                UserLogin, 
                                                filePath,
                                                fileName);
                    }
                }
                objDB.UpdateByString(constr, query);
                lblStatus.Text = "Update successfully.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }

        private void InitData()
        {
            string UserLogin = Page.User.Identity.Name;
            string URLFilePath;
            query = string.Format("SELECT * FROM ScenarioAtmospheric where UserName='{0}'", UserLogin);
            DataTable dt = objDB.AddDataset(constr, query, "Realtimedata").Tables[0];
            if (dt.Rows.Count > 0)
            {
                if ((bool)dt.Rows[0]["IsRealtime"])
                {
                    rdRealtime.Checked = true;
                    BindRealtimeData();
                }
                else
                {
                    URLFilePath = dt.Rows[0]["URLFilePath"].ToString();
                    if (URLFilePath.Trim() != "")
                    {
                        rdCSVfile.Checked = true;
                        lblCSVFileName.Text = dt.Rows[0]["FileName"].ToString();
                        BindCSVFileInit(Server.MapPath(URLFilePath));

                        //set selectedvalue for dropdownlist
                        ddlCloud.SelectedValue = dt.Rows[0]["Cloud"].ToString();
                        ddlEvap.SelectedValue = dt.Rows[0]["Evap"].ToString();
                        ddlPatm.SelectedValue = dt.Rows[0]["Patm"].ToString();
                        ddlRain.SelectedValue = dt.Rows[0]["Rain"].ToString();
                        ddlSolsr.SelectedValue = dt.Rows[0]["Solsr"].ToString();
                        ddlTdry.SelectedValue = dt.Rows[0]["Tdry"].ToString();
                        ddlTwet.SelectedValue = dt.Rows[0]["Twet"].ToString();
                        ddlUTC.SelectedValue = dt.Rows[0]["UTC"].ToString();
                        ddlWindd.SelectedValue = dt.Rows[0]["Windd"].ToString();
                        ddlWinds.SelectedValue = dt.Rows[0]["Winds"].ToString();
                    }
                }
            }
            else
            {
                rdRealtime.Checked = true;
                BindRealtimeData();
            }
        }
    }
}