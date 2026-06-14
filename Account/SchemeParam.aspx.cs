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

namespace APCWeb
{
    public partial class SchemeParam : System.Web.UI.Page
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
                if (APCWeb.Classes.CommonLib.GetLoginRole(UserLogin) == APCWeb.Classes.CommonLib.LoginRole.Normal)
                {
                    return;
                }

                //ScenarioHeader.funtionType = CommonLib.ScenarioFunction.SchemeParameter;

                FillGridConstant();
            }
        }

        #region Scenario Constant
        public void FillGridConstant()
        {
            query = "Select * from SchemeParam order by Site,Name";
            DataTable constants = objDB.AddDataset(constr, query, "SchemeParam").Tables[0];
            if (constants.Rows.Count > 0)
            {
                grdScenarioConstant.DataSource = constants;
                grdScenarioConstant.DataBind();
            }
            else
            {
                constants.Rows.Add(constants.NewRow());
                grdScenarioConstant.DataSource = constants;
                grdScenarioConstant.DataBind();

                int TotalColumns = grdScenarioConstant.Rows[0].Cells.Count;
                grdScenarioConstant.Rows[0].Cells.Clear();
                grdScenarioConstant.Rows[0].Cells.Add(new TableCell());
                grdScenarioConstant.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                grdScenarioConstant.Rows[0].Cells[0].Text = "No Record Found";
            }
        }
        protected void grdScenarioConstant_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        protected void grdScenarioConstant_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdScenarioConstant.EditIndex = -1;
            FillGridConstant();
        }
        protected void grdScenarioConstant_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            Label lblId = (Label)grdScenarioConstant.Rows[e.RowIndex].FindControl("lblId");
            TextBox txtName = (TextBox)grdScenarioConstant.Rows[e.RowIndex].FindControl("txtName");
            TextBox txtSite = (TextBox)grdScenarioConstant.Rows[e.RowIndex].FindControl("txtSite");
            TextBox txtRampUp = (TextBox)grdScenarioConstant.Rows[e.RowIndex].FindControl("txtRampUp");
            TextBox txtRampDown = (TextBox)grdScenarioConstant.Rows[e.RowIndex].FindControl("txtRampDown");
            TextBox txtUnits = (TextBox)grdScenarioConstant.Rows[e.RowIndex].FindControl("txtUnits");
            TextBox txtMinValue = (TextBox)grdScenarioConstant.Rows[e.RowIndex].FindControl("txtMinValue");
            TextBox txtAvgValue = (TextBox)grdScenarioConstant.Rows[e.RowIndex].FindControl("txtAvgValue");
            TextBox txtMaxValue = (TextBox)grdScenarioConstant.Rows[e.RowIndex].FindControl("txtMaxValue");

            query = String.Format("Update SchemeParam set Site='{0}',RampUp='{1}',RampDown='{2}',Units='{3}',MinValue={4},AvgValue={5},MaxValue={6},Name='{7}' Where ID={8}", txtSite.Text, txtRampUp.Text, txtRampDown.Text, txtUnits.Text, txtMinValue.Text, txtAvgValue.Text, txtMaxValue.Text,txtName.Text,lblId.Text);
            objDB.UpdateByString(constr, query);
            grdScenarioConstant.EditIndex = -1;
            FillGridConstant();

        }
        protected void grdScenarioConstant_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label lblId = (Label)grdScenarioConstant.Rows[e.RowIndex].FindControl("lblId");

            query = String.Format("Delete SchemeParam Where ID={0}", lblId.Text);
            objDB.DeleteByString(constr, query);

            FillGridConstant();
        }
        protected void grdScenarioConstant_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("Insert"))
            {
                TextBox txtName = (TextBox)grdScenarioConstant.FooterRow.FindControl("txtNewName");
                TextBox txtSite = (TextBox)grdScenarioConstant.FooterRow.FindControl("txtNewSite");
                TextBox txtRampUp = (TextBox)grdScenarioConstant.FooterRow.FindControl("txtNewRampUp");
                TextBox txtRampDown = (TextBox)grdScenarioConstant.FooterRow.FindControl("txtNewRampDown");
                TextBox txtUnits = (TextBox)grdScenarioConstant.FooterRow.FindControl("txtNewUnits");
                TextBox txtMinValue = (TextBox)grdScenarioConstant.FooterRow.FindControl("txtNewMinValue");
                TextBox txtAvgValue = (TextBox)grdScenarioConstant.FooterRow.FindControl("txtNewAvgValue");
                TextBox txtMaxValue = (TextBox)grdScenarioConstant.FooterRow.FindControl("txtNEwMaxValue");

                query = String.Format(@"Insert into SchemeParam(Name,Site,RampUp,RampDown,Units,MinValue,AvgValue,MaxValue)
                                    Values ('{0}','{1}',{2},{3},'{4}',{5},{6},{7})"
                    ,txtName.Text, txtSite.Text, txtRampUp.Text, txtRampDown.Text, txtUnits.Text, txtMinValue.Text, txtAvgValue.Text, txtMaxValue.Text);
                objDB.UpdateByString(constr, query);

                FillGridConstant();
            }
        }
        protected void grdScenarioConstant_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdScenarioConstant.EditIndex = e.NewEditIndex;
            grdScenarioConstant.SelectedIndex = grdScenarioConstant.EditIndex;
            FillGridConstant();
        }

        #endregion
    }
}