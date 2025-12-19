using location_de_voiture_.net.Shared.Models;

namespace location_de_voitures_client.Models;

public class ProfileData
{
    public User user { get; set; }
    public List<Rental> reservations { get; set; }
}