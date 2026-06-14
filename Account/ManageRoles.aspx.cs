using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Drawing;

namespace APCWeb.Account
{
    public partial class ManageRoles : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                lblUser.Font.Bold = false;
                lblUser.ForeColor = Color.Black;

                lblManageRoles.Font.Bold = true;
                lblManageRoles.ForeColor = Color.Red;

                DisplayRolesInGrid();
            }
        }

        private void DisplayRolesInGrid()
        {
            //RoleList.DataSource = Roles.GetAllRoles();
            string query = @"SELECT RoleName,Description FROM [aspnet_Roles] ORDER BY [RoleName]";
            DataTable table = new DataTable();
            table = objDB.AddDataset(constr, query, "aspnet_Roles").Tables[0];
            RoleList.DataSource = table;
            RoleList.DataBind();
        }


        protected void CreateRoleButton_Click(object sender, EventArgs e)
        {
            string newRoleName = RoleName.Text.Trim();

            if (!Roles.RoleExists(newRoleName))
            {
                // Create the role
                Roles.CreateRole(newRoleName);
                
                //Update role's description
                string query = @"Update [aspnet_Roles] Set Description='" + txtDescription.Text.Trim() + "' and RoleName='" + RoleName.Text.Trim() + "'" ;
                objDB.UpdateByString(constr,query);

                // Refresh the RoleList Grid
                DisplayRolesInGrid();
            }

            RoleName.Text = string.Empty;
        }

        protected void RoleList_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Get the RoleNameLabel
            Label RoleNameLabel = RoleList.Rows[e.RowIndex].FindControl("RoleNameLabel") as Label;

            // Delete the role
            Roles.DeleteRole(RoleNameLabel.Text, false);

            // Rebind the data to the RoleList grid
            DisplayRolesInGrid();
        }
    }
}