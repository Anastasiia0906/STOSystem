namespace STOSystem.Models
{
    public class Car
    {
        public int CarId { get; set; }

        public int ClientId { get; set; }

        public string Brand { get; set; } = null!;

        public string Model { get; set; } = null!;

        public int ManufactureYear { get; set; }

        public string PlateNumber { get; set; } = null!;

        public string VIN { get; set; } = null!;

        public string? Color { get; set; }

        public Client Client { get; set; } = null!;
    }
}