namespace STOSystem.Models
{
    public class Service
    {
        public int ServiceId { get; set; }

        public string ServiceName { get; set; } = null!;

        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int? DurationMinutes { get; set; }
    }
}