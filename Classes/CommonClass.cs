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
using System.ComponentModel;
using System.Reflection;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Globalization;
using DSI.APC.APCLib;

namespace APCWeb.Classes
{
    public static class CommonLib
    {
        public enum APCFeature
        {
            Realtime,
            SimulationScenario
        }

        public enum LoginRole
        {
            Administrator,
            Manager,
            Normal
        }

        public enum ScenarioStatus
        {
            Nothing = 0,
            Queuing = 1,
            Launching = 2,  //When user click on Lauch, change to Lauching, service should run it first before check Lauched Time
            Running = 3,
            Failed = 4,
            Stopped = 5,
            Completed = 6
        }

        public enum Calibration
        {
            WaterSurface = -1,
            WaterTemperature = 2,
        }

        public enum DataStatus
        {
            Bad = 1,
            Good = 2,
            Concerned = 3,
            Unverified = 4,
            NoData=5,
            NoGo=6
        }

        public enum WorkStation
        {
            nothing = 0,
            free = 1,
            busy = 2,
        }

        public enum ScenarioFunction
        { 
            SchemeParameter,
            StatingTime,
            Atmospheric,
            WaterTemperature,
            SchemeBuilder,
            ScenarioBuilder,
            ScenarioLaunching
        }

        public enum TypeDate
        {
            CST,    // UTC - 6
            DST     // UTC - 5 from 2nd Sunday March to 1st Sunday November, others UTC-6
        }

        public static int gParamID_Gaston12Power = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ParamID_Gaston12Power"].ToString());
        public static int gParamID_Gaston34Power = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ParamID_Gaston34Power"].ToString());
        public static int gParamID_Gaston12Flow = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ParamID_Gaston12Flow"].ToString());
        public static int gParamID_Gaston34Flow = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ParamID_Gaston34Flow"].ToString());
        public static int gParamID_LayDam = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ParamID_LayDam"].ToString());
        public static int gParamID_LMFlow1 = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ParamID_LMFlow1"].ToString());
        public static int gParamID_LMFlow2 = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ParamID_LMFlow2"].ToString());
        public static int gParamID_LMFlow3 = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ParamID_LMFlow3"].ToString());

        public static double gRatio_Q01 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q01"].ToString());
        public static double gRatio_Q02 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q02"].ToString());
        public static double gRatio_Q03 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q03"].ToString());
        public static double gRatio_Q04 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q04"].ToString());
        public static double gRatio_Q05 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q05"].ToString());
        public static double gRatio_Q06 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q06"].ToString());
        public static double gRatio_Q07 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q07"].ToString());
        public static double gRatio_Q08 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q08"].ToString());
        public static double gRatio_Q09 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q09"].ToString());
        public static double gRatio_Q10 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q10"].ToString());
        public static double gRatio_Q11 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q11"].ToString());
        public static double gRatio_Q12 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q12"].ToString());
        public static double gRatio_Q13 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q13"].ToString());
        public static double gRatio_Q14 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q14"].ToString());
        public static double gRatio_Q15 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q15"].ToString());
        public static double gRatio_Q16 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q16"].ToString());
        public static double gRatio_Q17 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q17"].ToString());
        public static double gRatio_Q18 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q18"].ToString());
        public static double gRatio_Q19 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q19"].ToString());
        public static double gRatio_Q20 = double.Parse(System.Configuration.ConfigurationManager.AppSettings["Ratio_Q20"].ToString());

        public static bool gFilterByUser = bool.Parse(System.Configuration.ConfigurationManager.AppSettings["FilterByUser"].ToString());

        public static string gFormatDate = "yyyy-MM-dd";
        public static string gFormatDatetime="yyyy-MM-dd HH:mm";
        public static string gFormatLongDatetime = "yyyy-MM-dd HH:mm:ss";

        public static string APCConnectionString = "";

        public static void GetConnectionString()
        {
            string strCnn = "server={0}; database={1}; uid={2}; pwd={3};connect timeout=500;";
            string strCnnConfig = System.Configuration.ConfigurationManager.ConnectionStrings["APCConnectionString"].ConnectionString;
            string strIP = strCnnConfig.Split(';')[0].Split('=')[1].Trim();
            string strDBName  = strCnnConfig.Split(';')[1].Split('=')[1].Trim();
            string strDBUser = strCnnConfig.Split(';')[2].Split('=')[1].Trim();
            string strDBPass = strCnnConfig.Split(';')[3].Substring(strCnnConfig.Split(';')[3].IndexOf('=') + 1);
            strDBPass= DSI.APC.APCLib.DSISecurity.decryptString(strDBPass);
            
            string[] strArr = new string[] {
	                                                strIP,
	                                                strDBName,
	                                                strDBUser,
	                                                strDBPass
                                                };
            APCConnectionString = String.Format(strCnn, strArr);
        }

        

