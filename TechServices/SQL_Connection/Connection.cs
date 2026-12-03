using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Data.SqlClient;
using System.IO;
namespace TechServices.SQL_Connection
{
    
    class Connection
    {
        static public string connectionString = "";
        public static void Connect(string server, string id, string pass)
        {
            connectionString = $@"Server=.\{server};Database=master;User Id={id};Password={pass};Encrypt=True;TrustServerCertificate=True;";
   
        }
     
    }
}
