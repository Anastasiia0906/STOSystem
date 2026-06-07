using System.Collections.Generic;

namespace STOSystem.Models
{
    public class Client
    {
        public int ClientId { get; set; }

        public string LastName { get; set; } = null!;

        public string FirstName { get; set; } = null!;

        public string? MiddleName { get; set; }

        public string Phone { get; set; } = null!;

        public string? Email { get; set; }

        public string? Address { get; set; }

        public List<Car> Cars { get; set; } = new();
    }
}