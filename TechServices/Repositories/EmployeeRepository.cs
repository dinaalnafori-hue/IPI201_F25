using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using TechServices.Database;
using TechServices.Models;

namespace TechServices.Repositories
{
    class EmployeeRepository
    {
        SqlConnection con;
        SqlCommand cmd;
        DatabaseInitializer dbInit;
        private readonly string _connectionString;

        // 1. إضافة موظف - PR_Insert_Employees
        public void InsertEmployee(Employee emp)
        {
           
        }

    }
}
