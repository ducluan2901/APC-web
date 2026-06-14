using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.DataVisualization.Charting;
using System.Data;
using System.Drawing;
using APCWeb.Classes;

namespace APCWeb
{
    public partial class TestPage : System.Web.UI.Page
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string oldstate = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //LoadChartData(true);
                //BindChartType(ddlSeriesChartType);
                //BindMarker(ddlMarkerStyle);
                //Chart2Setting();
                Print2Screen();
            }
        }


        private void Print2Screen()
        {
            DateTime from = DateTime.Parse("2013/01/01");
            DateTime to = DateTime.Parse("2014/01/01");
            DateTime curr;
            curr = from;
            string strRet = strRet = string.Format("UTC,       CST,        DCT");
            strRet = strRet + "<br />";
            while (curr<to)
            {
               
                strRet = strRet + string.Format("{0},       {1},        {2}", curr.ToString(), CommonLib.ToUTC(curr, CommonLib.TypeDate.CST).ToString(), CommonLib.ToUTC(curr, CommonLib.TypeDate.DST).ToString());

                if ((curr.Month == 3 && curr.DayOfWeek == DayOfWeek.Sunday) || (curr.Month == 11 && curr.DayOfWeek == DayOfWeek.Sunday))
                {
                    strRet = strRet + "    ---> Sunday";
                }

                strRet = strRet + "<br />";

                curr = curr.AddDays(1);
            }

            lblResult.Text = strRet;
        }

        //
        private void LoadChartData(bool defaultvalue)
        {
            string scenario;
            //bool status;
            string query;

            Chart1.Titles["Title1"].Text = "chart title";
            //Chart1.ChartAreas.Clear();
            //Chart1.ChartAreas.Add("ChartAreas1");
            if (defaultvalue)
            {
                Chart1.ChartAreas["ChartAreas1"].AxisX.Title = "Axis X";
                Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor = System.Drawing.Color.Red;
                Chart1.ChartAreas["ChartAreas1"].AxisX.LineColor = System.Drawing.Color.Black;
                Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor = System.Drawing.Color.Gray;

                Chart1.ChartAreas["ChartAreas1"].AxisY.Title = "Axis Y";
                Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor = System.Drawing.Color.Blue;
                Chart1.ChartAreas["ChartAreas1"].AxisY.LineColor = System.Drawing.Color.Black;
                Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor = System.Drawing.Color.Gray;
            }
            else
            {
                //Axis X
                Chart1.ChartAreas["ChartAreas1"].AxisX.Title = txtAxisX_Title.Text;
                Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor = System.Drawing.ColorTranslator.FromHtml("#" + txtAxisX_TitleForeColor.Text);
                Chart1.ChartAreas["ChartAreas1"].AxisX.LineColor = System.Drawing.ColorTranslator.FromHtml("#" + txtAxisX_LineColor.Text);
                Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#" + txtAxisX_GridLineColor.Text);


                //Axis Y
                Chart1.ChartAreas["ChartAreas1"].AxisY.Title = txtAxisY_Title.Text;
                Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor = System.Drawing.ColorTranslator.FromHtml("#" + txtAxisY_TitleForeColor.Text);
                Chart1.ChartAreas["ChartAreas1"].AxisY.LineColor = System.Drawing.ColorTranslator.FromHtml("#" + txtAxisY_LineColor.Text);
                Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor = System.Drawing.ColorTranslator.FromHtml("#" + txtAxisY_GridLineColor.Text);

            }

            query = @"select distinct scenario 
                        FROM [APC].[dbo].[Scenario_Value]
                        where Scenario<>0";
            DataTable table = objDB.AddDataset(constr, query, "DataMap").Tables[0];

            Chart1.Series.Clear();
            for (int i = 0; i < table.Rows.Count; i++)
            {
                scenario = "scenario" + table.Rows[i][0];
                Chart1.Series.Add(scenario);

                query = @"select UTC,Value from [APC].[dbo].[Scenario_Value]
                        where  Scenario=" + table.Rows[i][0];
                query += " order by UTC";
                DataView dv = objDB.AddDataset(constr, query, "DataMap").Tables[0].DefaultView;
                Chart1.Series[scenario].Points.DataBind(dv, "UTC", "Value", "Tooltip=" + "Value");

                if (defaultvalue)
                {
                    Chart1.Series[scenario].ChartType = System.Web.UI.DataVisualization.Charting.SeriesChartType.StepLine;
                    Chart1.Series[scenario].BorderWidth = 2;
                    Chart1.Series[scenario].MarkerStyle = System.Web.UI.DataVisualization.Charting.MarkerStyle.Circle;
                    Chart1.Series[scenario].MarkerSize = 2;
                }
                else
                {
                    Chart1.Series[i].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlSeriesChartType.SelectedItem.Text);
                    Chart1.Series[0].BorderWidth = int.Parse(txtSeriesBorderWidth.Text);

                    Chart1.Series[i].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlSeriesChartType.SelectedItem.Text);
                    Chart1.Series[0].MarkerSize = int.Parse(txtSeriesMarkerSize.Text);
                }
            }
            Chart1.DataBind();
        }

        private void Chart2Setting()
        { 
            //Axis X
            txtAxisX_Title.Text = Chart1.ChartAreas["ChartAreas1"].AxisX.Title;
            txtAxisX_TitleForeColor.Text = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor);
            txtAxisX_LineColor.Text = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisX.LineColor);
            txtAxisX_GridLineColor.Text = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor); 
  
            //Axis Y
            txtAxisY_Title.Text = Chart1.ChartAreas["ChartAreas1"].AxisY.Title;
            txtAxisY_TitleForeColor.Text = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor);
            txtAxisY_LineColor.Text = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisY.LineColor);
            txtAxisY_GridLineColor.Text = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor); 

            //Other
            if (Chart1.Series.Count > 0)
            {
                ddlSeriesChartType.SelectedValue = Chart1.Series[0].ChartType.ToString();
                txtSeriesBorderWidth.Text = Chart1.Series[0].BorderWidth.ToString();
                
                ddlMarkerStyle.SelectedValue = Chart1.Series[0].MarkerStyle.ToString();
                txtSeriesMarkerSize.Text = Chart1.Series[0].MarkerSize.ToString();
            }
        }

        private void Setting2Chart()
        {
            //Axis X
            Chart1.ChartAreas["ChartAreas1"].AxisX.Title=txtAxisX_Title.Text ;
            Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor =  System.Drawing.ColorTranslator.FromHtml("#"+ txtAxisX_TitleForeColor.Text); 
            Chart1.ChartAreas["ChartAreas1"].AxisX.LineColor=  System.Drawing.ColorTranslator.FromHtml("#"+ txtAxisX_LineColor.Text);
            Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor= System.Drawing.ColorTranslator.FromHtml("#"+ txtAxisX_GridLineColor.Text); 
          

            //Axis Y
            Chart1.ChartAreas["ChartAreas1"].AxisY.Title=txtAxisY_Title.Text;
            Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor=System.Drawing.ColorTranslator.FromHtml("#"+ txtAxisY_TitleForeColor.Text); 
            Chart1.ChartAreas["ChartAreas1"].AxisY.LineColor=System.Drawing.ColorTranslator.FromHtml("#"+ txtAxisY_LineColor.Text);  
            Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor=System.Drawing.ColorTranslator.FromHtml("#"+ txtAxisY_GridLineColor.Text);

            

            //Other
            for (int i = 0; i < Chart1.Series.Count; i++)
            {
                Chart1.Series[i].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlSeriesChartType.SelectedItem.Text);
                Chart1.Series[0].BorderWidth = int.Parse(txtSeriesBorderWidth.Text);

                Chart1.Series[i].ChartType = (SeriesChartType)Enum.Parse(typeof(SeriesChartType), ddlSeriesChartType.SelectedItem.Text);
                Chart1.Series[0].MarkerSize = int.Parse(txtSeriesMarkerSize.Text);
            }
        }

        private void BindChartType(DropDownList ddl)
        {
            // Fill list of chart types 
            ddl.Items.Clear();
            foreach (string name in Enum.GetNames(typeof(SeriesChartType)))
            {
                ddl.Items.Add(name);
            } 
        }

        private void BindMarker(DropDownList ddl)
        {
            // Fill list of chart types 
            ddl.Items.Clear();
            foreach (string name in Enum.GetNames(typeof(MarkerStyle)))
            {
                ddl.Items.Add(name);
            } 
        }

        protected void btnAccept_Click(object sender, ImageClickEventArgs e)
        {
            Setting2Chart();
            LoadChartData(false);
        }

        private void SaveConfiguration2DB()
        {
            try
            {
                ChartSetting setting = new Classes.ChartSetting();
                //Axis X
                setting.AxisX.Title = Chart1.ChartAreas["ChartAreas1"].AxisX.Title;
                setting.AxisX.TitleForeColor = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisX.TitleForeColor);
                setting.AxisX.LineColor = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisX.LineColor);
                setting.AxisX.MajorGrid.LineColor = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisX.MajorGrid.LineColor);

                //Axis Y
                setting.AxisY.Title = Chart1.ChartAreas["ChartAreas1"].AxisY.Title;
                setting.AxisY.TitleForeColor = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisY.TitleForeColor);
                setting.AxisY.LineColor = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisY.LineColor);
                setting.AxisY.MajorGrid.LineColor = APCWeb.Classes.ColorTranslator.ColorToHexString(Chart1.ChartAreas["ChartAreas1"].AxisY.MajorGrid.LineColor);

                //Other
                setting.Series.ChartType = Chart1.Series[0].ChartType.ToString();
                setting.Series.BorderWidth = int.Parse(Chart1.Series[0].BorderWidth.ToString()); 
                setting.Series.MarkerStyle = Chart1.Series[0].MarkerStyle.ToString();
                setting.Series.MarkerSize = int.Parse(Chart1.Series[0].BorderWidth.ToString());

                string username = User.Identity.Name;
                string strsetting = CommonLib.Serialize(setting);
                string query = @"Delete from ChartSettings where UserName='" + username + "' and FeatureName='" + CommonLib.APCFeature.SimulationScenario + "'";
                objDB.DeleteByString(constr, query);

                query = @"Insert into ChartSettings(UserName,FeatureName,ChartSetting) Values('" + username + "','" + CommonLib.APCFeature.SimulationScenario + "','" + strsetting + "')";
                objDB.DeleteByString(constr, query);
            }
            catch
            {


            }
        }

        private void LoadDB2Configuration()
        {
            string strChartSetting = "";
            string username = User.Identity.Name;
            string query = @"Select ChartSetting from ChartSettings where UserName='" + username + "' and FeatureName='" + CommonLib.APCFeature.SimulationScenario + "'";
            DataSet ds = objDB.AddDataset(constr, query, "chartsetting");
            if (ds.Tables[0].Rows.Count > 0)
            {
                //1. Load configuration from db to configuration controls
                strChartSetting = ds.Tables[0].Rows[0][0].ToString();
                ChartSetting setting = new Classes.ChartSetting();
                setting = CommonLib.Deserialize<ChartSetting>(strChartSetting);

                //Axis X
                txtAxisX_Title.Text = setting.AxisX.Title;
                txtAxisX_TitleForeColor.Text = setting.AxisX.TitleForeColor;
                txtAxisX_LineColor.Text = setting.AxisX.LineColor;
                txtAxisX_GridLineColor.Text = setting.AxisX.MajorGrid.LineColor;

                //Axis Y
                txtAxisY_Title.Text = setting.AxisY.Title;
                txtAxisY_TitleForeColor.Text = setting.AxisY.TitleForeColor;
                txtAxisY_LineColor.Text = setting.AxisY.LineColor;
                txtAxisY_GridLineColor.Text = setting.AxisY.MajorGrid.LineColor;

                //Other
                if (Chart1.Series.Count > 0)
                {
                    ddlSeriesChartType.SelectedValue = setting.Series.ChartType;
                    txtSeriesBorderWidth.Text = setting.Series.BorderWidth.ToString();

                    ddlMarkerStyle.SelectedValue = setting.Series.MarkerStyle;
                    txtSeriesMarkerSize.Text = setting.Series.MarkerSize.ToString();
                }

                //2. Load Configuration controls to chart
                Setting2Chart();
            }
        }

    }
}