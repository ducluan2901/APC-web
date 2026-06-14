using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;

namespace APCWeb.Classes
{
    public class DBClass
    {
        string constr = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
        DSI.DataAccess.SQLServer.DSIDataAccessSQLServer objDB = new DSI.DataAccess.SQLServer.DSIDataAccessSQLServer();
        string query;

        public void getScenarioTime(string UserLogin,ref DateTime startTime, ref double days)
        {
            try
            {
                query = String.Format(@"Select * from ScenarioStartTime Where UserName='{0}'", UserLogin);
                DataTable dtExist = objDB.AddDataset(constr, query, "Exist").Tables[0];
                if (dtExist.Rows.Count > 0) 
                {
                    startTime = DateTime.Parse(dtExist.Rows[0]["StartTime"].ToString());
                    days = double.Parse(dtExist.Rows[0]["Duration"].ToString());
                }
                else //get from Realtime, defaut days=7
                {
                    query = @"SELECT MIN(MaxUTC)
                                    FROM
                                    (
                                    select MAX(UTC) MaxUTC,'GASMET' RealtimeSite from GASMET
                                    union
                                    select MAX(UTC),'VINCENT' site from VINCENT_T
                                    union
                                    select MAX(UTC),'WEST' site from WEST_T
                                    union
                                    select MAX(UTC),'ALPINE' site from ALPINE_Q
                                    ) t";
                    DataTable dtRealtime = objDB.AddDataset(constr, query, "Realtime").Tables[0];
                    startTime = DateTime.Parse(dtRealtime.Rows[0][0].ToString());
                    days = 7;
                }   
            }
            catch
            {

            }
        }
    }
}