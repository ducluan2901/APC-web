using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.DataVisualization.Charting;
using System.Data;
using System.Drawing;
using APCWeb.Classes;
using System.IO;

namespace APCWeb
{
    public enum ADCParam
    {
        working_folder,
        incomming_realtime,
        incomming_scenario1,
        incomming_scenario2,
        incomming_scenario3,
        incomming_scenario4,
        incomming_scenario5,
        incomming_scenario6,
        incomming_interval,
        input,
        input_interval,
        s0_interval,
        s0_starttime,
        output,
        restart,
        archive,
        system_basemodel,
        email_error,    //scenario0 techinical man
        email_status,    //scenario0 managers
        email_realtime_to,
        email_realtime_cc
    }

    public partial class ScenarioLaunching : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        string Scenario_InpPath = System.Configuration.ConfigurationManager.AppSettings["Scenario_InpPath"];
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();

        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            string UserLogin = Page.User.Identity.Name;
            if (APCWeb.Classes.CommonLib.GetLoginRole(UserLogin) == APCWeb.Classes.CommonLib.LoginRole.Normal)
            {
                return;
            }

            if (!Page.IsPostBack)
            {
                lblCurrentTime.Text = "Current Time:" + DateTime.Now.ToString(CommonLib.gFormatDatetime);

                txtFrom.Text = DateTime.Now.ToString(CommonLib.gFormatDate);
                CalendarExtenderFrom.SelectedDate = DateTime.Now;

                //  Time get data (EFDC Model)
                txtSimulationFrom.Text = DateTime.Now.ToString(CommonLib.gFormatDate);
                CalendarExtenderSimulationFrom.SelectedDate = DateTime.Now;

                ////  Time the service will be called
                txtLauchAt.Text = DateTime.Now.ToString(CommonLib.gFormatDatetime);
                CalendarExtenderLaunchAt.SelectedDate = DateTime.Now;
                
                ScenarioHeader.funtionType = CommonLib.ScenarioFunction.ScenarioLaunching;

                GetDefaultEmail();
            }

