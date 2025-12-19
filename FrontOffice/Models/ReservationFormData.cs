namespace location_de_voitures_client.Models;

public class ReservationFormData
{
    public int id_vehicule { get; set; }
    public DateTime date_start { get; set; }
    public DateTime date_finish { get; set; }
    public int user_id { get; set; }
}