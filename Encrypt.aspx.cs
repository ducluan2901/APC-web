using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.Configuration;
using System.Web.Configuration;

namespace APCWeb
{
    public partial class Encrypt : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void EncryptConnectionstring()
        {
            Configuration config = WebConfigurationManager.OpenWebConfiguration(Request.ApplicationPath);

            ConfigurationSection section = config.GetSection("connectionStrings");

            if (!section.SectionInformation.IsProtected)
            {
                try
                {
                    section.SectionInformation.ProtectSection("DataProtectionConfigurationProvider");
                    //section.SectionInformation.ProtectSection("RSAProtectedConfigurationProvider");
                    config.Save();
                    lblStatus.Text = "Encrypt sucessfully";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = ex.Message;
                }
            }
        }

        private void DecryptConnectionstring()
        {

            Configuration config = WebConfigurationManager.OpenWebConfiguration(Request.ApplicationPath);

            ConfigurationSection section = config.GetSection("connectionStrings");

            if (section.SectionInformation.IsProtected)
            {
                try
                {
                    section.SectionInformation.UnprotectSection();
                    config.Save();
                    lblStatus.Text = "Decrypt sucessfully";
                }
                catch (Exception ex)
                {
                    lblStatus.Text = ex.Message;
                }
            }
        }

        protected void btnEncrypt_Click(object sender, EventArgs e)
        {
            EncryptConnectionstring();
        }

        protected void btnDecrypt_Click(object sender, EventArgs e)
        {
            DecryptConnectionstring();     
        }
    }
}