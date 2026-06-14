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
using System.Xml.Linq;
using System.Drawing;

namespace APCWeb.Account
{
    public partial class Users : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                lblUser.Font.Bold = true;
                lblUser.ForeColor = Color.Red;

                lblManageRoles.Font.Bold = false;
                lblManageRoles.ForeColor = Color.Black;

                BindGroupToList(gridGroup);
            }

            if (Request.QueryString["action"] == null)
            {
                this.col.BindToControl = this.gridUsers;
                this.col.DataSource = Membership.GetAllUsers();
                this.gridUsers.DataSource = this.col.DataSourcePaged;
                this.mulView.ActiveViewIndex = 0;
            }
            else
            {
                switch (Request.QueryString["action"].ToLower())
                {
                    case "add":
                        this.mulView.ActiveViewIndex = 1;
                        this.mulViewAdd.ActiveViewIndex = 0;
                        if (!Page.IsPostBack)
                        {
                            UserName.Text = "";
                            Password.Text = "";
                            ConfirmPassword.Text = "";
                            Email.Text = "";
                            BindGroupToList(gridGroup);
                        }
                        break;
                    case "edit":
                        this.mulView.ActiveViewIndex = 2;
                        this.mulViewEdit.ActiveViewIndex = 0;
                        if (Request.QueryString["USERID"] != null)
                        {
                            if (!Page.IsPostBack)
                            {
                                BindGroupToList(gridEGroup);
                                GetUserInfor(Request.QueryString["USERID"]);
                            }
                        }
                        break;
                    case "delete":
                        //this.mulView.ActiveViewIndex = 3;
                        //this.mulViewDelete.ActiveViewIndex = 0;
                        DeleteUser();
                        break;
                    case "list":
                        if (!Page.IsPostBack)
                        {
                            this.col.BindToControl = this.gridUsers;
                            this.col.DataSource = Membership.GetAllUsers();
                            this.gridUsers.DataSource = this.col.DataSourcePaged;
                        }
                        this.mulView.ActiveViewIndex = 0;
                        break;
                    default:
                        if (!Page.IsPostBack)
                        {
                            this.col.BindToControl = this.gridUsers;
                            this.col.DataSource = Membership.GetAllUsers();
                            this.gridUsers.DataSource = this.col.DataSourcePaged;
                        }
                        this.mulView.ActiveViewIndex = 0;
                        break;
                }
            }

        }
        private void BindGroupToList(GridView UserGroup)
        {   // Get all of the roles
            string[] roles = Roles.GetAllRoles();
            DataTable dt = new DataTable();
            dt.Columns.Add("RoleName", Type.GetType("System.String"));
            for (int i = 0; i < roles.Length; i++)
            {
                dt.Rows.Add();
                dt.Rows[dt.Rows.Count - 1]["RoleName"] = roles[i];
            }
            UserGroup.DataSource = dt;
            UserGroup.DataBind();
        }
        private void GetUserInfor(string UserName)
        {
            MembershipUser User = Membership.GetUser(UserName);
            this.txtEUsername.Text = User.UserName;
            //this.txtEPasssword.Text = User.GetPassword();
            this.txtEEmail.Text = Convert.ToString(User.Email);
            this.ckbEdit.Checked = User.IsApproved;
            
            string[] arrRole = Roles.GetRolesForUser(UserName);
            // Loop through the Repeater's Items and check or uncheck the checkbox as needed     
            foreach (GridViewRow row in gridEGroup.Rows)
            {
                // Programmatically reference the CheckBox     
                CheckBox ckb = (CheckBox)row.FindControl("ckb");
                string rolename = ((Label)row.FindControl("lblRoleName")).Text;
                // See if RoleCheckBox.Text is in selectedUsersRoles    
                for (int i=0;i<arrRole.Length;i++)
                {
                    if (arrRole[i].ToString() == rolename)
                    {
                        ckb.Checked = true;
                        break;
                    }
                    else
                    {
                        ckb.Checked = false;
                    }

                }
            }
        }
       
        protected void btnAccept_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                // Add new membership
                MembershipCreateStatus status = new MembershipCreateStatus();
                MembershipUser newUser = Membership.CreateUser(this.UserName.Text.Trim(), this.Password.Text.Trim(), this.Email.Text.Trim(), "123", "123", true, out status);
                if (newUser != null)
                {
                    try
                    {
                        foreach (GridViewRow row in gridGroup.Rows)
                        {
                            // Programmatically reference the CheckBox          
                            CheckBox ckb = (CheckBox)row.FindControl("ckb");
                            string rolename = ((Label)row.FindControl("lblRoleName")).Text;
                            // See if RoleCheckBox.Text is in selectedUsersRoles        
                            if (ckb.Checked)
                            {
                                if (!Roles.IsUserInRole(newUser.UserName, rolename))
                                    Roles.AddUserToRole(newUser.UserName, rolename);
                            }
                        }
                        this.mulViewAdd.ActiveViewIndex = 1;
                    }
                    catch (Exception ex)
                    {
                        this.ErrorMessage.Text = ex.Message;
                    }
                }
                else
                {
                    this.ErrorMessage.Text = GetErrorMessage(status);
                }
            }
        }

        public string GetErrorMessage(MembershipCreateStatus status)
        {
            switch (status)
            {
                case MembershipCreateStatus.DuplicateUserName:
                    return Resources.Resource.DuplicateUsername;

                case MembershipCreateStatus.DuplicateEmail:
                    return Resources.Resource.DuplicateEmail;

                case MembershipCreateStatus.InvalidPassword:
                    return Resources.Resource.InvalidPassword + ". Passwords must conform to the password strength requirements";

                case MembershipCreateStatus.InvalidEmail:
                    return Resources.Resource.InvalidEmail;

                case MembershipCreateStatus.InvalidAnswer:
                    return Resources.Resource.InvalidAnswer;

                case MembershipCreateStatus.InvalidQuestion:
                    return Resources.Resource.InvalidQuestion;

                case MembershipCreateStatus.InvalidUserName:
                    return Resources.Resource.InvalidUserName;

                case MembershipCreateStatus.ProviderError:
                    return Resources.Resource.ProviderError;
                case MembershipCreateStatus.UserRejected:
                    return Resources.Resource.UserRejected;

                default:
                    return Resources.Resource.DefaultError;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Users.aspx?mod=users");
        }
        protected void btnContinue_Click(object sender, EventArgs e)
        {
            Response.Redirect("Users.aspx?mod=users&action=add");
        }

        protected void btnEAccept_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                try
                {
                    string UserName = Request.QueryString["USERID"].ToString();
                    MembershipUser user = Membership.GetUser(UserName);
                    if (this.ckbReset.Checked)
                    {

                        //string pw = user.ResetPassword();
                        bool ok = user.ChangePassword(user.ResetPassword(), this.txtEPasssword.Text.Trim());
                    }

                    user.Email = this.txtEEmail.Text.Trim();

                    try
                    {
                        Membership.UpdateUser(user);
                    }
                    catch (Exception ex)
                    {
                        string str = ex.Message;
                    }

                    foreach (GridViewRow row in gridEGroup.Rows)
                    
                    {
                        // Programmatically reference the CheckBox          
                        CheckBox ckb = ((CheckBox)row.FindControl("ckb"));
                        string rolename = ((Label)row.FindControl("lblRoleName")).Text;
                        //string rolename = this.gridEGroup.DataKeys[row.RowIndex].Value.ToString();

                        // See if RoleCheckBox.Text is in selectedUsersRoles        
                        if (ckb.Checked)
                        {
                            if (!Roles.IsUserInRole(user.UserName, rolename))
                                Roles.AddUserToRole(user.UserName, rolename);
                        }
                        else
                        {
                            if (Roles.IsUserInRole(user.UserName, rolename))
                                Roles.RemoveUserFromRole(user.UserName, rolename);
                        }
                    }

                    this.mulViewEdit.ActiveViewIndex = 1;
                }
                catch (Exception ex)
                {
                    this.Literal1.Text = Resources.Resource.DefaultError;
                }
            }
        }

        protected void linkDelete_Click(object sender, EventArgs e)
        {
            //Rem: dont go to other page to delete
            //DeleteUser();
        }

        private void DeleteUser()
        {
            try
            {
                string UserName = Request.QueryString["USERID"].ToString();
                if (UserName.ToLower() != "admin")
                {
                    string[] roles = Roles.GetRolesForUser(UserName);
                    if (roles.Length > 0)
                    {
                        Roles.RemoveUserFromRoles(UserName, roles);
                    }
                    Membership.DeleteUser(UserName);
                    this.Response.Redirect("Users.aspx?mod=users");
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                string str = ex.Message;
            }
        }

        protected void ckbReset_CheckedChanged(object sender, EventArgs e)
        {

            this.txtEPasssword.Enabled = this.ckbReset.Checked;
        }
    }
}