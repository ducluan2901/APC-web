using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Account_Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
            //string test = System.Configuration.ConfigurationManager.AppSettings["SuperUser"];
            if (Request.IsAuthenticated)
            {
                string mp = HttpUtility.UrlEncode(Request.QueryString["ReturnUrl"]);
                if (mp != null)
                {
                    //mp = mp.ToLower();
                    //if (mp.IndexOf("%2fadmin") > -1)
                    //{
                        Response.Redirect("~/AccessDenied.aspx");
                    //}
                }
            }
        

        //RegisterHyperLink.NavigateUrl = "Register.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.QueryString["ReturnUrl"]);
    }

    protected void LoginButton_Click(object sender, ImageClickEventArgs e)
    {

    }
}
