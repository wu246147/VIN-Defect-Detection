using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace sql
{
    public class wSql
    {
        MySqlConnection connection;

        public wSql(string server, string user_id, string password, string database)
        {
            string s = $"server={server}; user id={user_id}; password={password}; database={database}; Allow User Variables=True;";
            connection = new MySqlConnection(s);
        }
        public void Open()
        {
            connection?.Open();
        }
        public void Close()
        {
            connection?.Close();
        }

        MySqlTransaction mySqlTransaction;
        public void BeginTransaction()
        {
            mySqlTransaction = connection.BeginTransaction();
        }
        public void Commit()
        {
            mySqlTransaction?.Commit();
        }
        public void Rollback()
        {
            mySqlTransaction?.Rollback();
        }
        object olock = new object();
        public int RunSql(string sqlQuery, out DataTable dataTable)
        {
            //lock (olock)
            {
                dataTable = new DataTable();
                MySqlCommand command = new MySqlCommand(sqlQuery, connection);
                command.CommandTimeout = 180;
                MySqlDataAdapter adapt = new MySqlDataAdapter();
                adapt.SelectCommand = command;
                return adapt.Fill(dataTable);
            }
        }

        /// <summary>
        /// 添加行
        /// </summary>
        /// <param name="tableName">表名</param>
        /// <param name="vs">列数据数组</param>
        /// <returns></returns>
        public int InsertRow(string tableName, string[] vs)
        {
            string str = "'" + vs[0] + "'";
            for (int i = 1; i < vs.Length; i++)
            {
                str += ",'" + vs[i] + "'";
            }
            string sqlQuery = $"INSERT INTO {tableName} VALUES({str})";
            MySqlCommand command = new MySqlCommand(sqlQuery, connection);
            int r = command.ExecuteNonQuery();
            return r;
        }

        public int InsertRow(string tableName, Dictionary<string, string> pairs)
        {
            int r = -1;
            if (pairs != null && pairs.Count > 0)
            {
                string[] keys = pairs.Keys.ToArray();
                string names = "" + keys[0] + "";
                string values = "'" + pairs[keys[0]] + "'";
                for (int i = 1; i < pairs.Count; i++)
                {
                    names += "," + keys[i] + "";
                    values += ",'" + pairs[keys[i]] + "'";
                }
                string sqlQuery = $"INSERT INTO {tableName} ({names}) VALUES({values})";
                MySqlCommand command = new MySqlCommand(sqlQuery, connection);
                r = command.ExecuteNonQuery();
            }
            return r;
        }
        public void Dispose()
        {
            connection?.Dispose();
        }
    }

    [Serializable]
    public class SqlParam
    {
        public string server = "127.0.0.1", user_id = "root", password, database = "raivas_kit";
        public bool sqlEnable = true, csvEnable = false;

        public bool Load()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
            bool result = true;
            try
            {
                string fPath = basePath + "SqlParam";
                if (File.Exists(fPath))
                {
                    SqlParam sqlParam;
                    XmlSerializer xml = new XmlSerializer(typeof(SqlParam));
                    using (FileStream stream = new FileStream(fPath, FileMode.OpenOrCreate))
                    {
                        sqlParam = (SqlParam)xml.Deserialize(stream);
                    }
                    if (sqlParam == null)
                    {
                        result = false;
                    }
                    else
                    {
                        this.server = sqlParam.server;
                        this.user_id = sqlParam.user_id;
                        this.password = sqlParam.password;
                        this.database = sqlParam.database;
                        this.sqlEnable = sqlParam.sqlEnable;
                        this.csvEnable = sqlParam.csvEnable;
                    }
                }
                else
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                result = false;
            }
            if (!result)
            {
                result = true;
                try
                {
                    string fPath = basePath + "SqlParam_bak";
                    if (File.Exists(fPath))
                    {
                        SqlParam sqlParam;
                        XmlSerializer xml = new XmlSerializer(typeof(SqlParam));
                        using (FileStream stream = new FileStream(fPath, FileMode.OpenOrCreate))
                        {
                            sqlParam = (SqlParam)xml.Deserialize(stream);
                        }
                        if (sqlParam == null)
                        {
                            result = false;
                        }
                        else
                        {
                            this.server = sqlParam.server;
                            this.user_id = sqlParam.user_id;
                            this.password = sqlParam.password;
                            this.database = sqlParam.database;
                            this.sqlEnable = sqlParam.sqlEnable;
                            this.csvEnable = sqlParam.csvEnable;
                            File.Copy(fPath, basePath + "SqlParam", true);
                        }
                    }
                    else
                    {
                        result = false;
                    }
                }
                catch (Exception ex)
                {
                    result = false;
                }
            }
            return result;
        }
        public bool Save()
        {
            bool result = true;
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory + "Data\\";
                if (!Directory.Exists(basePath))
                {
                    Directory.CreateDirectory(basePath);
                }
                string fPath = basePath + "SqlParam";
                XmlSerializer xml = new XmlSerializer(typeof(SqlParam));
                using (FileStream stream = new FileStream(fPath, FileMode.Create))
                {
                    xml.Serialize(stream, this);
                }
                File.Copy(fPath, basePath + "SqlParam_bak", true);
            }
            catch (Exception ex)
            {
                result = false;
            }
            return result;
        }
    }

}
