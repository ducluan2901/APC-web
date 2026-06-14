using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using System.Web.UI.DataVisualization.Charting;
using APCWeb.Classes;


namespace APCWeb
{
    public partial class ScenarioBuilder : System.Web.UI.Page
    {
        //string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;

        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;

        private DataTable dtData;
        const string sessionURLPath = "sessionURLPath";
        const string sessionFilePath = "sessionFilePath";
        const string sessionFileName = "sessionFileName";
        string UploadPath = System.Configuration.ConfigurationManager.AppSettings["UploadPath"].ToString() + "ScenarioBuilder/";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GetStartingTime();

                ScenarioHeader.funtionType = CommonLib.ScenarioFunction.ScenarioBuilder;

                //Bind FillDropdownParam
                //FillDropdownUser();

                //Bind ScenarioList
                BindList();

                grdList.SelectedIndex = 0;

                BindDetail();
            }
        }

        //private void FillDropdownUser()
        //{
        //    string Logon = Page.User.Identity.Name;
        //    query = @"SELECT UserName FROM aspnet_Users";
        //    DataTable rules = objDB.AddDataset(constr, query, "ScenarioParam").Tables[0];
        //    if (rules.Rows.Count > 0)
        //    {
        //        cmbUser.DataSource = rules;
        //        cmbUser.DataBind();
        //    }
        //    cmbUser.SelectedValue = Logon;

        //    if (APCWeb.Classes.CommonLib.GetLoginRole(Logon) == APCWeb.Classes.CommonLib.LoginRole.Normal)
        //    {
        //        cmbUser.Enabled = false;
        //    }
        //    else
        //    {
        //        cmbUser.Enabled = true;
        //    }
        //}

        protected void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindList();

            BindDetail();
        }

        #region Grid List
        private void BindList()
        {
            string UserName;
            try
            {
                UserName = Page.User.Identity.Name;

                //Bind ScenarioList
                if (CommonLib.gFilterByUser)
                {
                    query = string.Format(@"Select * from ScenarioList where CreatedBy='{0}' order by ID", UserName);
                }
                else
                {
                    query = string.Format(@"Select * from ScenarioList order by ID");
                }

                DataTable rules = objDB.AddDataset(constr, query, "ScenarioList").Tables[0];
                if (rules.Rows.Count > 0)
                {
                    grdList.DataSource = rules;
                    grdList.DataBind();
                    //grdList.SelectedIndex = 0;
                    trDetail.Visible = true;
                }
                else
                {
                    rules.Rows.Add(rules.NewRow());
                    grdList.DataSource = rules;
                    grdList.DataBind();

                    int TotalColumns = grdList.Rows[0].Cells.Count;
                    grdList.Rows[0].Cells.Clear();
                    grdList.Rows[0].Cells.Add(new TableCell());
                    grdList.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                    grdList.Rows[0].Cells[0].Text = "No Record Found";

                    HiddenSelectedListID.Value = "";
                    trDetail.Visible = false;
                    return;
                }


                //load detail
                //BindDetail();
            }
            catch
            {

            }
        }

        protected void grdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDetail();
        }

        private void BindDetail()
        {
            try
            {
                HiddenSelectedListID.Value = grdList.SelectedDataKey.Value.ToString();
                trCSV.Visible = false;
                trDetail.Visible = false;

                DataTable dt = objDB.AddDataset(constr, string.Format("Select IsCSV from ScenarioList where ID={0}", HiddenSelectedListID.Value), "IsCSVFile").Tables[0];
                if (dt.Rows.Count > 0 && (bool)dt.Rows[0][0])
                {
                    trCSV.Visible = true;
                    BindDetail_FromCSV();

                    //load chart
                    LoadChart_FromCSV();
                }
                else
                {
                    trDetail.Visible = true;
                    BindDetail_FromBuilder();

                    //load chart
                    LoadChart_FromBuilder("");
                }
            }
            catch
            {
                HiddenSelectedListID.Value = "";
            }
        }

        protected void grdList_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdList.EditIndex = -1;
            BindList();
            BindDetail();
        }
        protected void grdList_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            //Label lblId = (Label)grdList.Rows[e.RowIndex].FindControl("lblId");
            int id = (int)grdList.DataKeys[e.RowIndex].Value;

            TextBox txtName = (TextBox)grdList.Rows[e.RowIndex].FindControl("txtName");
            TextBox txtDescription = (TextBox)grdList.Rows[e.RowIndex].FindControl("txtDescription");
            CheckBox chkCSV = (CheckBox)grdList.Rows[e.RowIndex].FindControl("chkCSV");

            query = String.Format(@"Update ScenarioList set Name='{0}',Description='{1}',isCSV={2} Where ID={3}"
                , txtName.Text, txtDescription.Text, chkCSV.Checked ? 1 : 0, id);
            objDB.UpdateByString(constr, query);
            grdList.EditIndex = -1;
            BindList();
            BindDetail();

        }
        protected void grdList_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //Label lblId = (Label)grdList.Rows[e.RowIndex].FindControl("lblId");
            int id = (int)grdList.DataKeys[e.RowIndex].Value;

            //Delete Scenario List
            query = String.Format("Delete ScenarioList Where ID={0}", id);
            objDB.DeleteByString(constr, query);

            //Delete all ScenarioData belong it
            query = String.Format("Delete ScenarioData Where Scenario={0}", id);
            objDB.DeleteByString(constr, query);

            BindList();
            BindDetail();
        }
        protected void grdList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int ScenarioID = 0;
            int ParamID = 0;
            if (e.CommandName.Equals("Insert"))
            {
                try
                {
                    string UserName = Page.User.Identity.Name;
                    TextBox txtName = (TextBox)grdList.FooterRow.FindControl("txtNewName");
                    TextBox txtDescription = (TextBox)grdList.FooterRow.FindControl("txtNewDescription");
                    CheckBox chkCSV = (CheckBox)grdList.FooterRow.FindControl("chkNewCSV");

                    //Insert ScenarioList
                    query = String.Format(@"Insert into ScenarioList(CreatedBy,Name,Description,isCSV) 
                                    Values ('{0}','{1}','{2}',{3})"
                        , UserName, txtName.Text, txtDescription.Text, chkCSV.Checked ? 1 : 0);
                    objDB.InsertByString(constr, query);

                    //Insert all params into ScenarioData
                    //- Get Scenario
                    query = String.Format(@"Select max(ID) from ScenarioList");
                    DataTable dtScenarioList = objDB.AddDataset(constr, query, "ScenarioList").Tables[0];

                    if (dtScenarioList.Rows.Count > 0)
                    {
                        ScenarioID = int.Parse(dtScenarioList.Rows[0][0].ToString());

                        query = String.Format(@"Select * from SchemeParam");
                        DataTable dtParam = objDB.AddDataset(constr, query, "SchemeParam").Tables[0];
                        for (int i = 0; i < dtParam.Rows.Count; i++)
                        {
                            ParamID = int.Parse(dtParam.Rows[i]["ID"].ToString());
                            query = String.Format(@"Insert into ScenarioData(Scenario,Param,Weekday,Weekend)
                                    Values ({0},{1},{2},{3})", ScenarioID, ParamID, 0, 0);

                            objDB.InsertByString(constr, query);
                        }

                        BindList();

                        BindDetail();
                    }
                }
                catch
                {

                }

            }
        }
        protected void grdList_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdList.EditIndex = e.NewEditIndex;
            BindList();
            
            grdList.SelectedIndex = grdList.EditIndex;
            BindDetail();
        }
        #endregion

        #region Detail
        private void BindDetail_FromBuilder()
        {
            int ListID = 0;
            try
            {
                if (HiddenSelectedListID.Value != "")
                {
                    ListID = int.Parse(HiddenSelectedListID.Value);
                }
                else
                {
                    return;
                }

                query = string.Format(@"Select t1.ID,t1.Param,t2.Name ParamName,t1.Scenario,t1.StartTime
		                                        		,t1.Weekday,case t1.Weekday when 0 then '' else t3.Name end WeekdayName,t1.WeekdayOffset
		                                                ,t1.Weekend,case t1.Weekend when 0 then '' else t4.Name end WeekendName,t1.WeekendOffset
                                        from ScenarioData t1 inner join SchemeParam t2 on t1.Param=t2.ID and t1.Scenario={0}
	                                        left outer join SchemeList t3 on t1.Weekday=t3.ID
	                                        left outer join SchemeList t4 on t1.Weekend=t4.ID
                                            order by ID", ListID);

                DataTable rules = objDB.AddDataset(constr, query, "ScenarioList").Tables[0];
                if (rules.Rows.Count > 0)
                {
                    grdDetail.DataSource = rules;
                    grdDetail.DataBind();
                }
                else
                {
                    rules.Rows.Add(rules.NewRow());
                    grdDetail.DataSource = rules;
                    grdDetail.DataBind();

                    int TotalColumns = grdDetail.Rows[0].Cells.Count;
                    grdDetail.Rows[0].Cells.Clear();
                    grdDetail.Rows[0].Cells.Add(new TableCell());
                    grdDetail.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                    grdDetail.Rows[0].Cells[0].Text = "No Record Found";
                }
            }
            catch
            {

            }
        }

        protected void grdDetail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //int OptionID = 0;
            //try
            //{
            //    OptionID = int.Parse(cmbScenarioRuleID.SelectedValue);

            //    // Bind Machine
            //    query = "Select distinct Site from ScenarioConstants order by Site";
            //    DataTable sites = objDB.AddDataset(constr, query, "Site").Tables[0];

            //    if (e.Row.RowType == DataControlRowType.DataRow)
            //    {
            //        //Machine
            //        DropDownList cmbSite = (DropDownList)e.Row.FindControl("cmbSite");
            //        if (cmbSite != null)
            //        {
            //            cmbSite.DataSource = sites;
            //            cmbSite.DataTextField = "Site";
            //            cmbSite.DataValueField = "Site";
            //            cmbSite.DataBind();
            //            //cmbSite.SelectedValue = grdDetail.DataKeys[e.Row.RowIndex].Values["Site"].ToString();
            //        }
            //    }
            //    if (e.Row.RowType == DataControlRowType.Footer)
            //    {
            //        //Machine
            //        DropDownList cmbNewSite = (DropDownList)e.Row.FindControl("cmbNewSite");
            //        cmbNewSite.DataSource = sites;
            //        cmbNewSite.DataBind();
            //    }
            //}
            //catch
            //{

            //}
        }

        protected void grdDetail_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdDetail.EditIndex = -1;
            BindDetail_FromBuilder();
        }
        protected void grdDetail_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int param = 0;
            int weekday = 0;
            int weekend = 0;
            DateTime starttime = DateTime.Now;
            double weekdayoffset = 0;
            double weekendoffset = 0;

            try
            {
                //Label lblId = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblId");
                int id = (int)grdDetail.DataKeys[e.RowIndex].Value;

                TextBox txtStarttime = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtStarttime");
                DropDownList cmbParam = (DropDownList)grdDetail.Rows[e.RowIndex].FindControl("cmbParam");
                DropDownList cmbWeekday = (DropDownList)grdDetail.Rows[e.RowIndex].FindControl("cmbWeekday");
                DropDownList cmbWeekend = (DropDownList)grdDetail.Rows[e.RowIndex].FindControl("cmbWeekend");
                TextBox txtWeekdayOffset = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtWeekdayOffset");
                TextBox txtWeekendOffset = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtWeekendOffset");

                if (id != null)
                {
                    try
                    {
                        param = int.Parse(cmbParam.SelectedValue);
                    }
                    catch
                    {

                    }

                    try
                    {
                        weekday = int.Parse(cmbWeekday.SelectedValue);
                    }
                    catch
                    {

                    }

                    try
                    {
                        weekend = int.Parse(cmbWeekend.SelectedValue);
                    }
                    catch
                    {

                    }

                    try
                    {
                        weekdayoffset = double.Parse(txtWeekdayOffset.Text);
                    }
                    catch
                    {

                    }

                    try
                    {
                        weekendoffset = double.Parse(txtWeekendOffset.Text);
                    }
                    catch
                    {

                    }

                    try
                    {
                        starttime = DateTime.Parse(txtStarttime.Text);
                    }
                    catch
                    {

                    }


                    query = String.Format(@"Update ScenarioData set StartTime='{0}',Param={1},Weekday={2},Weekend={3},WeekdayOffset={4},WeekendOffset={5} Where ID={6}"
                        , starttime, param, weekday, weekend, weekdayoffset, weekendoffset, id);
                    objDB.UpdateByString(constr, query);
                    grdDetail.EditIndex = -1;
                    BindDetail_FromBuilder();
                }

            }
            catch (Exception ex)
            {
                lblStatus.Text = "Fail to update." + ex.Message;
            }
        }

        protected void grdDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = (int)grdDetail.DataKeys[e.RowIndex].Value;

            //Label lblId = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblId");

            query = String.Format("Delete ScenarioData Where ID={0}", id);
            objDB.DeleteByString(constr, query);

            BindDetail_FromBuilder();
        }
        protected void grdDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int ListID = 0;
            int param = 0;
            int weekday = 0;
            int weekend = 0;
            double weekdayoffset = 0;
            double weekendoffset = 0;
            DateTime starttime = DateTime.Now;

            if (e.CommandName.Equals("Insert"))
            {

                try
                {
                    if (HiddenSelectedListID.Value != "")
                    {
                        ListID = int.Parse(HiddenSelectedListID.Value);
                    }
                    else
                    {
                        return;
                    }

                    TextBox txtStarttime = (TextBox)grdDetail.FooterRow.FindControl("txtNewStarttime");
                    DropDownList cmbNewParam = (DropDownList)grdDetail.FooterRow.FindControl("cmbNewParam");
                    DropDownList cmbNewWeekday = (DropDownList)grdDetail.FooterRow.FindControl("cmbNewWeekday");
                    DropDownList cmbNewWeekend = (DropDownList)grdDetail.FooterRow.FindControl("cmbNewWeekend");
                    TextBox txtNewWeekdayOffset = (TextBox)grdDetail.FooterRow.FindControl("txtNewWeekdayOffset");
                    TextBox txtNewWeekendOffset = (TextBox)grdDetail.FooterRow.FindControl("txtNewWeekendOffset");


                    try
                    {
                        param = int.Parse(cmbNewParam.SelectedValue);
                    }
                    catch
                    {

                    }

                    try
                    {
                        weekday = int.Parse(cmbNewWeekday.SelectedValue);
                    }
                    catch
                    {

                    }

                    try
                    {
                        weekend = int.Parse(cmbNewWeekend.SelectedValue);
                    }
                    catch
                    {

                    }

                    try
                    {
                        weekdayoffset = double.Parse(txtNewWeekdayOffset.Text);
                    }
                    catch
                    {

                    }

                    try
                    {
                        weekendoffset = double.Parse(txtNewWeekendOffset.Text);
                    }
                    catch
                    {

                    }

                    try
                    {
                        starttime = DateTime.Parse(txtStarttime.Text);
                    }
                    catch
                    {

                    }

                    query = String.Format(@"Insert into ScenarioData(Scenario,StartTime,Param,Weekday,Weekend,WeekdayOffset,WeekendOffset) 
                                    Values ('{0}','{1}',{2},{3},{4},{5},{6})", ListID, starttime, param, weekday, weekend, weekdayoffset, weekendoffset);
                    objDB.InsertByString(constr, query);

                    BindDetail_FromBuilder();
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "Fail to Insert." + ex.Message;
                }
            }
        }
        protected void grdDetail_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdDetail.EditIndex = e.NewEditIndex;
            grdDetail.SelectedIndex = grdDetail.EditIndex;
            BindDetail_FromBuilder();
        }
        #endregion

        private void LoadChart_FromBuilder(string strParams)
        {
            int ScenarioID = 0;
            Double min = Double.MaxValue;
            Double max = Double.MinValue;

            DateTime startTime = DateTime.MinValue;
            double numDays = 0;

            try
            {
                if (HiddenSelectedListID.Value != "")
                {
                    ScenarioID = int.Parse(HiddenSelectedListID.Value);
                }
                else
                {
                    return;
                }

                Chart1.Titles["Title1"].Text = GetScenarioName(ScenarioID);
                Chart1.ChartAreas.Add("ChartAreas1");
                Chart1.ChartAreas["ChartAreas1"].AxisX.Title = "CST Time";
                Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor = System.Drawing.Color.Red;
                Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor = System.Drawing.Color.Gray;
                Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.DashDotDot;
                Chart1.ChartAreas["ChartAreas1"].AxisX.LabelStyle.Format = "yyyy-MM-dd";

                Chart1.ChartAreas["ChartAreas1"].AxisY.Title = "";
                Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor = System.Drawing.Color.Blue;
                Chart1.ChartAreas["ChartAreas1"].AxisY.Minimum = 0;
                Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor = System.Drawing.Color.Gray;
                Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.DashDotDot;
                Chart1.ChartAreas["ChartAreas1"].AxisY.LabelStyle.Format = "F2";

                //get StartTime from database
                Classes.DBClass clsDB = new Classes.DBClass();
                clsDB.getScenarioTime(Page.User.Identity.Name, ref startTime, ref numDays);

                //exit if there is no data
                if (startTime == DateTime.MinValue || numDays == 0) return;

                //dt(ParamID,ParamName,ListID,ListName,UTC,Value)
                DataTable dt = GetChartData_FromBuilder(Page.User.Identity.Name, ScenarioID, startTime, startTime.AddDays(numDays), strParams);
                var distinctParams = (from row in dt.AsEnumerable()
                                      select row.Field<string>("ParamName")).Distinct();

                foreach (var param in distinctParams)
                {
                    var results = from myRow in dt.AsEnumerable()
                                  where myRow.Field<string>("ParamName") == param
                                  select myRow;
                    DataView view = results.AsDataView();

                    Chart1.Series.Add(param);
                    Chart1.Series[param].Points.DataBind(view, "UTC", "Value", "Tooltip=Value");
                    Chart1.Series[param].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;
                }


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
            }
            catch (Exception ex)
            {
                string Err = ex.Message;
            }
        }


        private DataTable GetDataFromCSV(int gScenario)
        {
            query = string.Format("SELECT * FROM ScenarioCSVMap where Scenario='{0}'", gScenario);
            DataTable dt = objDB.AddDataset(constr, query, "ScenarioCSVMap").Tables[0];
            string csvPath;

            try
            {
                if (dt.Rows.Count > 0)
                {
                    csvPath = HttpContext.Current.Server.MapPath(dt.Rows[0]["URLFilePath"].ToString());
                    //create object for CSVReader and pass the stream
                    CSVReader reader = new CSVReader(csvPath);

                    //get the header
                    string[] headers = reader.GetCSVLine();

                    dtData = new DataTable();
                    foreach (string strHeader in headers)
                    {
                        dtData.Columns.Add(strHeader);
                    }

                    string[] data;
                    while ((data = reader.GetCSVLine()) != null)
                        dtData.Rows.Add(data);


                    var results = from myRow in dtData.AsEnumerable()
                                  select new
                                  {
                                      UTC = (dt.Rows[0]["UTC"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["UTC"].ToString()]),
                                      Gaston12Power = (dt.Rows[0]["Gaston12Power"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Gaston12Power"].ToString()]),
                                      Gaston12Flow = (dt.Rows[0]["Gaston12Flow"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Gaston12Flow"].ToString()]),
                                      Gaston34Power = (dt.Rows[0]["Gaston34Power"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Gaston34Power"].ToString()]),
                                      Gaston34Flow = (dt.Rows[0]["Gaston34Flow"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Gaston34Flow"].ToString()]),
                                      LayDamFlow = (dt.Rows[0]["LayDamFlow"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["LayDamFlow"].ToString()]),
                                      LoganFlow1 = (dt.Rows[0]["LoganFlow1"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["LoganFlow1"].ToString()]),
                                      LoganFlow2 = (dt.Rows[0]["LoganFlow2"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["LoganFlow2"].ToString()]),
                                      LoganFlow3 = (dt.Rows[0]["LoganFlow3"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["LoganFlow3"].ToString()])
                                  };

                    return CommonLib.ConvertToDataTable(results);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Fail to get data from CSV file." + ex.Message;
                return null;
            }
            return null;
        }

        private void LoadChart_FromCSV()
        {
            int ScenarioID = 0;
            Double min = Double.MaxValue;
            Double max = Double.MinValue;

            DateTime startTime = DateTime.MinValue;

            try
            {
                if (HiddenSelectedListID.Value != "")
                {
                    ScenarioID = int.Parse(HiddenSelectedListID.Value);
                }
                else
                {
                    return;
                }

                Chart1.Titles["Title1"].Text = GetScenarioName(ScenarioID);
                Chart1.ChartAreas.Add("ChartAreas1");
                Chart1.ChartAreas["ChartAreas1"].AxisX.Title = "UTC Time";
                Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor = System.Drawing.Color.Red;
                Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor = System.Drawing.Color.Gray;
                Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineDashStyle = ChartDashStyle.DashDotDot;
                Chart1.ChartAreas["ChartAreas1"].AxisX.LabelStyle.Format = "yyyy-MM-dd";

                Chart1.ChartAreas["ChartAreas1"].AxisY.Title = "";
                Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor = System.Drawing.Color.Blue;
                Chart1.ChartAreas["ChartAreas1"].AxisY.Minimum = 0;
                Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor = System.Drawing.Color.Gray;
                Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineDashStyle = ChartDashStyle.DashDotDot;
                Chart1.ChartAreas["ChartAreas1"].AxisY.LabelStyle.Format = "F2";

                //get StartTime from database
                //Classes.ScenarioINPCreation clsScenario = new ScenarioINPCreation();
                //clsScenario.gUserName = "";
                //clsScenario.gScenario = ScenarioID;
                //clsScenario.gStartTime = startTime;
                //clsScenario.gLoopDays = numDays;
                //DataTable dt = clsScenario.getCSVBuilder();

                DataTable dt = GetDataFromCSV(ScenarioID);

                DataView dv = dt.DefaultView;
                foreach (DataColumn column in dt.Columns)
                {
                    if (column.ColumnName.ToLower() != "utc") // 
                    {
                        Chart1.Series.Add(column.ColumnName);
                        Chart1.Series[column.ColumnName].Points.DataBind(dv, "UTC", column.ColumnName, "Tooltip=" + column.ColumnName);
                        Chart1.Series[column.ColumnName].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;
                        Chart1.Series[column.ColumnName].XValueType = System.Web.UI.DataVisualization.Charting.ChartValueType.DateTime;
                        Chart1.Series[column.ColumnName].YValueType = System.Web.UI.DataVisualization.Charting.ChartValueType.Double;
                    }
                }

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
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Fail to load data from CSV file." + ex.Message;
            }
        }

        private string GetScenarioName(int ScenarioID)
        {
            string Ret = "";
            try
            {
                query = String.Format(@"Select Description from ScenarioList where ID={0}", ScenarioID);
                DataTable dt = objDB.AddDataset(constr, query, "ScenarioName").Tables[0];
                Ret = dt.Rows[0][0].ToString();
            }
            catch
            {

            }
            return Ret;
        }

        private DataTable GetChartData_FromBuilder(string UserName, int ScenarioID, DateTime start, DateTime stop, string strParams)
        {
            double offset = 0;
            DataRow dr;

            DataTable dt = new DataTable();

            DataColumn dc = new DataColumn("UserName", typeof(String));
            dt.Columns.Add(dc);

            dc = new DataColumn("ParamID", typeof(Int16));
            dt.Columns.Add(dc);

            dc = new DataColumn("ParamName", typeof(String));
            dt.Columns.Add(dc);

            dc = new DataColumn("ListID", typeof(Int16));
            dt.Columns.Add(dc);

            dc = new DataColumn("ListName", typeof(String));
            dt.Columns.Add(dc);

            dc = new DataColumn("UTC", typeof(DateTime));
            dt.Columns.Add(dc);

            dc = new DataColumn("Value", typeof(Double));
            dt.Columns.Add(dc);

            try
            {
                //List param (ParamID,ParamName,Weekday,Weekend)
                if (strParams == "")
                {
                    if (CommonLib.gFilterByUser)
                    {
                        query = string.Format(@"SELECT t2.ID ParamID,t2.Name ParamName,t1.Weekday,t1.Weekend,t1.StartTime,t1.WeekdayOffset,t1.WeekendOffset
                                    FROM ScenarioData t1,SchemeParam t2,ScenarioList t3
                                    WHERE t1.Param = t2.ID and t3.ID=t1.Scenario and t1.Scenario={0} and t3.CreatedBy='{1}'", ScenarioID, UserName);
                    }
                    else
                    {
                        query = string.Format(@"SELECT t2.ID ParamID,t2.Name ParamName,t1.Weekday,t1.Weekend,t1.StartTime,t1.WeekdayOffset,t1.WeekendOffset
                                    FROM ScenarioData t1,SchemeParam t2,ScenarioList t3
                                    WHERE t1.Param = t2.ID and t3.ID=t1.Scenario and t1.Scenario={0}", ScenarioID);
                    }
                }
                else
                {
                    if (CommonLib.gFilterByUser)
                    {
                        query = string.Format(@"SELECT t2.ID ParamID,t2.Name ParamName,t1.Weekday,t1.Weekend,t1.StartTime,t1.WeekdayOffset,t1.WeekendOffset
                                    FROM ScenarioData t1,SchemeParam t2,ScenarioList t3
                                    WHERE t1.Param = t2.ID and t3.ID=t1.Scenario and t1.Scenario={0} and t2.ID in ({1}) and t3.CreatedBy='{2}'", ScenarioID, strParams, UserName);
                    }
                    else
                    {
                        query = string.Format(@"SELECT t2.ID ParamID,t2.Name ParamName,t1.Weekday,t1.Weekend,t1.StartTime,t1.WeekdayOffset,t1.WeekendOffset
                                    FROM ScenarioData t1,SchemeParam t2,ScenarioList t3
                                    WHERE t1.Param = t2.ID and t3.ID=t1.Scenario and t1.Scenario={0} and t2.ID in ({1})", ScenarioID, strParams);
                    }
                }
                DataTable dtParam = objDB.AddDataset(constr, query, "Param").Tables[0];

                DateTime currdate = start;
                int listID = 0;
                while (currdate <= stop)
                {
                    for (int i = 0; i < dtParam.Rows.Count; i++)
                    {

                        //weekend
                        if (currdate.DayOfWeek == DayOfWeek.Sunday || currdate.DayOfWeek == DayOfWeek.Saturday)
                        {
                            listID = int.Parse(dtParam.Rows[i]["Weekend"].ToString());
                            offset = double.Parse(dtParam.Rows[i]["WeekendOffset"].ToString());
                        }
                        //weekday
                        else
                        {
                            listID = int.Parse(dtParam.Rows[i]["Weekday"].ToString());
                            offset = double.Parse(dtParam.Rows[i]["WeekdayOffset"].ToString());
                        }

                        if (listID != 0)
                        {
                            query = string.Format(@"SELECT t1.Start,t1.Value FROM SchemeData t1 WHERE Scheme={0}
                                                UNION
                                                SELECT t2.Stop,t2.Value + t2.Duration * t2.RampRate FROM SchemeData t2 WHERE Scheme={0}
                                                ORDER BY Start", listID);
                            DataTable dtList = objDB.AddDataset(constr, query, "List").Tables[0];

                            for (int j = 0; j < dtList.Rows.Count; j++)
                            {
                                dr = dt.NewRow();
                                dr["UserName"] = UserName;
                                dr["ParamID"] = dtParam.Rows[i]["ParamID"];
                                dr["ParamName"] = dtParam.Rows[i]["ParamName"];
                                dr["ListID"] = listID;
                                dr["ListName"] = listID;
                                dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " " + DateTime.Parse(dtList.Rows[j]["Start"].ToString()).ToString("HH:mm:ss")).AddHours(offset);
                                dr["Value"] = dtList.Rows[j]["Value"];
                                dt.Rows.Add(dr);
                            }
                        }
                    }

                    currdate = currdate.AddDays(1);
                }

            }
            catch (Exception ex)
            {
                lblStatus.Text = "Fail to load chart data from CSV file." + ex.Message;
            }

            return dt;
        }

        #region CSV files
        protected void btnViewCSV_Click(object sender, ImageClickEventArgs e)
        {
            BindCSVFile();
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
                                     .Where(row => row[ddlGaston12Flow.SelectedValue] != DBNull.Value)
                                                .Select(row => double.Parse(row[ddlGaston12Flow.SelectedValue].ToString()))
                                                .ToArray<double>();

                double[] ashpond = dtData.Rows.Cast<DataRow>()
                                    .Where(row => row[ddlGaston12Power.SelectedValue] != DBNull.Value)
                                               .Select(row => double.Parse(row[ddlGaston12Power.SelectedValue].ToString()))
                                               .ToArray<double>();
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
                return false;
            }
            return true;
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

        protected void btnSaveCSV_Click(object sender, ImageClickEventArgs e)
        {
            int ScenarioID = 0;
            string UserLogin = Page.User.Identity.Name;
            string serverPath = "";
            string filePath = "";
            string fileName = "";
            bool IsExisted = false;

            if (!isValidData()) return;
            try
            {
                if (HiddenSelectedListID.Value != "")
                {
                    ScenarioID = int.Parse(HiddenSelectedListID.Value);
                }
                else
                {
                    return;
                }

                query = String.Format(@"Select * from ScenarioCSVMap Where Scenario='{0}'", ScenarioID);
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
                    if (filePath.Trim() == "")
                    {
                        query = String.Format(@"Update ScenarioCSVMap set URLFilePath='{0}',FilePath='{1}',UTC='{2}',Gaston12Power='{3}',Gaston12Flow='{4}'
                                            ,Gaston34Power='{5}',Gaston34Flow='{6}',LayDamFlow='{7}',LoganFlow1='{8}',LoganFlow2='{9}',LoganFlow3='{10}'
                                            ,UserName='{11}',FileName='{12}' where Scenario='{13}'"
                                              , serverPath, filePath, ddlUTC.SelectedValue, ddlGaston12Power.SelectedValue, ddlGaston12Flow.SelectedValue
                                              , ddlGaston34Power.SelectedValue, ddlGaston34Flow.SelectedValue, ddlLayDamFlow.SelectedValue, ddlLMFlow1.SelectedValue, ddlLMFlow2.SelectedValue, ddlLMFlow3.SelectedValue
                                              , UserLogin, fileName, ScenarioID);
                    }
                    else
                    {
                        query = String.Format(@"Update ScenarioCSVMap set UTC='{0}',Gaston12Power='{1}',Gaston12Flow='{2}'
                                            ,Gaston34Power='{3}',Gaston34Flow='{4}',LayDamFlow='{5}',LoganFlow1='{6}',LoganFlow2='{7}',LoganFlow3='{8}'
                                            ,UserName='{9}' where Scenario='{10}'"
                                              , ddlUTC.SelectedValue, ddlGaston12Power.SelectedValue, ddlGaston12Flow.SelectedValue
                                              , ddlGaston34Power.SelectedValue, ddlGaston34Flow.SelectedValue, ddlLayDamFlow.SelectedValue, ddlLMFlow1.SelectedValue, ddlLMFlow2.SelectedValue, ddlLMFlow3.SelectedValue
                                              , UserLogin, ScenarioID);
                    }
                }
                else
                {
                    query = String.Format(@"Insert into ScenarioCSVMap(URLFilePath,FilePath,UTC,Gaston12Power,Gaston12Flow
                                            ,Gaston34Power,Gaston34Flow,LayDamFlow,LoganFlow1,LoganFlow2,LoganFlow3,UserName,Scenario,FileName)
                                            Values('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
                                          , serverPath, filePath, ddlUTC.SelectedValue, ddlGaston12Power.SelectedValue, ddlGaston12Flow.SelectedValue
                                          , ddlGaston34Power.SelectedValue, ddlGaston34Flow.SelectedValue, ddlLayDamFlow.SelectedValue, ddlLMFlow1.SelectedValue, ddlLMFlow2.SelectedValue, ddlLMFlow3.SelectedValue
                                          , UserLogin, ScenarioID, fileName);
                }

                objDB.UpdateByString(constr, query);

                lblStatus.Text = "Update successfully.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Fail to save CSV file." + ex.Message;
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

        private void BindDropdownlist(List<string> listHeader)
        {
            ddlGaston12Flow.DataSource = listHeader;
            ddlGaston12Flow.DataBind();
            ddlGaston12Flow.SelectedIndex = 0;

            ddlGaston12Power.DataSource = listHeader;
            ddlGaston12Power.DataBind();
            ddlGaston12Power.SelectedIndex = 0;

            ddlGaston34Flow.DataSource = listHeader;
            ddlGaston34Flow.DataBind();
            ddlGaston34Flow.SelectedIndex = 0;

            ddlGaston34Power.DataSource = listHeader;
            ddlGaston34Power.DataBind();
            ddlGaston34Power.SelectedIndex = 0;

            ddlLayDamFlow.DataSource = listHeader;
            ddlLayDamFlow.DataBind();
            ddlLayDamFlow.SelectedIndex = 0;

            ddlLMFlow1.DataSource = listHeader;
            ddlLMFlow1.DataBind();
            ddlLMFlow1.SelectedIndex = 0;

            ddlLMFlow2.DataSource = listHeader;
            ddlLMFlow2.DataBind();
            ddlLMFlow2.SelectedIndex = 0;

            ddlLMFlow3.DataSource = listHeader;
            ddlLMFlow3.DataBind();
            ddlLMFlow3.SelectedIndex = 0;

            ddlUTC.DataSource = listHeader;
            ddlUTC.DataBind();
            ddlUTC.SelectedIndex = 0;
        }


        private void BindDetail_FromCSV()
        {
            string UserLogin = Page.User.Identity.Name;
            string URLFilePath;
            int ScenarioID;
            try
            {
                if (HiddenSelectedListID.Value != "")
                {
                    ScenarioID = int.Parse(HiddenSelectedListID.Value);
                }
                else
                {
                    return;
                }

                query = string.Format("SELECT * FROM ScenarioCSVMap where Scenario='{0}'", ScenarioID);
                DataTable dt = objDB.AddDataset(constr, query, "ScenarioCSVMap").Tables[0];
                if (dt.Rows.Count > 0)
                {

                    URLFilePath = dt.Rows[0]["URLFilePath"].ToString();
                    if (URLFilePath.Trim() != "")
                    {
                        lblCSVFileName.Text = dt.Rows[0]["FileName"].ToString();
                        LoadCSVFile(Server.MapPath(URLFilePath));

                        //set selectedvalue for dropdownlist
                        ddlGaston12Flow.SelectedValue = dt.Rows[0]["Gaston12Flow"].ToString();
                        ddlGaston12Power.SelectedValue = dt.Rows[0]["Gaston12Power"].ToString();
                        ddlGaston34Flow.SelectedValue = dt.Rows[0]["Gaston34Flow"].ToString();
                        ddlGaston34Power.SelectedValue = dt.Rows[0]["Gaston34Power"].ToString();
                        ddlLayDamFlow.SelectedValue = dt.Rows[0]["LayDamFlow"].ToString();
                        ddlLMFlow1.SelectedValue = dt.Rows[0]["LoganFlow1"].ToString();
                        ddlLMFlow2.SelectedValue = dt.Rows[0]["LoganFlow2"].ToString();
                        ddlLMFlow3.SelectedValue = dt.Rows[0]["LoganFlow3"].ToString();
                    }
                }
            }
            catch(Exception ex)
            {
                lblStatus.Text = "Fail to bind detail from CSV file." + ex.Message;
            }
        }

        private void LoadCSVFile(string filename)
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
        #endregion

        protected void btnPlot_Click(object sender, ImageClickEventArgs e)
        {
            string strParams = "";
            int k = 0;
            for (k = 0; k < grdDetail.Rows.Count; k++)
            {
                CheckBox ckb = ((CheckBox)grdDetail.Rows[k].FindControl("chkItem"));
                if (ckb.Checked)
                {
                    if (strParams == "")
                    {
                        strParams = grdDetail.Rows[k].Cells[2].Text;
                    }
                    else
                    {
                        strParams = strParams + "," + grdDetail.Rows[k].Cells[1].Text;
                    }
                }
            }
            LoadChart_FromBuilder(strParams);
        }
    }
}