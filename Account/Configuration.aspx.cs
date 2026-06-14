using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace APCWeb.Admin
{
    public partial class FoldersConfiguration : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();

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

            email_host,
            email_port,
            email_ssl,
            email_account,
            email_password,
            email_accountrole,

            email_error,    //scenario0 techinical man
            email_status,    //scenario0 managers
            email_realtime_to,
            email_realtime_cc
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                lblStatus.Visible = false;
                GetConfiguration();

                txtemail_password.Attributes["value"] = txtemail_password.Text;
            }

        }

        protected void btnSave_Click(object sender, ImageClickEventArgs e)
        {
            string gSQL ="";
            try
            {

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtWorkingFolder.Text + "' WHERE ConfigKey = '" + ADCParam.working_folder.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + nudIncomming_Interval.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_interval.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + nudInput_Interval.Text + "' WHERE ConfigKey = '" + ADCParam.input_interval.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + nudScenario_Interval.Text + "' WHERE ConfigKey = '" + ADCParam.s0_interval.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtScenarioLaunchedTime.Text + "' WHERE ConfigKey = '" + ADCParam.s0_starttime.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtemail_host.Text + "' WHERE ConfigKey = '" + ADCParam.email_host.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtemail_port.Text + "' WHERE ConfigKey = '" + ADCParam.email_port.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtemail_account.Text + "' WHERE ConfigKey = '" + ADCParam.email_account.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtemail_password.Text + "' WHERE ConfigKey = '" + ADCParam.email_password.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtemail_role.Text + "' WHERE ConfigKey = '" + ADCParam.email_accountrole.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                if (chkemail_ssl.Checked)
                {
                    gSQL = "UPDATE ADCConfiguration SET ConfigValue = 'true' WHERE ConfigKey = '" + ADCParam.email_ssl.ToString() + "'";
                }
                else
                {
                    gSQL = "UPDATE ADCConfiguration SET ConfigValue = 'false' WHERE ConfigKey = '" + ADCParam.email_ssl.ToString() + "'";
                }
                objDB.UpdateByString(constr, gSQL);


                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtEmailError.Text + "' WHERE ConfigKey = '" + ADCParam.email_error.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtEmailStatus.Text + "' WHERE ConfigKey = '" + ADCParam.email_status.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtEmailRealtimeTo.Text + "' WHERE ConfigKey = '" + ADCParam.email_realtime_to.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtEmailRealtimeCC.Text + "' WHERE ConfigKey = '" + ADCParam.email_realtime_cc.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                lblStatus.Visible = true;
                lblStatus.Text = "Update successfully";
            }
            catch (Exception ex)
            {
                lblStatus.Visible = true;
                lblStatus.Text = ex.Message;
            }
        }

        private void GetConfiguration()
        {
            DataSet ds = new DataSet();
            try
            {
                ds = objDB.AddDataset(constr, "Select * from ADCConfiguration", "APCConfiguration");

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    if (dr["ConfigKey"].ToString().ToLower() == ADCParam.working_folder.ToString().ToLower())
                    {
                        txtWorkingFolder.Text = dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_interval.ToString().ToLower())
                    {
                        nudIncomming_Interval.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.input_interval.ToString().ToLower())
                    {
                        nudInput_Interval.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.s0_interval.ToString().ToLower())
                    {
                        nudScenario_Interval.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }

                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_host.ToString().ToLower())
                    {
                        txtemail_host.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_port.ToString().ToLower())
                    {
                        txtemail_port.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_account.ToString().ToLower())
                    {
                        txtemail_account.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_password.ToString().ToLower())
                    {
                        txtemail_password.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_accountrole.ToString().ToLower())
                    {
                        txtemail_role.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_ssl.ToString().ToLower())
                    {
                        chkemail_ssl.Checked=  dr.IsNull("ConfigValue") ? false : Boolean.Parse(dr["ConfigValue"].ToString());
                    }

                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_error.ToString().ToLower())
                    {
                        txtEmailError.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_status.ToString().ToLower())
                    {
                        txtEmailStatus.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_realtime_cc.ToString().ToLower())
                    {
                        txtEmailRealtimeCC.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.email_realtime_to.ToString().ToLower())
                    {
                        txtEmailRealtimeTo.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.s0_starttime.ToString().ToLower())
                    {
                        txtScenarioLaunchedTime.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Visible = true;
                lblStatus.Text = ex.Message;
            }
        }
    }
}