        //For LinQ Application
        public static DataTable ConvertToDataTable<T>(IEnumerable<T> varlist)
        {
            DataTable dtReturn = new DataTable();

            // column names   
            PropertyInfo[] oProps = null;

            if (varlist == null) return dtReturn;

            foreach (T rec in varlist)
            {
                // Use reflection to get property names, to create table, Only first time, others will follow   
                if (oProps == null)
                {
                    oProps = ((Type)rec.GetType()).GetProperties();
                    foreach (PropertyInfo pi in oProps)
                    {
                        Type colType = pi.PropertyType;

                        if ((colType.IsGenericType) && (colType.GetGenericTypeDefinition() == typeof(Nullable<>)))
                        {
                            colType = colType.GetGenericArguments()[0];
                        }

                        dtReturn.Columns.Add(new DataColumn(pi.Name, colType));
                    }
                }

                DataRow dr = dtReturn.NewRow();

                foreach (PropertyInfo pi in oProps)
                {
                    dr[pi.Name] = pi.GetValue(rec, null) == null ? DBNull.Value : pi.GetValue
                    (rec, null);
                }

                dtReturn.Rows.Add(dr);
            }
            return dtReturn;
        }

        
        public static System.Drawing.Color GetColorForDataStatus(DataStatus ds)
        {
            //if (ds == DataStatus.Bad) return System.Drawing.Color.Tomato;
            if (ds == DataStatus.Bad) return System.Drawing.Color.LightYellow;
            else if (ds == DataStatus.Concerned) return System.Drawing.Color.Khaki;
            else if (ds == DataStatus.Good) return System.Drawing.Color.LightBlue;
            else if (ds == DataStatus.NoData) return System.Drawing.Color.Silver;
            else if (ds == DataStatus.Unverified) return System.Drawing.Color.Aquamarine;
            return System.Drawing.Color.LightGray;
        }

        public static System.Drawing.Color GetColorForScenario(ScenarioStatus ds)
        {
            if (ds == ScenarioStatus.Failed) return System.Drawing.Color.Tomato;
            else if (ds == ScenarioStatus.Launching) return System.Drawing.Color.Khaki;
            else if (ds == ScenarioStatus.Running) return System.Drawing.Color.Aqua;
            else if (ds == ScenarioStatus.Completed) return System.Drawing.Color.LightBlue;
            else if (ds == ScenarioStatus.Queuing) return System.Drawing.Color.Silver;
            else if (ds == ScenarioStatus.Stopped) return System.Drawing.Color.Aquamarine;
            return System.Drawing.Color.LightGray;
        }

        public static DateTime ToUTC(DateTime _date, TypeDate _type)
        {
            DateTime _retValue;

            _retValue = _date;

            if (_type == TypeDate.CST)
            {
                _retValue = _date.AddHours(-6);
            }
            else if (_type == TypeDate.DST)
            {
                var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("US Eastern Standard Time");

                if (timeZoneInfo.IsDaylightSavingTime(_date))
                {
                    _retValue = _date.AddHours(-5);
                }
                else
                {
                    _retValue = _date.AddHours(-6);
                }
            }

            return _retValue;
        }

        public static int GetHourFromUTC(DateTime _date, TypeDate _type)
        {
            int _retValue=0;

            if (_type == TypeDate.CST)
            {
                _retValue = -6;
            }
            else if (_type == TypeDate.DST)
            {
                var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("US Eastern Standard Time");

                if (timeZoneInfo.IsDaylightSavingTime(_date))
                {
                    _retValue = -5;
                }
                else
                {
                    _retValue = -6;
                }
            }

            return _retValue;
        }


        public static LoginRole GetLoginRole(string UserName)
        {
            string[] roles = Roles.GetRolesForUser(UserName);
            if (roles.Length > 0)
            {
                return LoginRole.Manager;
            }
            else
            {
                return LoginRole.Normal;
            }
        }

