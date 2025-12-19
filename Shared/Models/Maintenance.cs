using System;

namespace location_de_voiture_.net.Shared.Models
{
    /// <summary>
    /// Modèle représentant un entretien de véhicule
    /// </summary>
    public class Maintenance
    {
        public int MaintenanceId { get; set; }
        public int CarId { get; set; }
        public string MaintenanceType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string Status { get; set; } = "Planned";
        public decimal Cost { get; set; }
        public int Mileage { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}