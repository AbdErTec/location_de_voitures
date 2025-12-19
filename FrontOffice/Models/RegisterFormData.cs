namespace location_de_voitures_client.Models;

public class RegisterFormData
{
    public string nom { get; set; }
    public string prenom { get; set; }
    public string email { get; set;  }
    public string mdp { get; set; }
    public string mdp_conf { get; set; }
    
    public string phone { get; set; }
    
    public string cin { get; set; }
    
}