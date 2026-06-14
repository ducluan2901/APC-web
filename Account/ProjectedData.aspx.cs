using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using APCWeb.Classes;

namespace APCWeb.Account
{
    public partial class ProjectedData : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillGridDetail();
            }
        }

        private void FillGridDetail()
        {
            try
            {
                //query = string.Format(@"Select * from ProjectedData order by [Header],[FileName]");
                //  Changed to make sure the Header,FileName exist in the database
                query = @"Select t1.* from ProjectedData t1, sysobjects t2
                            where t1.FileName=t2.name and t2.xtype = 'U'
                            order by [Header],[FileName]";

                DataTable dt = objDB.AddDataset(constr, query, "ProjectedData").Tables[0];
                if (dt.Rows.Count > 0)
                {
                    grdDetail.DataSource = dt;
                    grdDetail.DataBind();
                }
                else
                {
                    dt.Rows.Add(dt.NewRow());
                    grdDetail.DataSource = dt;
                    grdDetail.DataBind();

                    int TotalColumns = grdDetail.Rows[0].Cells.Count;
                    grdDetail.Rows[0].Cells.Clear();
                    grdDetail.Rows[0].Cells.Add(new TableCell());
                    grdDetail.Rows[0].Cells[0].ColumnSpan = TotalColumns;
                    grdDetail.Rows[0].Cells[0].Text = "No Record Found";
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Failed to fill data to." + ex.Message;
            }
        }

        protected void grdDetail_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            grdDetail.EditIndex = -1;
            FillGridDetail();
        }
        protected void grdDetail_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                Label lbllblHeader = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblHeader");
                Label lblFileName = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblFileName");
                TextBox txtDescription = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtDescription");
                CheckBox chkShowRaw = (CheckBox)grdDetail.Rows[e.RowIndex].FindControl("chkShowRaw");
                CheckBox chkShowProcessed = (CheckBox)grdDetail.Rows[e.RowIndex].FindControl("chkShowProcessed");

                query = String.Format(@"Update ProjectedData set HeaderDesc='{0}' ,ShowRaw='{1}',ShowProcessed='{2}' Where Header='{3}' and FileName='{4}'"
                    , txtDescription.Text, chkShowRaw.Checked, chkShowProcessed.Checked, lbllblHeader.Text, lblFileName.Text);
                objDB.UpdateByString(constr, query);
                grdDetail.EditIndex = -1;
                FillGridDetail();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Failed to update Load Dispatch Parameter Description." + ex.Message;
            }
        }
        protected void grdDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label lbllblHeader = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblHeader");
            Label lblFileName = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblFileName");

            query = String.Format("Delete ProjectedData Where Where Header='{0}' and FileName='{1}'", lbllblHeader.Text, lblFileName.Text);
            objDB.DeleteByString(constr, query);

            FillGridDetail();
        }
        protected void grdDetail_RowCommand(object sender, GridViewCommandEventArgs e)
        {
        }

        protected void grdDetail_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdDetail.EditIndex = e.NewEditIndex;
            grdDetail.SelectedIndex = e.NewEditIndex;
            FillGridDetail();
        }
    }
}