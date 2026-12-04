using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TechServices.Models
{
    class Employee
    {
        public Guid EmployeeID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public DateTime HireDate { get; set; }
        public Guid PositionID { get; set; }
        public Guid GenderID { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Notes { get; set; }
    }
}
