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
    public partial class ScenarioTemperature : System.Web.UI.Page
    {
        private DataTable dtData;
        const string sessionURLPath = "sessionURLPath";
        const string sessionFilePath = "sessionFilePath";
        const string sessionFileName = "sessionFileName";
        string UploadPath = System.Configuration.ConfigurationManager.AppSettings["UploadPath"].ToString() + "WaterTemperature/";
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString.ToString();
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();

        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetStartingTime();

                ScenarioHeader.funtionType = CommonLib.ScenarioFunction.WaterTemperature;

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
            BindCSVFile();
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
            ddlEBWEIRA_C.DataSource = listHeader;
            ddlEBWEIRA_C.DataBind();
            ddlEBWEIRA_C.SelectedIndex = 0;

            ddlGASASHDISA.DataSource = listHeader;
            ddlGASASHDISA.DataBind();
            ddlGASASHDISA.SelectedIndex = 0;

            ddlLMUNIT2A.DataSource = listHeader;
            ddlLMUNIT2A.DataBind();
            ddlLMUNIT2A.SelectedIndex = 0;

            ddlUTC.DataSource = listHeader;
            ddlUTC.DataBind();
            ddlUTC.SelectedIndex = 0;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string UserLogin = Page.User.Identity.Name;
            string serverPath = "";
            string filePath = "";
            string fileName = "";

            bool IsExisted = false;

            if (!isValidData()) return;

            try
            {
                query = String.Format(@"Select * from ScenarioTemperature Where UserName='{0}'", UserLogin);
                DataTable dtExist = objDB.AddDataset(constr, query, "Exist").Tables[0];
                if (dtExist.Rows.Count > 0) IsExisted = true;

                if (Page.Session[sessionFilePath] != null)
                {
                    filePath = Page.Session[sessionFilePath].ToString();
                }

                if (Page.Session[sessionURLPath] != null)
                {
                    serverPath = Page.Session[sessionURLPath].ToString();
                }
                if (Page.Session[sessionFileName] != null)
                {
                    fileName = Page.Session[sessionFileName].ToString();
                }

                if (IsExisted)
                {
                    if (filePath == "")
                    {
                        query = String.Format(@"Update ScenarioTemperature set UTC='{0}',EBWEIRA_C='{1}',GASASHDISA='{2}',LMUNIT2A='{3}' where UserName='{4}'"
                                              , ddlUTC.SelectedValue, ddlEBWEIRA_C.SelectedValue, ddlGASASHDISA.SelectedValue, ddlLMUNIT2A.SelectedValue, UserLogin);
                    }
                    else
                    {
                        query = String.Format(@"Update ScenarioTemperature set URLFilePath='{0}',UTC='{1}',EBWEIRA_C='{2}',GASASHDISA='{3}',LMUNIT2A='{4}',FilePath='{5}',FileName='{6}' where UserName='{7}'"
                                              , serverPath, ddlUTC.SelectedValue, ddlEBWEIRA_C.SelectedValue, ddlGASASHDISA.SelectedValue, ddlLMUNIT2A.SelectedValue, filePath, fileName, UserLogin);
                    }
                }
                else
                {
                    query = String.Format(@"Insert into ScenarioTemperature(URLFilePath,UTC,EBWEIRA_C,GASASHDISA,LMUNIT2A,UserName,FilePath,FileName)
                                                                     Values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}')",
                         serverPath, ddlUTC.SelectedValue, ddlEBWEIRA_C.SelectedValue, ddlGASASHDISA.SelectedValue, ddlLMUNIT2A.SelectedValue, UserLogin, filePath,fileName);
                }

                objDB.UpdateByString(constr, query);

                lblStatus.Text = "Update successfully.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }

        private bool isValidData()
        {
            DateTime validMin;
            DateTime validMax;
            try
            {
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

                double[] seepage = dtData.Rows.Cast<DataRow>()
                                     .Where(row => row[ddlEBWEIRA_C.SelectedValue] != DBNull.Value)
                                                .Select(row => double.Parse(row[ddlEBWEIRA_C.SelectedValue].ToString()))
                                                .ToArray<double>();

                double[] ashpond = dtData.Rows.Cast<DataRow>()
                                    .Where(row => row[ddlGASASHDISA.SelectedValue] != DBNull.Value)
                                               .Select(row => double.Parse(row[ddlGASASHDISA.SelectedValue].ToString()))
                                               .ToArray<double>();

                double[] loganmartin = dtData.Rows.Cast<DataRow>()
                                   .Where(row => row[ddlLMUNIT2A.SelectedValue] != DBNull.Value)
                                              .Select(row => double.Parse(row[ddlLMUNIT2A.SelectedValue].ToString()))
                                              .ToArray<double>();
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                return false;
            }
            return true;
        }


        private void InitData()
        {
            string UserLogin = Page.User.Identity.Name;
            string URLFilePath;
            query = string.Format("SELECT * FROM ScenarioTemperature where UserName='{0}'", UserLogin);
            DataTable dt = objDB.AddDataset(constr, query, "Realtimedata").Tables[0];
            if (dt.Rows.Count > 0)
            {

                URLFilePath = dt.Rows[0]["URLFilePath"].ToString();
                if (URLFilePath.Trim() != "")
                {
                    lblCSVFileName.Text = dt.Rows[0]["FileName"].ToString();
                    BindCSVFileInit(Server.MapPath(URLFilePath));

                    //set selectedvalue for dropdownlist
                    ddlEBWEIRA_C.SelectedValue = dt.Rows[0]["EBWEIRA_C"].ToString();
                    ddlGASASHDISA.SelectedValue = dt.Rows[0]["GASASHDISA"].ToString();
                    ddlLMUNIT2A.SelectedValue = dt.Rows[0]["LMUNIT2A"].ToString();
                }
            }
        }

    }
}
