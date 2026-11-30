using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Data;
using Microsoft.Data.SqlClient;

namespace TechServices.SQL_Connection
{
    class Create_DB
    {
        SqlConnection conn;
         SqlCommand cmd;
        
        public bool Create_new_db( string server,string db, string id , string pass)
        {

            try
            {
                string createDbQuery = $"CREATE DATABASE {db}";
                conn = new SqlConnection(Connection.connectionString);
                conn.Open();
                cmd = new SqlCommand(createDbQuery, conn);
                cmd.ExecuteNonQuery();
                conn.Close();
                string connectionString = $@"Server=.\{server};Database={db};User Id={id};Password={pass};Encrypt=True;TrustServerCertificate=True;";
                conn = new SqlConnection(connectionString);
                return true;
            }
            catch (Exception ex)
            {
                
                return false;
            }
        }
    }
}
