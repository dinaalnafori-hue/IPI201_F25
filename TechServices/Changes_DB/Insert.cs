using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace TechServices.Changes_DB
{
    class Insert
    {
        SqlConnection conn;
        SqlCommand cmd;
        public bool insert_employee()
        {
            try
            {
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                
            }
        }

    }
}
