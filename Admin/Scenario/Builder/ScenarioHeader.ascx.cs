using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using APCWeb.Classes;

namespace APCWeb.Admin
{
    public partial class ScenarioHeader : System.Web.UI.UserControl
    {
        public CommonLib.ScenarioFunction funtionType;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.Page.IsPostBack)
            {
                BoldSelectedItem();
            }
        }

        private void BoldSelectedItem()
        {
            string UserLogin = Page.User.Identity.Name;

            lblScenarioBuilder.Font.Bold = false;
            lblScenarioBuilder.ForeColor = Color.Black;

            lblScenarioLaunching.Font.Bold = false;
            lblScenarioLaunching.ForeColor = Color.Black;

            lblSchemeBuilder.Font.Bold = false;
            lblSchemeBuilder.ForeColor = Color.Black;


            //lblSchemeParam.Font.Bold = false;
            //lblSchemeParam.ForeColor = Color.Black;

            if (funtionType == CommonLib.ScenarioFunction.ScenarioBuilder)
            {
                lblScenarioBuilder.Font.Bold = true;
                lblScenarioBuilder.ForeColor = Color.Red;

            }
            else if (funtionType == CommonLib.ScenarioFunction.ScenarioLaunching)
            {
                lblScenarioLaunching.Font.Bold = true;
                lblScenarioLaunching.ForeColor = Color.Red;
            }
            else if (funtionType == CommonLib.ScenarioFunction.SchemeBuilder)
            {
                lblSchemeBuilder.Font.Bold = true;
                lblSchemeBuilder.ForeColor = Color.Red;
            }
            //else if (funtionType == CommonLib.ScenarioFunction.SchemeParameter)
            //{
            //    lblSchemeParam.Font.Bold = true;
            //    lblSchemeParam.ForeColor = Color.Red;
            //}

            if (APCWeb.Classes.CommonLib.GetLoginRole(UserLogin) == APCWeb.Classes.CommonLib.LoginRole.Normal)
            {
                //tdSchemeParam.Visible = false;
                tdScenarioLaunching.Visible = false;
            }
        }
    }
}