using System;

namespace location_de_voiture_.net.Shared.Models
{
    /// <summary>
    /// Modèle représentant un paiement
    /// </summary>
    public class Payment
    {
        public int PaymentId { get; set; }
        public int RentalId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // Cash, Card, BankTransfer
        public string PaymentStatus { get; set; } = "Completed"; // Completed, Pending, Refunded
        public string Notes { get; set; } = string.Empty;
    }
}