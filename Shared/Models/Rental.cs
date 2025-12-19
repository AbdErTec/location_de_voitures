namespace location_de_voiture_.net.Shared.Models
{
    /// <summary>
    /// Modèle représentant une location
    /// </summary>
    public class Rental
    {
        public int RentalId { get; set; }
        public int CarId { get; set; }
        public int ClientId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; } // Active, Planned, Completed, Cancelled
        public decimal TotalAmount { get; set; }
        public DateTime CreatedDate { get; set; }
        
        public string Brand { get; set;  }
        public string Model { get; set; }
    }
}