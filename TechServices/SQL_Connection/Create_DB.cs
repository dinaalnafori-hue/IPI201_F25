using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Data;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Xml.Linq;

namespace TechServices.SQL_Connection
{
    class Create_DB
    {
        SqlConnection conn;
        SqlCommand cmd;
        public bool Create_new_db(string db)
        {
            string createDbQuery = $@"
                IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = '{db}')
                BEGIN
                    CREATE DATABASE [{db}];
                END;";
            try
            {
                conn = new SqlConnection(Connection.connectionString);
                conn.Open();
                cmd = new SqlCommand(createDbQuery, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                return true;
            }
            catch (Exception )
            {

                return false;
            }
        }
        
    }
}