            if (Request.QueryString["action"] == null)
            {
                if (!Page.IsPostBack)
                {
                    BindGrid();
                }
            }
            else
            {
                switch (Request.QueryString["action"].ToLower())
                {
                    case "launch":
                        Launch();
                        this.mulViewDelete.ActiveViewIndex = 0;
                        break;

                    case "stop":
                        Stop();
                        this.mulViewDelete.ActiveViewIndex = 0;
                        break;

                    case "add":
                        this.mulView.ActiveViewIndex = 1;
                        this.mulViewAdd.ActiveViewIndex = 0;
                        if (!Page.IsPostBack)
                        {
                            BindScenarioList();
                            BindData();
                        }
                        break;

                    case "edit":
                        this.mulView.ActiveViewIndex = 1;
                        this.mulViewAdd.ActiveViewIndex = 0;
                        if (!Page.IsPostBack)
                        {
                            BindScenarioList();
                            BindData();
                        }
                        break;

                    case "delete":
                        
                        //Rem: Don't go to another page to confirm
                        //this.mulView.ActiveViewIndex = 2;
                        //this.mulViewDelete.ActiveViewIndex = 0;
                        //break;

                        DeleteScenario();
                        BindGrid();
                        this.mulView.ActiveViewIndex = 0;
                        break;

                    case "list":
                        if (!Page.IsPostBack)
                        {
                            BindGrid();
                        }
                        this.mulView.ActiveViewIndex = 0;
                        break;

                    default:
                        if (!Page.IsPostBack)
                        {
                            BindGrid();
                        }
                        this.mulView.ActiveViewIndex = 0;
                        break;
                }
            }
        }

        private void Launch()
        {
            try
            {
                string strID = Request.QueryString["ID"].ToString();
                //Set the work station is busy
                query = string.Format("Update ScenarioLaunch set Status={0},LaunchedAt='{1}' where ID={2}", (int)CommonLib.ScenarioStatus.Launching,DateTime.Now, strID);
                objDB.UpdateByString(constr, query);

                //Response.Redirect("ScenarioLaunching.aspx?action=list");
                BindGrid();
            }
            catch (Exception ex)
            {
                string str = ex.Message;
            }
        }

        private void Stop()
        {
            try
            {
                string strID = Request.QueryString["ID"].ToString();
                //Set the work station is busy
                query = string.Format("Update ScenarioLaunch set Status={0} where ID={1}", (int)CommonLib.ScenarioStatus.Stopped, strID);
                objDB.UpdateByString(constr, query);
                BindGrid();
            }
            catch (Exception ex)
            {
                string str = ex.Message;
            }
        }

        private void BindData()
        {
            if (Request.QueryString["action"].ToString().ToLower()=="edit" && Request.QueryString["ID"] != null)  //Edit
            {
                lblTitle.Text = "Edit Scenario";
                string ID = Request.QueryString["ID"].ToString();
                query = string.Format("Select * from ScenarioLaunch Where ID={0}", ID);
                DataTable dt = objDB.AddDataset(constr, query, "ScenarioLaunchSelected").Tables[0];
                if (dt.Rows.Count > 0)
                {
                    txtLauchAt.Text = DateTime.Parse(dt.Rows[0]["LaunchedAt"].ToString()).ToString(CommonLib.gFormatDatetime);
                    //CalendarExtenderLaunchAt.SelectedDate = DateTime.Parse(dt.Rows[0]["LaunchedAt"].ToString());

                    txtSimulationFrom.Text = DateTime.Parse(dt.Rows[0]["StartTime"].ToString()).ToString(CommonLib.gFormatDate);
                    //CalendarExtenderSimulationFrom.SelectedDate = DateTime.Parse(dt.Rows[0]["StartTime"].ToString());

                    txtReportResult.Text = dt.Rows[0]["ReportResults"].ToString();
                    txtReportError.Text = dt.Rows[0]["ReportErrors"].ToString();

                    ddlScenario.SelectedValue = dt.Rows[0]["ScenarioID"].ToString();

                    //ddlSubScenario.SelectedValue = dt.Rows[0]["SubScenarioID"].ToString();

                    ddlPC.SelectedValue = dt.Rows[0]["WorkStation"].ToString();
                }

            }
            else if (Request.QueryString["action"].ToString().ToLower()=="add")
            {
                lblTitle.Text = "Add new Scenario";
                txtLauchAt.Text = DateTime.Now.ToString(CommonLib.gFormatDatetime);
                CalendarExtenderLaunchAt.SelectedDate = DateTime.Now;

                txtSimulationFrom.Text = DateTime.Now.ToString(CommonLib.gFormatDate);
                CalendarExtenderSimulationFrom.SelectedDate = DateTime.Now;

                //txtReportResult.Text = "";
                //txtReportError.Text = "";

                ddlScenario.SelectedIndex = 0;
                //ddlSubScenario.SelectedIndex = 0;
                ddlPC.SelectedIndex = 0;
            }
        }

        private void BindScenarioList()
        {
            //DateTime simulationSelected = DateTime.Parse(txtFrom.Text);
            //DateTime simulationFrom = DateTime.Parse(txtSimulationFrom.Text);
            //DateTime lauchAt = DateTime.Parse(txtLauchAt.Text);

            //if (simulationSelected > simulationFrom)
            //{
            //    txtSimulationFrom.Text = simulationSelected.ToString("yyyy-MM-dd");
            //    txtLauchAt.Text = simulationSelected.ToString("yyyy-MM-dd hh:mm");
            //}


            DataSet dsList = objDB.AddDataset(constr, "Select ID, Description from ScenarioList", "ScenarioList");
            ddlScenario.DataSource = dsList.Tables[0];
            ddlScenario.DataTextField = "Description";
            ddlScenario.DataValueField = "ID";
            ddlScenario.DataBind();


            DataSet dsWorkStation = objDB.AddDataset(constr, "Select ID, StationName from WorkStation where ForScenarioBuilder=1", "WorkStation");
            ddlPC.DataSource = dsWorkStation.Tables[0];
            ddlPC.DataTextField = "StationName";
            ddlPC.DataValueField = "ID";
            ddlPC.DataBind();
        }

        private void BindGrid()
        {
            DateTime simulationFrom;
            try
            {
                simulationFrom = DateTime.Parse(txtFrom.Text);

                query = string.Format(@" SELECT t2.ID,t2.ScenarioID,t2.SubScenarioID,t1.Name,t1.Description,
                                    case t2.Status when {0} then 'Queing' when {1} then 'Running' 
                                    when {2} then 'Completed' when {3} then 'Failed' when {4} then 'Launching' when {5} then 'Stopped' end Status,
                                    t2.CreatedBy,t2.CreatedOn,t2.LaunchedBy,t2.LaunchedOn,t2.EllapsedTime,t2.CompleteTime,t2.WorkStation,t3.StationName
                                    ,t2.ReportErrors,t2.ReportResults,t2.LaunchedAt,t2.StartTime

                                    FROM 
                                        
	                                    (select 0 as ID,0 as Name,'Base Scenario' as Description from ScenarioList
	                                    union
	                                    select ID,Name,Description from ScenarioList) t1,

                                    ScenarioLaunch t2,WorkStation t3
                                    WHERE t1.id = t2.ScenarioID and t2.WorkStation=t3.ID and t2.StartTime='{6}'
                                    ORDER BY t2.StartTime,t2.LaunchedAt", (int)CommonLib.ScenarioStatus.Queuing, (int)CommonLib.ScenarioStatus.Running
                                                              , (int)CommonLib.ScenarioStatus.Completed, (int)CommonLib.ScenarioStatus.Failed
                                                              , (int)CommonLib.ScenarioStatus.Launching, (int)CommonLib.ScenarioStatus.Stopped
                                                              , simulationFrom.ToString(CommonLib.gFormatDatetime)
                                        );
                DataTable dt = objDB.AddDataset(constr, query, "ScenarioList").Tables[0];
                this.gridList.DataSource = dt.DefaultView;
                this.gridList.DataBind();
            }
            catch (Exception ex)
            { 
            
            }
        }

        private void GetDefaultEmail()
        {
            DataSet ds = new DataSet();
            try
            {
                ds = objDB.AddDataset(constr, "Select * from ADCConfiguration", "APCConfiguration");

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_error.ToString().ToLower())
                    {
                        txtReportError.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_status.ToString().ToLower())
                    {
                        txtReportResult.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
             
            }
        }

        protected void gridList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string result;
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if ((string.IsNullOrEmpty(DataBinder.Eval(e.Row.DataItem, "Status").ToString()) != true) ||
                           (DataBinder.Eval(e.Row.DataItem, "Status").ToString() != "&nbsp;"))
                {
                    result = DataBinder.Eval(e.Row.DataItem, "Status").ToString();

                    if (result == "Queing")
                    {
                        e.Row.BackColor = CommonLib.GetColorForScenario(CommonLib.ScenarioStatus.Queuing);
                    }
                    else if (result == "Running" || result == "Launching")
                    {
                        e.Row.BackColor = CommonLib.GetColorForScenario(CommonLib.ScenarioStatus.Running);

                        System.Web.UI.WebControls.Image imgStop = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgStop");
                        if (imgStop != null)
                        {
                            imgStop.Visible = false;
                        }

                        System.Web.UI.WebControls.Image imgLauch = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgLauch");
                        if (imgLauch != null)
                        {
                            imgLauch.Visible = false;
                        }
                        System.Web.UI.WebControls.Image imgEdit = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgEdit");
                        if (imgEdit != null)
                        {
                            imgEdit.Visible = false;
                        }
                        System.Web.UI.WebControls.Image imgDelete = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgDelete");
                        if (imgDelete != null)
                        {
                            imgDelete.Visible = false;
                        }
                    }
                    else if (result == "Completed")
                    {
                        e.Row.BackColor = CommonLib.GetColorForScenario(CommonLib.ScenarioStatus.Completed);

                        System.Web.UI.WebControls.Image imgStop = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgStop");
                        if (imgStop != null)
                        {
                            imgStop.Visible = false;
                        }

                        System.Web.UI.WebControls.Image imgLauch = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgLauch");
                        if (imgLauch != null)
                        {
                            imgLauch.Visible = true;
                            imgLauch.AlternateText = "Re-run model";
                            imgLauch.ToolTip = "Re-run model";
                            imgLauch.ImageUrl = "~/App_Themes/Default/Images/rerun.png";
                        }

                        System.Web.UI.WebControls.Image imgEdit = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgEdit");
                        if (imgEdit != null)
                        {
                            imgEdit.Visible = false;
                        }
                        System.Web.UI.WebControls.Image imgDelete = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgDelete");
                        if (imgDelete != null)
                        {
                            imgDelete.Visible = false;
                        }
                    }
                    else if (result == "Failed")
                    {
                        //enable lauch
                        System.Web.UI.WebControls.Image imgLauch = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgLauch");
                        if (imgLauch != null)
                        {
                            imgLauch.Visible = true;
                            imgLauch.AlternateText = "Re-run model";
                            imgLauch.ToolTip = "Re-run model";
                            imgLauch.ImageUrl = "~/App_Themes/Default/Images/rerun.png";
                        }

                        e.Row.BackColor = CommonLib.GetColorForScenario(CommonLib.ScenarioStatus.Failed);
                        System.Web.UI.WebControls.Image imgStop = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgStop");
                        if (imgStop != null)
                        {
                            imgStop.Visible = false;
                        }

                        System.Web.UI.WebControls.Image imgEdit = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgEdit");
                        if (imgEdit != null)
                        {
                            imgEdit.Visible = false;
                        }

                        System.Web.UI.WebControls.Image imgDelete = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgDelete");
                        if (imgDelete != null)
                        {
                            imgDelete.Visible = false;
                        }
                    }
                    else if (result == "Stopped")
                    {
                        e.Row.BackColor = CommonLib.GetColorForScenario(CommonLib.ScenarioStatus.Stopped);

                        //enable lauch
                        System.Web.UI.WebControls.Image imgLauch = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgLauch");
                        if (imgLauch != null)
                        {
                            imgLauch.Visible = true;
                            imgLauch.AlternateText="Re-run model";
                            imgLauch.ToolTip = "Re-run model";
                            imgLauch.ImageUrl = "~/App_Themes/Default/Images/rerun.png";
                        }

                        e.Row.BackColor = CommonLib.GetColorForScenario(CommonLib.ScenarioStatus.Failed);
                        System.Web.UI.WebControls.Image imgStop = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgStop");
                        if (imgStop != null)
                        {
                            imgStop.Visible = false;
                        }

                        System.Web.UI.WebControls.Image imgEdit = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgEdit");
                        if (imgEdit != null)
                        {
                            imgEdit.Visible = false;
                        }

                        System.Web.UI.WebControls.Image imgDelete = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgDelete");
                        if (imgDelete != null)
                        {
                            imgDelete.Visible = false;
                        }
                    }
                }

                //phuong commented 21April2014
                //if ((string.IsNullOrEmpty(DataBinder.Eval(e.Row.DataItem, "SubScenarioID").ToString()) != true) ||
                //           (DataBinder.Eval(e.Row.DataItem, "SubScenarioID").ToString() != "&nbsp;"))
                //{
                //    result = DataBinder.Eval(e.Row.DataItem, "SubScenarioID").ToString();
                //    if (result=="0")
                //    {
                //         System.Web.UI.WebControls.Image imgStop = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgStop");
                //        if (imgStop != null)
                //        {
                //            imgStop.Visible = false;
                //        }

                //        System.Web.UI.WebControls.Image imgLauch = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgLauch");
                //        if (imgLauch != null)
                //        {
                //            imgLauch.Visible = false;
                //        }
                //        System.Web.UI.WebControls.Image imgEdit = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgEdit");
                //        if (imgEdit != null)
                //        {
                //            imgEdit.Visible = false;
                //        }
                //        System.Web.UI.WebControls.Image imgDelete = (System.Web.UI.WebControls.Image)e.Row.FindControl("imgDelete");
                //        if (imgDelete != null)
                //        {
                //            imgDelete.Visible = false;
                //        }
                //    }
                //}
            }
        }

        protected void btnAccept_Click(object sender, ImageClickEventArgs e)
        {
            string UserName = Page.User.Identity.Name;
            DateTime checkDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, DateTime.Now.Hour, DateTime.Now.Minute, 0);
            checkDate = checkDate.AddHours(1);
           
            DateTime tmpDate;

            if (Page.IsValid)
            {
                try
                {
                    lblAlert.Text = "";

                    if (!DateTime.TryParse(txtSimulationFrom.Text, out tmpDate))
                    {
                        lblAlert.Text = "Invalid datetime of Simuation";
                        return;
                    }

                    if (!DateTime.TryParse(txtLauchAt.Text, out tmpDate))
                    {
                        lblAlert.Text = "Invalid datetime of Lauched At";
                        return;
                    }

                    checkDate = DateTime.Now.AddMinutes(-10);
                    if (DateTime.Parse(txtLauchAt.Text) >= checkDate)
                    {
                        if (Request.QueryString["action"].ToString().ToLower() == "edit" && Request.QueryString["ID"] != null)  //Edit
                        {
                            string ID = Request.QueryString["ID"].ToString();
                            query = string.Format(@"Update ScenarioLaunch set ScenarioID={0},WorkStation={1},StartTime='{2}',LaunchedAt='{3}',
                                                    ReportErrors='{4}',ReportResults='{5}',LaunchedBy='{6}' where ID={7}"
                                , ddlScenario.SelectedValue, ddlPC.SelectedValue, txtSimulationFrom.Text, txtLauchAt.Text, txtReportError.Text, txtReportResult.Text, UserName, ID);
                            btnContinue.Visible = false;
                            objDB.UpdateByString(constr, query);
                        }
                        else if (Request.QueryString["action"].ToString().ToLower() == "add")
                        {
                            query = string.Format(@"Insert into ScenarioLaunch(ScenarioID,WorkStation,StartTime,LaunchedAt,ReportErrors,ReportResults,LaunchedBy)
                                                        values ({0},{1},'{2}','{3}','{4}','{5}','{6}')"
                                 , ddlScenario.SelectedValue, ddlPC.SelectedValue, txtSimulationFrom.Text, txtLauchAt.Text, txtReportError.Text, txtReportResult.Text, UserName);
                            btnContinue.Visible = true;
                            objDB.UpdateByString(constr, query);
                        }

                        //return list
                        Response.Redirect("ScenarioLaunching.aspx?action=list");
                        txtFrom.Text = txtSimulationFrom.Text;

                        //this.mulViewAdd.ActiveViewIndex = 0;
                    }
                    else
                    {
                        lblAlert.Text = "LaunchedAt should be later than the current time (" + checkDate.ToString(CommonLib.gFormatDatetime) + ")";
                    }
                    
                }
                catch (Exception ex)
                {
                    lblAlert.Text = "Update ScenarioLaunch not successfully." + ex.Message;
                }
            }
        }

       
        protected void btnCancel_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("ScenarioLaunching.aspx?action=list");
        }

        protected void btnContinue_Click(object sender, ImageClickEventArgs e)
        {
            Response.Redirect("ScenarioLaunching.aspx?action=add");
        }

        protected void linkDelete_Click(object sender, EventArgs e)
        {
            //Rem: Don't go to another page to delete
            //DeleteScenario();
        }

        private void DeleteScenario()
        {
            try
            {
                lblAlert.Text = "";
                string strID = Request.QueryString["ID"].ToString();
                objDB.UpdateByString(constr, "Delete from ScenarioLaunch Where ID=" + strID);
                Response.Redirect("ScenarioLaunching.aspx?action=list");
            }
            catch (Exception ex)
            {
                lblAlert.Text = "Delete ScenarioLaunch not successfully." + ex.Message;
            }
        }

        protected void btndAdd_Click(object sender, ImageClickEventArgs e)
        {
            BindScenarioList();
        }

        protected void btnSearch_Click(object sender, ImageClickEventArgs e)
        {
            BindGrid();
        }
    }
}
