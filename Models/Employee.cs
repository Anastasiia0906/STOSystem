using System;

namespace STOSystem.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }

        public string LastName { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string? MiddleName { get; set; }

        public string Position { get; set; } = null!;

        public string Phone { get; set; } = null!;

        public DateTime HireDate { get; set; }

        public decimal SalaryPercent { get; set; }
    }
}