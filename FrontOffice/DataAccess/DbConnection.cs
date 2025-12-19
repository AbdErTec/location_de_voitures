using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;

namespace location_de_voiture_.net.FrontOffice.DataAccess;

// using location_de_voitures_client.Models;
public class DbConnection 
{
        private readonly string connectionString; //secure connectionString so it cant be modified elsewhere
        
        //constructeur
        public DbConnection(IConfiguration configuration)
        {
                connectionString = configuration.GetConnectionString("DefaultConnection"); //read connectionString from appSetings.json
                
        }

        //create a connection
        public MySqlConnection GetConnection()
        {
                return new MySqlConnection(connectionString);
        }
        
}