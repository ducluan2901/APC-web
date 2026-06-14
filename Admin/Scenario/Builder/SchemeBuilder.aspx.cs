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
    public partial class SchemeBuilder : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //check permission
                string UserLogin = Page.User.Identity.Name;

                ScenarioHeader.funtionType = CommonLib.ScenarioFunction.SchemeBuilder;

                //Bind FillDropdownParam
                FillDropdownParam();

                //Bind SchemeList
                FillGridList();

                grdList.SelectedIndex = 0;

                //load detail
                BindGridDetail();

                //load chart
                LoadChartData();
            }
        }

        private void FillDropdownParam()
        {
            query = @"SELECT [ID],[Name] FROM [APC].[dbo].[SchemeParam]";
            DataTable rules = objDB.AddDataset(constr, query, "SchemeParam").Tables[0];
            if (rules.Rows.Count > 0)
            {
                cmbParam.DataSource = rules;
                cmbParam.DataBind();
            }
        }

        protected void cmbParam_SelectedIndexChanged(object sender, EventArgs e)
        {
            //GetRamp();
            FillGridList();

            //load detail
            BindGridDetail();

            //load chart
            LoadChartData();
        }

        #region Grid List

        private void GetRamp()
        {
            int ParamID = 0;
            try
            {
                ParamID = int.Parse(cmbParam.SelectedValue);

                //Bind SchemeList
                query = string.Format(@"Select RampUp,RampDown from SchemeParam where ID={0}", ParamID);
                DataTable ramp = objDB.AddDataset(constr, query, "Ramp").Tables[0];
                txtRampUp.Text = ramp.Rows[0]["RampUp"].ToString().Trim();
                txtRampDown.Text = ramp.Rows[0]["RampDown"].ToString().Trim();

                if (txtRampUp.Text == "0" && txtRampDown.Text == "0")
                {
                    tableRamp.Visible = false;
                }
                else
                {
                    tableRamp.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Failed to get Ramp." + ex.Message;
            }
        }
        private void FillGridList()
        {
            int ParamID = 0;
            try
            {
                ParamID = int.Parse(cmbParam.SelectedValue);

                //Bind SchemeList
                if (CommonLib.gFilterByUser)
                {
                    query = string.Format(@"Select ID,Param,Name,Description,Period,
	                                        case Period when 0 then 'weekday' else 'weekend' end PeriodName 
                                        from SchemeList where Param={0} and UserName='{1}' order by ID", ParamID, Page.User.Identity.Name);
                }
                else
                {
                    query = string.Format(@"Select ID,Param,Name,Description,Period,
	                                        case Period when 0 then 'weekday' else 'weekend' end PeriodName 
                                        from SchemeList where Param={0} order by ID", ParamID);
                }

                DataTable rules = objDB.AddDataset(constr, query, "SchemeList").Tables[0];
                if (rules.Rows.Count > 0)
                {
                    grdList.DataSource = rules;
                    grdList.DataBind();
                    //rdList.SelectedIndex = 0;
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

                //Get Min/Avg/Max value
                query = @"SELECT * FROM SchemeParam Where ID=" + ParamID;
                DataTable table = objDB.AddDataset(constr, query, "SchemeParam").Tables[0];
                if (table.Rows.Count > 0)
                {
                    HiddenFieldValue.Value = table.Rows[0]["MinValue"].ToString() + "#" + table.Rows[0]["AvgValue"].ToString() + "#" + table.Rows[0]["MaxValue"].ToString();
                }
                else
                {
                    HiddenFieldValue.Value = "";
                }

                ////load detail
                //BindGridDetail();

                ////load chart
                //LoadChartData();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Failed to fill data to Scheme List." + ex.Message;
            }
        }

        protected void grdList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            // Bind Sites
            query = @"select 0 Period,'weekday' PeriodName
                        union
                        select 1 Period,'weekend'";
            DataTable periods = objDB.AddDataset(constr, query, "Period").Tables[0];

            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                //select row
                //e.Row.Attributes["onmouseover"] = "this.style.cursor='hand';this.style.textDecoration='underline';";
                //e.Row.Attributes["onmouseout"] = "this.style.textDecoration='none';";
                //e.Row.ToolTip = "Click on select row";
                //e.Row.Attributes["onclick"] = Page.ClientScript.GetPostBackEventReference(this.grdList, "Select$" + e.Row.RowIndex);

                //cmbPeriod
                DropDownList cmbPeriod = (DropDownList)e.Row.FindControl("cmbPeriod");
                if (cmbPeriod != null)
                {
                    cmbPeriod.DataSource = periods;
                    cmbPeriod.DataTextField = "PeriodName";
                    cmbPeriod.DataValueField = "Period";
                    cmbPeriod.DataBind();

                    //Label lblSite = (Label)e.Row.FindControl("lblSite");

                    //if (lblSite.Text != null)
                    //{
                    //    cmbPeriod.SelectedValue = lblSite.Text;
                    //}
                }
            }
            if (e.Row.RowType == DataControlRowType.Footer)
            {
                //site
                DropDownList cmbNewPeriod = (DropDownList)e.Row.FindControl("cmbNewPeriod");
                cmbNewPeriod.DataSource = periods;
                cmbNewPeriod.DataBind();
            }
        }

        protected void grdList_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindGridDetail();
            LoadChartData();
        }

        private void BindGridDetail()
        {
            try
            {
                HiddenSelectedListID.Value = grdList.SelectedDataKey.Value.ToString();
                FillGridDetail();
            }
            catch
            {
                HiddenSelectedListID.Value = "";
            }
        }

        protected void grdList_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdList.EditIndex = -1;

            FillGridList();

            //load detail
            BindGridDetail();

            //load chart
            LoadChartData();
        }
        protected void grdList_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            Label lblId = (Label)grdList.Rows[e.RowIndex].FindControl("lblId");
            DropDownList cmbPeriod = (DropDownList)grdList.Rows[e.RowIndex].FindControl("cmbPeriod");
            TextBox txtName = (TextBox)grdList.Rows[e.RowIndex].FindControl("txtName");
            TextBox txtDescription = (TextBox)grdList.Rows[e.RowIndex].FindControl("txtDescription");

            query = String.Format(@"Update SchemeList set Name='{0}',Description='{1}',Period={2} Where ID={3}"
                , txtName.Text, txtDescription.Text, cmbPeriod.SelectedValue, lblId.Text);
            objDB.UpdateByString(constr, query);
            grdList.EditIndex = -1;

            FillGridList();
            //load detail
            BindGridDetail();

            //load chart
            LoadChartData();

        }
        protected void grdList_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label lblId = (Label)grdList.Rows[e.RowIndex].FindControl("lblId");

            if (lblId != null)
            {
                //delete child : SchemeData
                query = String.Format("Delete SchemeData Where Scheme={0}", lblId.Text);
                objDB.DeleteByString(constr, query);

                //delete parent : SchemeList
                query = String.Format("Delete SchemeList Where ID={0}", lblId.Text);
                objDB.DeleteByString(constr, query);

                FillGridList();

                //load detail
                BindGridDetail();

                //load chart
                LoadChartData();
            }
            else
            {
                lblStatus.Text = "Can not delete this record.";
            }
        }
        protected void grdList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("Insert"))
            {
                int ParamID = int.Parse(cmbParam.SelectedValue);
                DropDownList cmbPeriod = (DropDownList)grdList.FooterRow.FindControl("cmbNewPeriod");
                TextBox txtName = (TextBox)grdList.FooterRow.FindControl("txtNewName");
                TextBox txtDescription = (TextBox)grdList.FooterRow.FindControl("txtNewDescription");


                query = String.Format(@"Insert into SchemeList(Param,Name,Description,Period,UserName) 
                                    Values ({0},'{1}','{2}',{3},'{4}')"
                    , ParamID, txtName.Text, txtDescription.Text, cmbPeriod.SelectedValue, Page.User.Identity.Name);
                objDB.UpdateByString(constr, query);

                FillGridList();

                //load detail
                BindGridDetail();

                //load chart
                LoadChartData();
            }
        }
        protected void grdList_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdList.EditIndex = e.NewEditIndex;
            
            FillGridList();

            grdList.SelectedIndex = grdList.EditIndex;

            //load detail
            BindGridDetail();

            //load chart
            LoadChartData();
        }
        #endregion

        #region Detail
        private void FillGridDetail()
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

                    //DataTable dtDetail = new DataTable();
                    //dtDetail.Rows.Add(dtDetail.NewRow());
                    //grdDetail.DataSource = dtDetail;
                    //grdDetail.DataBind();

                    //int TotalColumns = grdDetail.Rows[0].Cells.Count;
                    //grdDetail.Rows[0].Cells.Clear();
                    //grdDetail.Rows[0].Cells.Add(new TableCell());
                    //grdDetail.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                    //grdDetail.Rows[0].Cells[0].Text = "No Record Found";
                }

                query = string.Format(@"Select * from SchemeData where Scheme={0} order by Start", ListID);
                DataTable rules = objDB.AddDataset(constr, query, "SchemeList").Tables[0];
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
            catch (Exception ex)
            {
                lblStatus.Text = "Failed to fill data to Scheme Detail List." + ex.Message;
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
            FillGridDetail();
        }
        protected void grdDetail_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            DateTime dbegin;
            DateTime dend;
            int _begin;
            int _end;
            int _duration;
            try
            {
                Label lblId = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblId");
                TextBox txtStarttime = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtStarttime");
                TextBox txtStoptime = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtStoptime");
                //TextBox txtDuration = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtDuration");
                TextBox txtValue = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtValue");
                TextBox txtRampRate = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtRampRate");

                dbegin = DateTime.Parse(txtStarttime.Text);
                dend = DateTime.Parse(txtStoptime.Text);
                _begin = dbegin.Hour * 60 + dbegin.Minute;
                _end = dend.Hour*60 + dend.Minute;
                _duration = _end - _begin;

                query = String.Format(@"Update SchemeData set Start='{0}',Stop='{1}',Value={2},RampRate={3},[Begin]={4},[End]={5},[Duration]={6} Where ID={7}"
                    , txtStarttime.Text, txtStoptime.Text, txtValue.Text,txtRampRate.Text,_begin,_end,_duration, lblId.Text);
                objDB.UpdateByString(constr, query);
                grdDetail.EditIndex = -1;
                FillGridDetail();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Failed to update Scheme Detail." + ex.Message;
            }
        }
        protected void grdDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label lblId = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblId");

            query = String.Format("Delete SchemeData Where ID={0}", lblId.Text);
            objDB.DeleteByString(constr, query);

            FillGridDetail();
        }
        protected void grdDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            DateTime dbegin;
            DateTime dend;
            int _begin;
            int _end;
            int _duration;

            if (e.CommandName.Equals("Insert"))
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


                    TextBox txtStarttime = (TextBox)grdDetail.FooterRow.FindControl("txtNewStarttime");
                    //TextBox txtDuration = (TextBox)grdDetail.FooterRow.FindControl("txtNewDuration");
                    TextBox txtStoptime = (TextBox)grdDetail.FooterRow.FindControl("txtNewStoptime");
                    TextBox txtValue = (TextBox)grdDetail.FooterRow.FindControl("txtNewValue");
                    TextBox txtRampRate = (TextBox)grdDetail.FooterRow.FindControl("txtNewRampRate");

                    dbegin = DateTime.Parse(txtStarttime.Text);
                    dend = DateTime.Parse(txtStoptime.Text);
                    _begin = dbegin.Hour * 60 + dbegin.Minute;
                    _end = dend.Hour * 60 + dend.Minute;
                    _duration = _end - _begin;


                    query = String.Format(@"Insert into SchemeData(Scheme,Start,Stop,Value,RampRate,[Begin],[End],[Duration]) 
                                    Values ('{0}','{1}','{2}','{3}',{4},{5},{6},{7})", ListID, txtStarttime.Text, txtStoptime.Text, txtValue.Text
                                                                                     ,txtRampRate.Text,_begin,_end,_duration);
                    objDB.InsertByString(constr, query);

                    FillGridDetail();
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "Failed to insert into Scheme Detail." + ex.Message;
                }
            }
        }
        protected void grdDetail_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdDetail.EditIndex = e.NewEditIndex;
            grdDetail.SelectedIndex = e.NewEditIndex;
            FillGridDetail();
        }

        private void LoadChartData()
        {
            string query;
            Double min = Double.MaxValue;
            Double max = Double.MinValue;
            int ParamID = 0;
            int ListID = 0;
            String ListName = "";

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

                ParamID = int.Parse(cmbParam.SelectedValue);

                Chart1.Titles["Title1"].Text = cmbParam.SelectedItem.Text;
                
                Chart1.ChartAreas["ChartAreas1"].AxisY.Title = GetUnits(ParamID);

                for (int k = 0; k < grdList.Rows.Count; k++)
                {

                    Label lblId = (Label)grdList.Rows[k].FindControl("lblId");
                    Label lblName = (Label)grdList.Rows[k].FindControl("lblName");
                    if (ListID == int.Parse(lblId.Text))
                    {
                        //ListName = lblName.Text.Trim();

                        query = string.Format(@"SELECT t1.Start,t1.Value FROM SchemeData t1 WHERE Scheme={0}
                                                UNION
                                                SELECT t2.Stop,t2.Value + t2.Duration * t2.RampRate FROM SchemeData t2 WHERE Scheme={0}
                                                ORDER BY Start", ListID);
                        DataView dv = objDB.AddDataset(constr, query, "DataMap").Tables[0].DefaultView;

                        Series serie = Chart1.Series.Add(ListID.ToString());
                        serie.Points.DataBind(dv, "Start", "Value", "Tooltip=Value");
                        serie.ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.Line;
                        serie.BorderWidth = 2;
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
                lblStatus.Text = "Failed to load chart data." + ex.Message;
            }
        }


        private string GetUnits(int ParamID)
        {
            string Ret = "";
            try
            {
                query = String.Format(@"Select Units from SchemeParam where ID={0}", ParamID);
                DataTable dt = objDB.AddDataset(constr, query, "ScenarioName").Tables[0];
                Ret = dt.Rows[0][0].ToString();
            }
            catch
            {

            }
            return Ret;
        }
        #endregion

        protected void btnSubmit_Click(object sender, ImageClickEventArgs e)
        {
            LoadChartData();
        }

        protected void btnRamp_Click(object sender, ImageClickEventArgs e)
        {
            int ListID = int.Parse(HiddenSelectedListID.Value);
            double RampUp = double.Parse(txtRampUp.Text);
            double RampDown = double.Parse(txtRampDown.Text);

            query = string.Format("Select * from SchemeData where Scheme={0} Order by Start", ListID);
            DataTable dt = objDB.AddDataset(constr, query, "SchemeData").Tables[0];

            DataTable dtCopy = dt.Copy();

            CollectData(RampUp, RampDown, dtCopy, "Start", "Stop", "Value");

            for (int i = 0; i < dtCopy.Rows.Count; i++)
            {
                if (dtCopy.Rows[i]["ID"].ToString() != "")
                {
                    query = string.Format(@"Update SchemeData set Start='{0}',Stop='{1}',Value={2} where ID={3}", 
                        dtCopy.Rows[i]["Start"],dtCopy.Rows[i]["Stop"],dtCopy.Rows[i]["Value"],dtCopy.Rows[i]["ID"]);
                }
                else
                {
                    query = string.Format(@"Insert SchemeData(Scheme,Start,Stop,Value) Values({0},'{1}','{2}',{3})",
                         ListID,dtCopy.Rows[i]["Start"], dtCopy.Rows[i]["Stop"], dtCopy.Rows[i]["Value"]);
                }
                objDB.UpdateByString(constr, query);
            }

            //Bind Detail
            FillGridDetail();

            //DrawChart
            LoadChartData();
        }

        private void CollectData(double RampUp, double RampDown, DataTable dtData, string StartTimeField, string EndTimeField, string ValueField)
        {
            // Priority ValueField
            int RowCount;
            DateTime TimeUp;
            DateTime TimeDown;
            double RampMinutes = 0;
            double ValueAt0 = 0;
            DataRow dr;
            double MinValue = 0;

            try
            {
                if (dtData == null || dtData.Rows.Count <= 1)
                {
                    return;
                }

                // Only work if row count >= 2
                RowCount = dtData.Rows.Count;
                for (int i = 1; i <= RowCount - 1; i++)
                {
                    // Compare current row with the previous
                    //Val[Current] = Val[Pre] => E[Pre] = S[Current] 
                    if ((Double)dtData.Rows[i][ValueField] == (Double)dtData.Rows[i - 1][ValueField])
                    {
                        // E[Pre] = S[Current]
                        dtData.Rows[i - 1][EndTimeField] = dtData.Rows[i][StartTimeField];
                    }
                    else if ((Double)dtData.Rows[i][ValueField] > (Double)dtData.Rows[i - 1][ValueField])
                    {
                        // =>  E[Pre] = S[Current]  
                        if (RampUp != 0)
                        {
                            RampMinutes = ((Double)dtData.Rows[i][ValueField] - (Double)dtData.Rows[i - 1][ValueField]) / (2 * RampUp);
                            TimeUp = (DateTime)dtData.Rows[i][StartTimeField];
                            TimeUp = TimeUp.AddMinutes(-1 * RampMinutes);

                            //If TimeUP(High) and StartTime(High) are same date
                            if (TimeUp.DayOfYear == ((DateTime)dtData.Rows[i][StartTimeField]).DayOfYear)
                            {
                                //if TimeUp(High) < StartTime(Low)
                                if (TimeUp < (DateTime)dtData.Rows[i - 1][StartTimeField])
                                {
                                    dtData.Rows[i - 1][StartTimeField] = TimeUp;
                                    dtData.Rows[i - 1][EndTimeField] = TimeUp;
                                }
                                else
                                {
                                    dtData.Rows[i - 1][EndTimeField] = TimeUp;
                                }
                            }
                            //If TimeUP(High) is previous date, StartTime(High) 
                            else
                            { 
                                //calculate value at 00:00
                                ValueAt0 = ((Double)dtData.Rows[i][ValueField]) * (SubDate2Second(DateTime.Parse("1900/01/01 00:00:00"), TimeUp) / SubDate2Second(DateTime.Parse(dtData.Rows[i][StartTimeField].ToString()),TimeUp));

                                //Add 3 points
                                //00:00 ValueAt0;   23:59:59 ValueAt0;  TimeUp MinValue
                                dtData.Rows[i - 1][StartTimeField] = DateTime.Parse("1900/01/01 00:00:00");
                                dtData.Rows[i - 1][EndTimeField] = DateTime.Parse("1900/01/01 00:00:00");
                                dtData.Rows[i - 1][ValueField] = ValueAt0;

                                dr = dtData.NewRow();
                                dr[StartTimeField] = DateTime.Parse("1900/01/01 23:59:59");
                                dr[EndTimeField] = DateTime.Parse("1900/01/01 23:59:59");
                                dr[ValueField] = ValueAt0;
                                dtData.Rows.Add(dr);

                                dr = dtData.NewRow();
                                dr[StartTimeField] = DateTime.Parse("1900/01/01 " + TimeUp.ToString("HH:mm:ss"));
                                dr[EndTimeField] = DateTime.Parse("1900/01/01 " + TimeUp.ToString("HH:mm:ss"));
                                dr[ValueField] = dtData.Rows[i - 1][ValueField];
                                dtData.Rows.Add(dr);

                               
                            }
                        }
                        else
                        { 
                            dtData.Rows[i - 1][EndTimeField] = dtData.Rows[i][StartTimeField];
                        }
                    }
                    else
                    {
                        // Val[Current] < Val[Pre] => S[Current] = E[Pre] 
                        if (RampDown != 0)
                        {
                            RampMinutes = ((Double)dtData.Rows[i - 1][ValueField] - (Double)dtData.Rows[i][ValueField]) / (2 * RampDown);
                            TimeDown = (DateTime)dtData.Rows[i-1][EndTimeField];
                            TimeDown = TimeDown.AddMinutes(RampMinutes);
                            dtData.Rows[i][StartTimeField] = TimeDown;

                            //If TimeDown(High) and EndTimeField(High) are same date
                            if (TimeDown.DayOfYear == ((DateTime)dtData.Rows[i-1][EndTimeField]).DayOfYear)
                            {
                                //if TimeUp(High) < StartTime(Low)
                                if (TimeDown > (DateTime)dtData.Rows[i][EndTimeField])
                                {
                                    dtData.Rows[i][StartTimeField] = TimeDown;
                                    dtData.Rows[i][EndTimeField] = TimeDown;
                                }
                                else
                                {
                                    dtData.Rows[i][StartTimeField] = TimeDown;
                                }
                            }
                            //If TimeUP(High) is previous date, StartTime(High) 
                            else
                            {
                                //calculate value at 00:00
                                ValueAt0 = ((Double)dtData.Rows[i - 1][ValueField]) * (SubDate2Second(TimeDown, DateTime.Parse("1900/01/01 23:59:59")) / SubDate2Second(TimeDown,DateTime.Parse(dtData.Rows[i - 1][EndTimeField].ToString())));

                                //Add 3 points
                                //00:00 ValueAt0;   23:59:59 ValueAt0;  TimeUp MinValue
                                MinValue = (double)dtData.Rows[i][ValueField];
                                dtData.Rows[i][StartTimeField] = DateTime.Parse("1900/01/01 00:00:00");
                                dtData.Rows[i][EndTimeField] = DateTime.Parse("1900/01/01 00:00:00");
                                dtData.Rows[i][ValueField] = ValueAt0;

                                dr = dtData.NewRow();
                                dr[StartTimeField] = DateTime.Parse("1900/01/01 23:59:59");
                                dr[EndTimeField] = DateTime.Parse("1900/01/01 23:59:59");
                                dr[ValueField] = ValueAt0;
                                dtData.Rows.Add(dr);

                                dr = dtData.NewRow();
                                dr[StartTimeField] = DateTime.Parse("1900/01/01 " + TimeDown.ToString("HH:mm:ss"));
                                dr[EndTimeField] = DateTime.Parse("1900/01/01 " + TimeDown.ToString("HH:mm:ss")); ;
                                dr[ValueField] = MinValue;
                                dtData.Rows.Add(dr);

                                //Reset the first point
                                if (DateTime.Parse(dtData.Rows[0][StartTimeField].ToString()) == DateTime.Parse("1900/01/01 00:00:00"))
                                {
                                     dtData.Rows[0][StartTimeField]=dtData.Rows[0][EndTimeField] ;
                                }
                            }
                        }
                        else
                        {
                            dtData.Rows[i][StartTimeField] = dtData.Rows[i - 1][EndTimeField];
                        }
                        
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Failed to collect data." + ex.Message;
            }
        }

        private double SubDate2Second(DateTime date1, DateTime date2)
        {
            TimeSpan temp= date1.Subtract(date2);
            return temp.Hours * 3600 + temp.Minutes * 60 + temp.Seconds;
        }
    }
}