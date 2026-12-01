using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.IO;

namespace TechServices.SQL_Connection
{
    class Create_Table
    {
        public bool CreateAllTables(string connectionString)
        {

            
            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Create_TB&Proc",
                    "CreateTables.sql"
                );

                string script = File.ReadAllText(filePath);

                // فصل الاستعلامات عند كل سطر يحتوي على GO وتحويلها إلى List<string>
                List<string> tableQueries = Regex
                    .Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)
                    .Where(q => !string.IsNullOrWhiteSpace(q))
                    .Select(q => q.Trim())
                    .ToList();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    foreach (string query in tableQueries)
                    {
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
