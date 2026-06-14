using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.Xml.Serialization;
using System.Text;
using System.IO;
using System.Web.Security;
using System.Data;

namespace APCWeb.Classes
{
    public class ScenarioINPCreation
    {
        public string gUserName;
        public int gScenario;
        public DateTime gStartTime;
        public double gLoopDays;

        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;


        //Get data from Realtime (last day) or CSV file.
        public DataTable getCSVBuilder()
        {
            query = string.Format("SELECT * FROM ScenarioCSVMap where Scenario='{0}'", gScenario);
            DataTable dt = objDB.AddDataset(constr, query, "ScenarioCSVMap").Tables[0];
            string csvPath;
            try
            {
                if (dt.Rows.Count > 0)
                {
                    csvPath = HttpContext.Current.Server.MapPath(dt.Rows[0]["URLFilePath"].ToString());
                    DataTable dtExcel = CommonLib.GetDataTableFromCsv(csvPath, true);
                    var results = from myRow in dtExcel.AsEnumerable()
                                  select new
                                  {
                                      UTC = (dt.Rows[0]["UTC"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["UTC"].ToString()]),
                                      Gaston12Power = (dt.Rows[0]["Gaston12Power"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Gaston12Power"].ToString()]),
                                      Gaston12Flow = (dt.Rows[0]["Gaston12Flow"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Gaston12Flow"].ToString()]),
                                      Gaston34Power = (dt.Rows[0]["Gaston34Power"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Gaston34Power"].ToString()]),
                                      Gaston34Flow = (dt.Rows[0]["Gaston34Flow"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Gaston34Flow"].ToString()]),
                                      LayDamFlow = (dt.Rows[0]["LayDamFlow"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["LayDamFlow"].ToString()]),
                                      LoganFlow1 = (dt.Rows[0]["LoganFlow1"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["LoganFlow1"].ToString()]),
                                      LoganFlow2 = (dt.Rows[0]["LoganFlow2"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["LoganFlow2"].ToString()]),
                                      LoganFlow3 = (dt.Rows[0]["LoganFlow3"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["LoganFlow3"].ToString()])
                                  };
                    DataTable dtData = CommonLib.ConvertToDataTable(results);
                    return dtData;
                }
            }
            catch
            {
                return null;
            }
            return null;
        }

        //Get data from Realtime (last day) or CSV file.
        public DataTable getAser()
        {
            query = string.Format("SELECT * FROM ScenarioAtmospheric where UserName='{0}'", gUserName);
            DataTable dt = objDB.AddDataset(constr, query, "ScenarioAtmospheric").Tables[0];
            string csvPath;
            try
            {
                if (dt.Rows.Count > 0)
                {
                    if ((bool)dt.Rows[0]["IsRealtime"])
                    {
                        //get data of previous of the last realtime
                        query = "";
                        for (int i = 1; i <= gLoopDays; i++)
                        {
                            if (i == 1)
                            {
                                query = string.Format(@"SELECT DATEADD(Day,{0},UTC) UTC,patm,tdry,twet,rain,evap,solsr,cloud,InpOrder FROM inpAser
                                    WHERE CONVERT(VARCHAR(10),UTC,104)=CONVERT(VARCHAR(10),CAST('{1}' as Date),104)", i, gStartTime.AddDays(-1));
                            }
                            else
                            {
                                query = query + " UNION "
                                        + string.Format(@"SELECT DATEADD(Day,{0},UTC) UTC,patm,tdry,twet,rain,evap,solsr,cloud,InpOrder FROM inpAser
                                          WHERE CONVERT(VARCHAR(10),UTC,104)=CONVERT(VARCHAR(10),CAST('{1}' as Date),104)", i, gStartTime.AddDays(-1));
                            }
                        }
                        if (query != "")
                        {
                            return objDB.AddDataset(constr, query, "Aser_realtime").Tables[0];
                        }
                    }
                    else
                    {
                        csvPath = HttpContext.Current.Server.MapPath(dt.Rows[0]["URLFilePath"].ToString());
                        DataTable dtExcel = CommonLib.GetDataTableFromCsv(csvPath, true);
                        var results = from myRow in dtExcel.AsEnumerable()
                                      select new
                                      {
                                          UTC = (dt.Rows[0]["UTC"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["UTC"].ToString()]),
                                          Patm = (dt.Rows[0]["Patm"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Patm"].ToString()]),
                                          Tdry = (dt.Rows[0]["Tdry"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Tdry"].ToString()]),
                                          Twet = (dt.Rows[0]["Twet"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Twet"].ToString()]),
                                          Rain = (dt.Rows[0]["Rain"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Rain"].ToString()]),
                                          Evap = (dt.Rows[0]["Evap"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Evap"].ToString()]),
                                          Cloud = (dt.Rows[0]["Cloud"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Cloud"].ToString()]),
                                          Solsr = (dt.Rows[0]["Solsr"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Solsr"].ToString()]),
                                          InpOrder = "0"
                                      };
                        DataTable dtData = CommonLib.ConvertToDataTable(results);
                        return dtData;
                    }
                }
            }
            catch
            {
                return null;
            }
            return null;
        }

        //Get data from Realtime (last day) or CSV file.
        public DataTable getWser()
        {
            query = string.Format("SELECT * FROM ScenarioAtmospheric where UserName='{0}'", gUserName);
            DataTable dt = objDB.AddDataset(constr, query, "ScenarioAtmospheric").Tables[0];
            string csvPath;
            try
            {
                if (dt.Rows.Count > 0)
                {
                    if ((bool)dt.Rows[0]["IsRealtime"])
                    {
                        //get data of previous of the last day realtime
                        query = "";
                        for (int i = 1; i <= gLoopDays; i++)
                        {
                            if (i == 1)
                            {
                                query = string.Format(@"SELECT DATEADD(Day,{0},UTC) UTC,Winds,windd,InpOrder FROM inpWser
                                        WHERE CONVERT(VARCHAR(10),UTC,104)=CONVERT(VARCHAR(10),CAST('{1}' as Date),104)", i, gStartTime.AddDays(-1));
                            }
                            else
                            {
                                query = query + " UNION "
                                        + string.Format(@"SELECT DATEADD(Day,{0},UTC) UTC,Winds,windd,InpOrder FROM inpWser
                                        WHERE CONVERT(VARCHAR(10),UTC,104)=CONVERT(VARCHAR(10),CAST('{1}' as Date),104)", i, gStartTime.AddDays(-1));
                            }
                        }
                        if (query != "")
                        {
                            return objDB.AddDataset(constr, query, "Wser_realtime").Tables[0];
                        }
                    }
                    else
                    {
                        csvPath = HttpContext.Current.Server.MapPath(dt.Rows[0]["URLFilePath"].ToString());
                        DataTable dtExcel = CommonLib.GetDataTableFromCsv(csvPath, true);
                        var results = from myRow in dtExcel.AsEnumerable()
                                      select new
                                      {
                                          UTC = (dt.Rows[0]["UTC"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["UTC"].ToString()]),
                                          Winds = (dt.Rows[0]["Winds"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Winds"].ToString()]),
                                          Windd = (dt.Rows[0]["Windd"].ToString().ToLower() == "none" ? "" : myRow[dt.Rows[0]["Windd"].ToString()]),
                                          InpOrder = "0"
                                      };
                        DataTable dtData = CommonLib.ConvertToDataTable(results);
                        return dtData;
                    }
                }
            }
            catch
            {
                return null;
            }
            return null;
        }

        //1. Get data for only 2 params (Logan Martin, LayDam) from ScenarioBuilder
        //2. Q01-05: Get from realtime (last record)
        //3. Others = constant
        private DataTable getQser_Q1()
        {
            DataTable dtRet = new DataTable("Qser_Q1");
            DataRow dr;
            int ParamID;
            string Realfile = "";
            int InpOrder = 0;
            int SchemeListID = 0;
            DateTime currdate;
            DateTime enddate = gStartTime.AddDays(gLoopDays);
            DataTable dtList;
            Double flow = 0;

            try
            {

                DataColumn dc = new DataColumn("UTC", typeof(DateTime));
                dtRet.Columns.Add(dc);

                dc = new DataColumn("flow", typeof(Double));
                dtRet.Columns.Add(dc);

                dc = new DataColumn("Realfile", typeof(string));
                dtRet.Columns.Add(dc);

                dc = new DataColumn("InpOrder", typeof(int));
                dtRet.Columns.Add(dc);

                //1. Get data for only 2 params (Logan Martin, LayDam) from ScenarioBuilder
                string strParam = "(" + CommonLib.gParamID_LMFlow2.ToString() + "," + CommonLib.gParamID_LayDam + ")";
                query = string.Format(@"SELECT * from ScenarioData where Scenario={0} and Param in {1}", gScenario, strParam);
                DataTable dtParam = objDB.AddDataset(constr, query, "Param").Tables[0];

                for (int i = 0; i < dtParam.Rows.Count; i++)
                {
                    ParamID = (int)dtParam.Rows[i]["Param"];

                    if (ParamID == CommonLib.gParamID_LMFlow2)
                    {
                        Realfile = "D01-Logan Martin";
                        InpOrder = 1;
                    }
                    else if (ParamID == CommonLib.gParamID_LayDam)
                    {
                        Realfile = "D02-Lay Dam";
                        InpOrder = 3;
                    }

                    currdate = gStartTime;
                    while (currdate <= enddate)
                    {
                        //weekend
                        if (currdate.DayOfWeek == DayOfWeek.Sunday || currdate.DayOfWeek == DayOfWeek.Saturday)
                        {
                            SchemeListID = int.Parse(dtParam.Rows[i]["Weekend"].ToString());
                        }
                        //weekday
                        else
                        {
                            SchemeListID = int.Parse(dtParam.Rows[i]["Weekday"].ToString());
                        }

                        if (SchemeListID != 0)
                        {
                            query = string.Format(@"SELECT t1.Start,t1.Value FROM SchemeData t1 WHERE Scheme={0}
                                                UNION
                                                SELECT t2.Stop,t2.Value + t2.Duration * t2.RampRate FROM SchemeData t2 WHERE Scheme={0}
                                                ORDER BY Start", SchemeListID);
                            dtList = objDB.AddDataset(constr, query, "SchemeData").Tables[0];

                            for (int j = 0; j < dtList.Rows.Count; j++)
                            {
                                dr = dtRet.NewRow();
                                dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " " + DateTime.Parse(dtList.Rows[j]["Start"].ToString()).ToString("HH:mm:ss")); ;
                                dr["flow"] = dtList.Rows[j]["Value"];
                                dr["Realfile"] = Realfile;
                                dr["InpOrder"] = InpOrder;
                                dtRet.Rows.Add(dr);
                            }
                        }

                        currdate = currdate.AddDays(1);
                    }
                }

                //2. Get data for others
                currdate = gStartTime;

                //2.1 Logan Seepage 2 records
                Realfile = "Logan Seepage";
                InpOrder = 2;
                dr = dtRet.NewRow();
                dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                dr["flow"] = 0;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);
                dr = dtRet.NewRow();

                dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                dr["flow"] = 0;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);

                //2.2 Gaston Intake 2 records
                Realfile = "Gaston Intake";
                InpOrder = 4;
                dr = dtRet.NewRow();
                dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                dr["flow"] = 0;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);
                dr = dtRet.NewRow();

                dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                dr["flow"] = 0;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);


                //2.3 Gaston Units 1+2 2 records
                Realfile = "Gaston Units 1+2";
                InpOrder = 5;
                dr = dtRet.NewRow();
                dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                dr["flow"] = 0;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);
                dr = dtRet.NewRow();

                dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                dr["flow"] = 0;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);

                //2.4 Gaston Units 3+4 2 records
                Realfile = "Gaston Units 3+4";
                InpOrder = 6;
                dr = dtRet.NewRow();
                dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                dr["flow"] = 0;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);
                dr = dtRet.NewRow();

                dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                dr["flow"] = 0;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);

                //Q1-Q3
                query = @"SELECT UTC,VINCENT_CMS
                            FROM VINCENT_Q
                            WHERE UTC=(select MAX(UTC) from VINCENT_Q)";
                dtList = objDB.AddDataset(constr, query, "VINCENT_CMS").Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    flow = (Double)dtList.Rows[0]["VINCENT_CMS"];

                    //2.5 Q01-Kelly Creek 2 records
                    Realfile = "Q01-Kelly Creek";
                    InpOrder = 7;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q01 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q01 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);


                    //2.6 Q02-Spring Creek 2 records
                    Realfile = "Q02-Spring Creek";
                    InpOrder = 8;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q02 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q02 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);


                    //2.7 Q03-Flipper Creek Creek 2 records
                    Realfile = "Q03-Flipper Creek";
                    InpOrder = 9;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q03 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q03 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                }

                //Q4-Q5
                query = @"SELECT UTC,ALPINE_CMS
                            FROM ALPINE_Q
                            WHERE UTC=(select MAX(ALPINE_CMS) from ALPINE_Q)";
                dtList = objDB.AddDataset(constr, query, "VINCENT_CMS").Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    flow = (Double)dtList.Rows[0]["ALPINE_CMS"];

                    //2.5 Q04-Talladega 2 records
                    Realfile = "Q04-Talladega";
                    InpOrder = 10;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q04 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q04 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);


                    //2.6 Q02-Spring Creek 2 records
                    Realfile = "Q05-Tallaseehatchee";
                    InpOrder = 11;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q05 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q05 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                }

                return dtRet;
            }
            catch
            {
                dtRet = null;
            }
            return null;
        }

        //1. Q06-20: Get from realtime (last record)
        //2. Others = constant
        private DataTable getQser_Q2()
        {
            DataTable dtRet = new DataTable("Qser_Q2");
            DataRow dr;
            string Realfile = "";
            int InpOrder = 0;
            DateTime currdate;
            DateTime enddate = gStartTime.AddDays(gLoopDays);
            DataTable dtList;
            Double flow = 0;

            try
            {
                DataColumn dc = new DataColumn("UTC", typeof(DateTime));
                dtRet.Columns.Add(dc);

                dc = new DataColumn("flow", typeof(Double));
                dtRet.Columns.Add(dc);

                dc = new DataColumn("Realfile", typeof(string));
                dtRet.Columns.Add(dc);

                dc = new DataColumn("InpOrder", typeof(int));
                dtRet.Columns.Add(dc);

                currdate = gStartTime;
                //Q6-Q20
                query = @"SELECT UTC,VINCENT_CMS
                            FROM VINCENT_Q
                            WHERE UTC=(select MAX(UTC) from VINCENT_Q)";
                dtList = objDB.AddDataset(constr, query, "VINCENT_CMS").Tables[0];
                if (dtList.Rows.Count > 0)
                {
                    flow = (Double)dtList.Rows[0]["VINCENT_CMS"];

                    // Q06-Deer Lick
                    Realfile = "Q06-Deer Lick";
                    InpOrder = 12;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q06 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q01 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q07-Kahatchee Creek
                    Realfile = "Q07-Kahatchee Creek";
                    InpOrder = 13;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q07 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q01 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q08-Yellowleaf Creek
                    Realfile = "Q08-Yellowleaf Creek";
                    InpOrder = 14;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q08 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q01 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q09-Bulley Cree
                    Realfile = "Q09-Bulley Cree";
                    InpOrder = 15;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q09 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q01 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q10-Hay Spring Branch
                    Realfile = "Q10-Hay Spring Branch";
                    InpOrder = 16;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q10 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q01 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q11-Beeswax Creek
                    Realfile = "Q11-Beeswax Creek";
                    InpOrder = 17;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q11 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q01 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q12-Flat Branch
                    Realfile = "Q11-Beeswax Creek";
                    InpOrder = 18;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q12 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q12 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q13-Flat Branch
                    Realfile = "Q13-Cedar Creek";
                    InpOrder = 19;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q13 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q13 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q14-Flat Branch
                    Realfile = "Q14-Sulphur Branch";
                    InpOrder = 20;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q14 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q14 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q15-Peckerwood Creek
                    Realfile = "Q15-Peckerwood Creek";
                    InpOrder = 21;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q15 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q15 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q16-Spring Creek (or Reid Creek)
                    Realfile = "Q16-Spring Creek (or Reid Creek)";
                    InpOrder = 22;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q16 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q16 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q17-Slaughter Creek
                    Realfile = "Q17-Slaughter Creek";
                    InpOrder = 23;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q17 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q17 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q18-Waxahatchee Creek
                    Realfile = "Q18-Waxahatchee Creek";
                    InpOrder = 24;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q18 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q18 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q19-Sawmill Branch
                    Realfile = "Q19-Sawmill Branch";
                    InpOrder = 25;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q19 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q19 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);

                    // Q20-Paint Creek
                    Realfile = "Q20-Paint Creek";
                    InpOrder = 26;
                    dr = dtRet.NewRow();
                    dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["flow"] = CommonLib.gRatio_Q20 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                    dr = dtRet.NewRow();

                    dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["flow"] = CommonLib.gRatio_Q20 * flow;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtRet.Rows.Add(dr);
                }

                // Ash Pond Out
                Realfile = "Ash Pond Out";
                InpOrder = 27;
                flow = -0.1150;
                dr = dtRet.NewRow();
                dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                dr["flow"] = flow;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);
                dr = dtRet.NewRow();

                dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                dr["flow"] = flow;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);

                // Ash Pond In
                Realfile = "Ash Pond In";
                InpOrder = 28;
                flow = 0.1150;
                dr = dtRet.NewRow();
                dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd") + " 00:00:00");
                dr["flow"] = flow;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);
                dr = dtRet.NewRow();

                dr["UTC"] = DateTime.Parse(enddate.ToString("yyyy-MM-dd") + " 23:59:59");
                dr["flow"] = flow;
                dr["Realfile"] = Realfile;
                dr["InpOrder"] = InpOrder;
                dtRet.Rows.Add(dr);

                return dtRet;
            }
            catch
            {
                dtRet = null;
            }
            return null;
        }

        public void getQser(ref DataTable dtQser_Q1, ref DataTable dtQser_Q2)
        {
            //I. inpQser_Q1
            dtQser_Q1 = getQser_Q1();

            //2. inpQser_Q2
            dtQser_Q2 = getQser_Q2();
        }

        //1. Get data for only 3 params (Logan Martin, Logan Seepage, Ashpond) from csv file
        //2. Vicent: Get from RealTime (last day)
        //3. Others = constant
        public DataTable getTser()
        {
            query = string.Format("SELECT * FROM ScenarioTemperature where UserName='{0}'", gUserName);
            DataTable dt = objDB.AddDataset(constr, query, "ScenarioTemperature").Tables[0];
            string Realfile;
            double temp;
            int InpOrder;

            string csvPath;
            try
            {
                if (dt.Rows.Count > 0)
                {
                    csvPath = HttpContext.Current.Server.MapPath(dt.Rows[0]["URLFilePath"].ToString());
                    CSVReader reader = new CSVReader(csvPath);

                    //get the header
                    string[] headers = reader.GetCSVLine();

                    //get colMapping
                    int cUTC = -1;
                    int cEBWEIRA_C = -1;
                    int cLMUNIT2A = -1;
                    int cGASASHDISA = -1;

                    for (int i = 0; i < headers.Length; i++)
                    {
                        if (headers[i].ToLower() == dt.Rows[0]["UTC"].ToString().ToLower())
                        {
                            cUTC = i;
                        }
                        if (headers[i].ToLower() == dt.Rows[0]["EBWEIRA_C"].ToString().ToLower())
                        {
                            cEBWEIRA_C = i;
                        }
                        if (headers[i].ToLower() == dt.Rows[0]["LMUNIT2A"].ToString().ToLower())
                        {
                            cLMUNIT2A = i;
                        }
                        if (headers[i].ToLower() == dt.Rows[0]["GASASHDISA"].ToString().ToLower())
                        {
                            cGASASHDISA = i;
                        }
                    }

                    DataTable dtData = new DataTable("Tser");

                    DataColumn dc = new DataColumn("UTC", typeof(DateTime));
                    dtData.Columns.Add(dc);

                    dc = new DataColumn("temp", typeof(Double));
                    dtData.Columns.Add(dc);

                    dc = new DataColumn("Realfile", typeof(string));
                    dtData.Columns.Add(dc);

                    dc = new DataColumn("InpOrder", typeof(int));
                    dtData.Columns.Add(dc);

                    if (cUTC == -1 || cEBWEIRA_C == -1 || cLMUNIT2A == -1 || cGASASHDISA == -1) return null;

                    //get data
                    string[] csvdata;
                    DataRow dr;

                    //fill data
                    while ((csvdata = reader.GetCSVLine()) != null)
                    {
                        try
                        {
                            //Logan Martin
                            dr = dtData.NewRow();
                            dr["UTC"] = csvdata[cUTC];
                            dr["temp"] = csvdata[cLMUNIT2A];
                            dr["Realfile"] = "Logan Martin";
                            dr["InpOrder"] = 1;
                            dtData.Rows.Add(dr);

                            //Logan Seepage
                            dr = dtData.NewRow();
                            dr["UTC"] = csvdata[cUTC];
                            dr["temp"] = csvdata[cEBWEIRA_C];
                            dr["Realfile"] = "Logan Seepage";
                            dr["InpOrder"] = 2;
                            dtData.Rows.Add(dr);

                            //Ash Pond
                            dr = dtData.NewRow();
                            dr["UTC"] = csvdata[cUTC];
                            dr["temp"] = csvdata[cGASASHDISA];
                            dr["Realfile"] = "Ash Pond";
                            dr["InpOrder"] = 7;
                            dtData.Rows.Add(dr);
                        }
                        catch
                        { }
                    }

                    //Vincent; base on the last day of realtime and loops
                    query = "";
                    for (int i = 1; i <= gLoopDays; i++)
                    {
                        if (i == 1)
                        {
                            query = string.Format(@"SELECT DATEADD(Day,{0},t1.UTC) UTC,(t1.VINCENT_C + t2.WEST_C) / 2 temp FROM VINCENT_T t1, WEST_T t2
                                    WHERE CONVERT(VARCHAR(10),t1.UTC,104)=CONVERT(VARCHAR(10),CAST('{1}' as Date),104)", i, gStartTime.AddDays(-1));

                        }
                        else
                        {
                            query = query + " UNION "
                                    + string.Format(@"SELECT DATEADD(Day,{0},t1.UTC) UTC,(t1.VINCENT_C + t2.WEST_C) / 2 temp FROM VINCENT_T t1, WEST_T t2
                                    WHERE CONVERT(VARCHAR(10),t1.UTC,104)=CONVERT(VARCHAR(10),CAST('{1}' as Date),104)", i, gStartTime.AddDays(-1));
                        }
                    }

                    if (query != "")
                    {
                        DataTable dtVincent = objDB.AddDataset(constr, query, "Vincent").Tables[0];

                        for (int j = 0; j < dtVincent.Rows.Count; j++)
                        {
                            dr = dtData.NewRow();
                            dr["UTC"] = dtVincent.Rows[j]["UTC"];
                            dr["temp"] = dtVincent.Rows[j]["temp"];
                            dr["Realfile"] = "Vincent";
                            dr["InpOrder"] = 5;
                            dtData.Rows.Add(dr);
                        }
                    }

                    //Lay Dam ?

                    //Gaston Intake ?

                    // Gaston Units 1+2
                    Realfile = "Gaston Units 1+2";
                    InpOrder = 3;
                    temp = 25.0000;
                    dr = dtData.NewRow();
                    dr["UTC"] = DateTime.Parse(gStartTime.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["temp"] = temp;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtData.Rows.Add(dr);
                    dr = dtData.NewRow();

                    dr["UTC"] = DateTime.Parse(gStartTime.AddDays(gLoopDays).ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["temp"] = temp;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtData.Rows.Add(dr);

                    // Gaston Units 3+4
                    Realfile = "Gaston Units 3+4";
                    InpOrder = 4;
                    temp = 25.0000;
                    dr = dtData.NewRow();
                    dr["UTC"] = DateTime.Parse(gStartTime.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["temp"] = temp;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtData.Rows.Add(dr);
                    dr = dtData.NewRow();

                    dr["UTC"] = DateTime.Parse(gStartTime.AddDays(gLoopDays).ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["temp"] = temp;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtData.Rows.Add(dr);

                    // westover
                    Realfile = "westover";
                    InpOrder = 6;
                    temp = 25.0000;
                    dr = dtData.NewRow();
                    dr["UTC"] = DateTime.Parse(gStartTime.ToString("yyyy-MM-dd") + " 00:00:00");
                    dr["temp"] = temp;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtData.Rows.Add(dr);
                    dr = dtData.NewRow();

                    dr["UTC"] = DateTime.Parse(gStartTime.AddDays(gLoopDays).ToString("yyyy-MM-dd") + " 23:59:59");
                    dr["temp"] = temp;
                    dr["Realfile"] = Realfile;
                    dr["InpOrder"] = InpOrder;
                    dtData.Rows.Add(dr);


                    return dtData;
                }
            }
            catch
            {
                return null;
            }
            return null;
        }

        //Get data gas12,gas34 get from scenario builder
        public DataTable getQwrs()
        {
            DataTable dtData = new DataTable("Qwrs");

            try
            {
                DataColumn dc = new DataColumn("UTC", typeof(DateTime));
                dtData.Columns.Add(dc);

                dc = new DataColumn("FLOW", typeof(Double));
                dtData.Columns.Add(dc);

                dc = new DataColumn("SAL", typeof(Double));
                dtData.Columns.Add(dc);

                dc = new DataColumn("TEM", typeof(Double));
                dtData.Columns.Add(dc);

                dc = new DataColumn("DYE", typeof(Double));
                dtData.Columns.Add(dc);

                dc = new DataColumn("GAS", typeof(Double));
                dtData.Columns.Add(dc);

                dc = new DataColumn("Realfile", typeof(string));
                dtData.Columns.Add(dc);

                dc = new DataColumn("InpOrder", typeof(int));
                dtData.Columns.Add(dc);

                //1. Get data for only 2 params (Gaston12Flow, Gaston12Power) from ScenarioBuilder
                getQwrs_AddRow(ref dtData, true);

                //2. Get data for only 2 params (Gaston34Flow, Gaston34Power) from ScenarioBuilder
                getQwrs_AddRow(ref dtData, false);

                return dtData;
            }
            catch
            {
                return null;
            }
        }

        private void getQwrs_AddRow(ref DataTable dtData, bool isGas12)
        {
            int ParamID = 0;
            int ParamFlow_Weekday = 0;
            int ParamFlow_Weekend = 0;
            int ParamPower_Weekday = 0;
            int ParamPower_Weekend = 0;
            double factor1 = 0;
            double factor2 = 0;
            string Realfile = "";
            string strParam = "";

            DateTime currdate;
            DataTable dtFlow;
            DataTable dtPower;
            DataRow dr;
            try
            {
                if (isGas12)
                {
                    strParam = "(" + CommonLib.gParamID_Gaston12Flow.ToString() + "," + CommonLib.gParamID_Gaston12Power.ToString() + ")";
                    factor1 = 0.03;
                    factor2 = 0.004 * 22.8245;
                    Realfile = "Gas12";
                }
                else
                {
                    strParam = "(" + CommonLib.gParamID_Gaston34Flow.ToString() + "," + CommonLib.gParamID_Gaston34Power.ToString() + ")";
                    factor1 = 0.026;
                    factor2 = 0.022 * 22.8245;
                    Realfile = "Gas34";
                }

                query = string.Format(@"SELECT * from ScenarioData where Scenario={0} and Param in {1}", gScenario, strParam);
                DataTable dtParam = objDB.AddDataset(constr, query, "Param").Tables[0];

                for (int i = 0; i < dtParam.Rows.Count; i++)
                {
                    ParamID = (int)dtParam.Rows[i]["Param"];

                    if (isGas12)
                    {
                        if (ParamID == CommonLib.gParamID_Gaston12Flow)
                        {
                            ParamFlow_Weekday = int.Parse(dtParam.Rows[i]["Weekday"].ToString());
                            ParamFlow_Weekend = int.Parse(dtParam.Rows[i]["Weekend"].ToString());
                        }
                        else if (ParamID == CommonLib.gParamID_Gaston12Power)
                        {

                            ParamPower_Weekday = int.Parse(dtParam.Rows[i]["Weekday"].ToString());
                            ParamPower_Weekend = int.Parse(dtParam.Rows[i]["Weekend"].ToString());
                        }
                    }
                    else
                    {
                        if (ParamID == CommonLib.gParamID_Gaston34Flow)
                        {
                            ParamFlow_Weekday = int.Parse(dtParam.Rows[i]["Weekday"].ToString());
                            ParamFlow_Weekend = int.Parse(dtParam.Rows[i]["Weekend"].ToString());
                        }
                        else if (ParamID == CommonLib.gParamID_Gaston34Power)
                        {

                            ParamPower_Weekday = int.Parse(dtParam.Rows[i]["Weekday"].ToString());
                            ParamPower_Weekend = int.Parse(dtParam.Rows[i]["Weekend"].ToString());
                        }
                    }
                }

                if (ParamFlow_Weekday == 0 || ParamFlow_Weekend == 0 || ParamPower_Weekday == 0 || ParamPower_Weekend == 0) return;

                currdate = gStartTime;
                while (currdate <= gStartTime.AddDays(gLoopDays))
                {
                    //weekend
                    if (currdate.DayOfWeek == DayOfWeek.Sunday || currdate.DayOfWeek == DayOfWeek.Saturday)
                    {
                        query = string.Format(@"SELECT [Begin],[End], 0.028316847 * Value Value,0.028316847 * (Value+Duration*RampRate) ValueEnd
                                                FROM SchemeData t1 WHERE Scheme={0}", ParamFlow_Weekend);
                        dtFlow = objDB.AddDataset(constr, query, "ParamFlow_Weekend").Tables[0];

                        query = string.Format(@"SELECT [Begin],[End],Value,Value+Duration*RampRate ValueEnd
                                                FROM SchemeData t1 WHERE Scheme={0}", ParamPower_Weekend);
                        dtPower = objDB.AddDataset(constr, query, "ParamPower_Weekday").Tables[0];
                    }
                    //weekday
                    else
                    {
                        query = string.Format(@"SELECT [Begin],[End], 0.028316847 * Value Value,0.028316847 * (Value+Duration*RampRate) ValueEnd
                                                FROM SchemeData t1 WHERE Scheme={0}", ParamFlow_Weekday);
                        dtFlow = objDB.AddDataset(constr, query, "ParamFlow_Weekend").Tables[0];

                        query = string.Format(@"SELECT [Begin],[End],Value,Value+Duration*RampRate ValueEnd
                                                FROM SchemeData t1 WHERE Scheme={0}", ParamPower_Weekday);
                        dtPower = objDB.AddDataset(constr, query, "ParamPower_Weekday").Tables[0];
                    }

                    List<double> lstFlow = getQwrs_Interpolate(dtFlow);
                    List<double> lstPower = getQwrs_Interpolate(dtPower);

                    for (int j = 0; j < lstFlow.Count; j++)
                    {
                        try
                        {
                            dr = dtData.NewRow();
                            dr["UTC"] = DateTime.Parse(currdate.ToString("yyyy-MM-dd")).AddMinutes(j);
                            dr["FLOW"] = lstFlow[j];
                            dr["SAL"] = 0;
                            dr["TEM"] = factor1 * lstPower[j] - factor2 * lstFlow[j];
                            dr["DYE"] = 1;
                            dr["GAS"] = 0;
                            dr["Realfile"] = Realfile;
                            dr["InpOrder"] = 1;
                            dtData.Rows.Add(dr);
                        }
                        catch
                        {

                        }
                    }
                    currdate = currdate.AddDays(1);
                }
            }
            catch
            {

            }
        }

        //SELECT [Start],[Stop],[Begin],[End],Value,Value+Duration*RampRate ValueEnd
        //FROM SchemeData t1 WHERE Scheme=2
        private List<double> getQwrs_Interpolate(DataTable dt)
        {
            double[] interpolated = new double[24 * 60];
            double beginVal = 0;
            double endVal = 0;
            int endTime;
            int beginTime;
            int currTime;
            int k = 0;
            double currVal;
            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    beginTime = int.Parse(dt.Rows[i]["Begin"].ToString());
                    endTime = int.Parse(dt.Rows[i]["End"].ToString());
                    beginVal = double.Parse(dt.Rows[i]["Value"].ToString());
                    endVal = double.Parse(dt.Rows[i]["ValueEnd"].ToString());
                    currTime = beginTime;
                    while (currTime < endTime)
                    {
                        currVal = beginVal + (endVal - beginVal) * (currTime - beginTime) / (endTime - beginTime);
                        interpolated[k] = currVal;
                        currTime++;
                        k++;
                    }
                }
                return interpolated.ToList();
            }
            catch
            {
                return null;
            }
        }
    }
}