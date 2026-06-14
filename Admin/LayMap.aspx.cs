using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace APCWeb.Admin
{
    public partial class LayMap : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                LoadChartData();
            }
        }


        private void LoadChartData()
        {
            string query;

            string strParam = "Water Temperature at NPDES Buoy";
            string header = "BUOY_F";
            string units = "deg F";
            string filename = "EDAS_GAS";

            //Chart1.Titles.Add("Title1");
            Chart1.Titles["Title1"].Text = strParam;
            Chart1.ChartAreas.Add("ChartAreas1");
            Chart1.ChartAreas["ChartAreas1"].AxisX.Title = "UTC Time (day)";
            Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor = System.Drawing.Color.Red;
            Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor = System.Drawing.Color.Gray;

            Chart1.ChartAreas["ChartAreas1"].AxisY.Title = header + " (" + units + ")";
            Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor = System.Drawing.Color.Blue;
            Chart1.ChartAreas["ChartAreas1"].AxisY.Minimum = 0;
            Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor = System.Drawing.Color.Gray;
            //Chart1.ChartAreas["ChartAreas1"].AxisY.Maximum = 200;


            query = " SELECT UTC,Case When " + header + " <=0 then NULL Else " + header + " End " + header;
            query += " FROM " + filename;
            query += " WHERE (" + header + "_Q=0 or " + header + "_Q=3)";
            query += " ORDER BY UTC";

            DataView dv = objDB.AddDataset(constr, query, "DataMap").Tables[0].DefaultView;

            Chart1.Series.Add(header);

            //Chart1.Series[header].Points.DataBindXY(dv, "UTC", dv, header);
            //Chart1.Series[header].Points.DataBind(dv,"UTC", header,"Tooltip=" + header + ",Label=" + header + "_Q");
            Chart1.Series[header].Points.DataBind(dv, "UTC", header, "Tooltip=" + header);
            Chart1.Series[header].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.FastLine;

            Chart1.DataBind();
        }
    }
}