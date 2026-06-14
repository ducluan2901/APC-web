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


namespace APCWeb.Admin
{
    public partial class ScenarioConfiguration : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ScenarioHeader.funtionType = CommonLib.ScenarioFunction.StatingTime;

                BindGrid();

                lblLastestTime.Font.Bold = true;
                lblLastestTime.ForeColor = Color.Red;

                txtDuration.Text = "7";
                LoadDefaultValue();
            }
        }


        private void BindGrid()
        {
            DateTime minDate = DateTime.MaxValue;
            DateTime tmpDate = DateTime.MaxValue;
            try
            {


                //Bind ScenarioList
                query = string.Format(@"select MAX(UTC) MaxUTC,'GASMET' RealtimeSite from GASMET
                                        UNION
                                        select MAX(UTC),'VINCENT' site from VINCENT_T
                                        UNION
                                        select MAX(UTC),'WEST' site from WEST_T
                                        UNION
                                        select MAX(UTC),'ALPINE' site from ALPINE_Q");
                DataTable dtTime = objDB.AddDataset(constr, query, "ScenarioList").Tables[0];
                grdSite.DataSource = dtTime;
                grdSite.DataBind();

                for (int i = 0; i < dtTime.Rows.Count; i++)
                {
                    tmpDate = DateTime.Parse(dtTime.Rows[i]["MaxUTC"].ToString());
                    if (minDate > tmpDate)
                    {
                        minDate = tmpDate;
                    }
                }

                if (minDate == DateTime.MaxValue)
                {
                    lblLastestTime.Text = "There is no data";
                }
                else
                {
                    lblLastestTime.Text = minDate.ToString(Classes.CommonLib.gFormatDatetime);
                }
                txtFrom.Text = lblLastestTime.Text;
            }
            catch
            {

            }
        }

        private void LoadDefaultValue()
        {
            string UserLogin = Page.User.Identity.Name;
            bool IsExisted = false;
            query = String.Format(@"Select * from ScenarioStartTime Where UserName='{0}'", UserLogin);
            DataTable dtExist = objDB.AddDataset(constr, query, "Exist").Tables[0];
            if (dtExist.Rows.Count > 0) IsExisted = true;

            if (IsExisted)
            {
                txtDuration.Text = dtExist.Rows[0]["Duration"].ToString();
                txtFrom.Text = DateTime.Parse(dtExist.Rows[0]["StartTime"].ToString()).ToString(Classes.CommonLib.gFormatDatetime);
            }
        }

        protected void btnSave_Click(object sender, ImageClickEventArgs e)
        {
            DateTime tmpDate;
            DateTime minDate;
            int duration;
            string UserLogin = Page.User.Identity.Name;
            try
            {
                tmpDate = DateTime.Parse(txtFrom.Text);
                minDate = DateTime.Parse(lblLastestTime.Text);
                duration = int.Parse(txtDuration.Text);

                if (tmpDate > minDate)
                {
                    lblStatus.Text = "The start time is invalid. It shoud be smaller then the lastest date of Real-time.";
                    return;
                }

                //Update to database
                bool IsExisted = false;
                query = String.Format(@"Select * from ScenarioStartTime Where UserName='{0}'", UserLogin);
                DataTable dtExist = objDB.AddDataset(constr, query, "Exist").Tables[0];
                if (dtExist.Rows.Count > 0) IsExisted = true;

                if (IsExisted)
                {
                    query = String.Format(@"Update ScenarioStartTime set StartTime='{0}',Duration={1} where UserName='{2}'"
                                          , tmpDate, duration, UserLogin);
                }
                else
                {
                    query = String.Format(@"Insert into ScenarioStartTime(StartTime,Duration,UserName)
                                            Values('{0}',{1},'{2}')", tmpDate, duration, UserLogin);
                }
                objDB.UpdateByString(constr, query);
                lblStatus.Text = "Update data successfully.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = ex.Message;
            }
        }
    }
}