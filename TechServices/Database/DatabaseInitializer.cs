using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Data.SqlClient;
using System.IO;

namespace TechServices.Database
{
    class DatabaseInitializer
    { 

        Create_DB cdb;
        SqlConnection conn;
        SqlCommand cmd;
        Create_Table ct;
        Create_Procedures cp;
        public static string AppConnectionString { get; private set; }
        private static readonly string appConnFilePath = "AppConnection.txt";
        public string GetConnectionString()
        {
            string conn = File.ReadAllText(appConnFilePath);
            return conn;
        }

        public bool CreateFullStructure(string server, string db, string id, string pass)
        {
            cdb = new Create_DB();
            try
            {
                if (cdb.Create_new_db(db))
                {
                    string connectionString =$@"Server=.\{server};Database={db};User Id={id};Password={pass};Encrypt=True;TrustServerCertificate=True;";
                    conn = new SqlConnection(connectionString);
                    AppConnectionString = connectionString;
                    File.WriteAllText(appConnFilePath, AppConnectionString);
                    ct = new Create_Table();
                    ct.CreateAllTables(AppConnectionString);
                    cp = new Create_Procedures();
                    cp.CreateAllProcedures(AppConnectionString);

                    return true;
                }

                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
