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
        string constr = @"server=10.30.56.45;database=APC;User Id=sa;Password=123456;connect timeout=50;";
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();

        public enum ADCParam
        {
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
            output,
            restart,
            archive,
            system_basemodel
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                lblStatus.Visible = false;
                GetConfiguration();
            }
        }

        protected void btnSave_Click(object sender, ImageClickEventArgs e)
        {
            string gSQL ="";
            try
            {

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtIncomming_realtime.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_realtime.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtIncomming_Scenario1.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_scenario1.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtIncomming_Scenario2.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_scenario2.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtIncomming_Scenario3.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_scenario3.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtIncomming_Scenario4.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_scenario4.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtIncomming_Scenario5.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_scenario5.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtIncomming_Scenario6.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_scenario6.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + nudIncomming_Interval.Text + "' WHERE ConfigKey = '" + ADCParam.incomming_interval.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtArchive.Text + "' WHERE ConfigKey = '" + ADCParam.archive.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtInput.Text + "' WHERE ConfigKey = '" + ADCParam.input.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + nudInput_Interval.Text + "' WHERE ConfigKey = '" + ADCParam.input_interval.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtOutput.Text + "' WHERE ConfigKey = '" + ADCParam.output.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtRestart.Text + "' WHERE ConfigKey = '" + ADCParam.restart.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                gSQL = "UPDATE ADCConfiguration SET ConfigValue = '" + txtSystem_BaseModel.Text + "' WHERE ConfigKey = '" + ADCParam.system_basemodel.ToString() + "'";
                objDB.UpdateByString(constr, gSQL);

                lblStatus.Visible = true;
                lblStatus.Text = "Update sucessfully";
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
                    if (dr["ConfigKey"].ToString().ToLower() == ADCParam.archive.ToString().ToLower())
                    {
                        txtArchive.Text = dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_interval.ToString().ToLower())
                    {
                        nudIncomming_Interval.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_realtime.ToString().ToLower())
                    {
                        txtIncomming_realtime.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_scenario1.ToString().ToLower())
                    {
                        txtIncomming_Scenario1.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_scenario2.ToString().ToLower())
                    {
                        txtIncomming_Scenario2.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_scenario3.ToString().ToLower())
                    {
                        txtIncomming_Scenario3.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_scenario4.ToString().ToLower())
                    {
                        txtIncomming_Scenario4.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_scenario5.ToString().ToLower())
                    {
                        txtIncomming_Scenario5.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.incomming_scenario6.ToString().ToLower())
                    {
                        txtIncomming_Scenario6.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.input.ToString().ToLower())
                    {
                        txtInput.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.input_interval.ToString().ToLower())
                    {
                        nudInput_Interval.Text = dr.IsNull("ConfigValue") ? "" : dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.output.ToString().ToLower())
                    {
                        txtOutput.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.restart.ToString().ToLower())
                    {
                        txtRestart.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
                    }
                    else if (dr["ConfigKey"].ToString().ToLower() == ADCParam.system_basemodel.ToString().ToLower())
                    {
                        txtSystem_BaseModel.Text =  dr.IsNull("ConfigValue")?"": dr["ConfigValue"].ToString();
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