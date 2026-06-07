using System;

namespace STOSystem.Models
{
    public class Order
    {
        public int OrderId { get; set; }

        public int ClientId { get; set; }

        public int CarId { get; set; }

        public int EmployeeId { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime? EndDate { get; set; }

        public string Status { get; set; } = null!;

        public decimal TotalPrice { get; set; }

        public decimal EmployeeSalary { get; set; }

        public decimal PaidToEmployee { get; set; }

        public string? Notes { get; set; }

        public Client Client { get; set; } = null!;

        public Car Car { get; set; } = null!;

        public Employee Employee { get; set; } = null!;
    }
}