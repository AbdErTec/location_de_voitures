namespace location_de_voiture_.net.Shared.Models
{
    /// <summary>
    /// Modèle représentant une voiture
    /// </summary>
    public class Car
    {
        public int CarId { get; set; }
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public int Year { get; set; }
        public string? LicensePlate { get; set; }
        public string? Status { get; set; } // Available, Rented, Maintenance
        public decimal DailyPrice { get; set; }

        public string? ImagePath { get; set; }

        public override string ToString()
        {
            return $"{Brand} {Model} ({Year}) - {LicensePlate}";
        }
    }
}