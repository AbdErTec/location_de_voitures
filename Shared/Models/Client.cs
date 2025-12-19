namespace location_de_voiture_.net.Shared.Models
{
    /// <summary>
    /// Modèle représentant un client
    /// </summary>
    public class Client
    {
        public int ClientId { get; set; }
        public int UserId { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string CIN { get; set; } = string.Empty;
    }
}

