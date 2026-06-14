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
    public partial class Station : System.Web.UI.Page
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
                //query = string.Format(@"Select * from Stations where [TableName]<>'' and [FieldName]<>'' order by [TableName],[FieldName]");
                //  Changed to make sure the Header,FileName exist in the database
                query = @"SELECT T1.* FROM Stations T1, 
                            (select t.name AS table_name,
                            c.name AS column_name
                            from sys.tables AS t
                            inner join sys.columns c ON t.OBJECT_ID = c.OBJECT_ID) T2
                            where T1.TableName<>'' and T1.FieldName<>'' AND
	                            T1.TableName=T2.table_name and T1.FieldName=T2.column_name
                            order by TableName,FieldName";

                DataTable dt = objDB.AddDataset(constr, query, "DataMap").Tables[0];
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
                Label lblTableName = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblTableName");
                Label lblFieldName = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblFieldName");
                CheckBox chkIsUsed = (CheckBox)grdDetail.Rows[e.RowIndex].FindControl("chkIsUsed");
                TextBox txtDescription = (TextBox)grdDetail.Rows[e.RowIndex].FindControl("txtDescription");

                query = String.Format(@"Update Stations set Name='{0}',IsUsed='{1}' Where TableName='{2}' and FieldName='{3}'"
                    , txtDescription.Text, chkIsUsed.Checked, lblTableName.Text, lblFieldName.Text);
                objDB.UpdateByString(constr, query);
                grdDetail.EditIndex = -1;
                FillGridDetail();
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Failed to update Station Description." + ex.Message;
            }
        }
        protected void grdDetail_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label lblTableName = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblTableName");
            Label lblFieldName = (Label)grdDetail.Rows[e.RowIndex].FindControl("lblFieldName");

            query = String.Format("Delete Stations Where Where TableName='{0}' and FieldName='{1}'", lblTableName.Text, lblFieldName.Text);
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