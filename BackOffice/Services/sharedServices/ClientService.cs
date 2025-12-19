using location_de_voiture_.net.BackOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services.sharedServices;

using MySql.Data.MySqlClient;
using System.Data;
using location_de_voiture_.net.BackOffice.Services.SharedServices;

namespace location_de_voiture_.net.BackOffice.Services.sharedServices
{
    public static class ClientService
    {
        
        public static DataTable GetAllClients()
        {
            string query = @"
                SELECT c.ClientId, c.UserId, c.Phone, c.CIN,
                       u.Email, u.FirstName, u.LastName
                FROM clients c
                INNER JOIN users u ON c.UserId = u.UserId
                ORDER BY u.LastName, u.FirstName";

            return DataAccess.DataAccess.GetDataTable(query);
        }

       
        public static Client? GetClientById(int clientId)
        {
            string query = @"
                SELECT c.ClientId, c.UserId, c.Phone, c.CIN
                FROM clients c
                WHERE c.ClientId = @ClientId";

            MySqlParameter[] parameters =
            {
                new MySqlParameter("@ClientId", clientId)
            };

            DataTable dt = DataAccess.DataAccess.GetDataTable(query, parameters);

            if (dt.Rows.Count == 0)
                return null;

            DataRow row = dt.Rows[0];

            return new Client
            {
                ClientId = Convert.ToInt32(row["ClientId"]),
                UserId = Convert.ToInt32(row["UserId"]),
                Phone = row["Phone"].ToString() ?? "",
                CIN = row["CIN"].ToString() ?? "",
                
            };
        }

       
        public static int AddClient(Client client)
        {
            string query = @"
                INSERT INTO clients (UserId, Phone, CIN)
                VALUES (@UserId, @Phone, @CIN)";

            MySqlParameter[] parameters =
            {
                new MySqlParameter("@UserId", client.UserId),
                new MySqlParameter("@Phone", client.Phone),
                new MySqlParameter("@CIN", client.CIN),
                
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

       
        public static int UpdateClient(Client client)
        {
            string query = @"
                UPDATE clients
                SET Phone = @Phone,
                    CIN = @CIN
                WHERE ClientId = @ClientId";

            MySqlParameter[] parameters =
            {
                new MySqlParameter("@Phone", client.Phone),
                new MySqlParameter("@CIN", client.CIN),
                new MySqlParameter("@ClientId", client.ClientId)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        
        public static int DeleteClient(int clientId)
        {
            
            Client? client = GetClientById(clientId);
            if (client == null)
                return 0;

            int userId = client.UserId;

            
            string query = "DELETE FROM clients WHERE ClientId = @ClientId";

            MySqlParameter[] parameters =
            {
                new MySqlParameter("@ClientId", clientId)
            };

            int rows = DataAccess.DataAccess.ExecuteNonQuery(query, parameters);

            
            if (rows > 0)
            {
                UserService.DeleteUser(userId);
            }

            return rows;
        }
    }
}