        public static string Serialize<T>(T value)
        {
            if (value == null)
            {
                return null;
            }

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.Encoding = new UnicodeEncoding(false, false);
            settings.Indent = false;
            settings.OmitXmlDeclaration = false;

            using (StringWriter textWriter = new StringWriter())
            {
                using (XmlWriter xmlWriter = XmlWriter.Create(textWriter, settings))
                {
                    serializer.Serialize(xmlWriter, value);
                }
                return textWriter.ToString();
            }
        }

        public static T Deserialize<T>(string xml)
        {
            if (string.IsNullOrEmpty(xml))
            {
                return default(T);
            }

            XmlSerializer serializer = new XmlSerializer(typeof(T));
            XmlReaderSettings settings = new XmlReaderSettings();

            using (StringReader textReader = new StringReader(xml))
            {
                using (XmlReader xmlReader = XmlReader.Create(textReader, settings))
                {
                    return (T)serializer.Deserialize(xmlReader);
                }
            }
        }


        public static void Export2CSV(DataTable dataTable,string fileName)
        {
            StringBuilder sbData = new StringBuilder();

            // Only return Null if there is no structure.
            if (dataTable==null)
                return;

            if (dataTable.Columns.Count == 0)
                return;

            foreach (var col in dataTable.Columns)
            {
                if (col == null)
                    sbData.Append(",");
                else
                    sbData.Append("\"" + col.ToString().Replace("\"", "\"\"") + "\",");
            }

            sbData.Replace(",", System.Environment.NewLine, sbData.Length - 1, 1);

            foreach (DataRow dr in dataTable.Rows)
            {
                foreach (var column in dr.ItemArray)
                {
                    if (column == null)
                        sbData.Append(",");
                    else
                        sbData.Append("\"" + column.ToString().Replace("\"", "\"\"") + "\",");
                }
                sbData.Replace(",", System.Environment.NewLine, sbData.Length - 1, 1);
            }

            File.WriteAllText(HttpContext.Current.Server.MapPath(fileName), sbData.ToString());
        }

        public static DataTable GetDataTableFromCsv(string pathCSV, bool isFirstRowHeader)
        {
            string header = isFirstRowHeader ? "Yes" : "No";

            string pathOnly = Path.GetDirectoryName(pathCSV);
            string fileName = Path.GetFileName(pathCSV);
            string sql = "SELECT * FROM [" + fileName + "]";

            try
            {
                using (OleDbConnection connection = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + pathOnly + ";Extended Properties=\"Text;HDR=" + header + "\""))
                {
                    using (OleDbCommand command = new OleDbCommand(sql, connection))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Locale = CultureInfo.CurrentCulture;
                            adapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        public static DataTable GetDataTableFromCsv(string pathCSV, bool isFirstRowHeader,string Fields)
        {
            string header = isFirstRowHeader ? "Yes" : "No";

            string pathOnly = Path.GetDirectoryName(pathCSV);
            string fileName = Path.GetFileName(pathCSV);

            string sql = "SELECT " + Fields + " FROM [" + fileName + "]";

            try
            {
                using (OleDbConnection connection = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + pathOnly + ";Extended Properties=\"Text;HDR=" + header + "\""))
                {
                    using (OleDbCommand command = new OleDbCommand(sql, connection))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                        {
                            DataTable dataTable = new DataTable();
                            dataTable.Locale = CultureInfo.CurrentCulture;
                            adapter.Fill(dataTable);
                            return dataTable;
                        }
                    }
                }
            }
            catch
            {
                return null;
            }
        }


        private static List<Dictionary<string, object>> RowsToDictionary(DataTable table)
        {
            List<Dictionary<string, object>> objs = new List<Dictionary<string, object>>();
            foreach (DataRow dr in table.Rows)
            {
                Dictionary<string, object> drow = new Dictionary<string, object>();
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    drow.Add(table.Columns[i].ColumnName, dr[i]);
                }
                objs.Add(drow);
            }

            return objs;
        }

        public static Dictionary<string, object> ToJson(DataTable table)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            d.Add(table.TableName, RowsToDictionary(table));
            return d;
        }

        public static Dictionary<string, object> ToJson(DataSet data)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            foreach (DataTable table in data.Tables)
            {
                d.Add(table.TableName, RowsToDictionary(table));
            }
            return d;
        }
    }
}