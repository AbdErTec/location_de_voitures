using location_de_voiture_.net.FrontOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
using MySql.Data.MySqlClient;

namespace location_de_voiture_client_.net.FrontOffice.Services
{
    public class UserService
    {
        private readonly DbConnection _dbConnection;

        public UserService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }
        
        public Client? getClientByUserId(int user_id)
        {
            using var connection = _dbConnection.GetConnection();
            connection.Open();

            using (var query = new MySqlCommand("SELECT * FROM clients WHERE UserId = @id", connection))
            {
                query.Parameters.AddWithValue("@id", user_id);
                var userReader = query.ExecuteReader();

                if (userReader.Read())
                {
                    return new Client
                    {
                        UserId = userReader.GetInt32("UserId"),
                        ClientId = userReader.GetInt32("ClientId"),
                        Phone = userReader.GetString("Phone"),
                        CIN = userReader.GetString("CIN"),
                    };
                }
                return null;
            }
        }


        public User? getUserById(int user_id)
        {
            using var connection = _dbConnection.GetConnection();
            connection.Open();

            using (var query = new MySqlCommand("SELECT * FROM users WHERE UserId = @id", connection))
            {
                query.Parameters.AddWithValue("@id", user_id);
                var userReader = query.ExecuteReader();

                if (userReader.Read())
                {
                    return new User
                    {
                        UserId = userReader.GetInt32("UserId"),
                        FirstName = userReader.GetString("FirstName"),
                        LastName = userReader.GetString("LastName"),
                        Email = userReader.GetString("Email"),
                        PasswordHash = userReader.GetString("PasswordHash")
                    };
                }
                return null;
            }
        }

        public bool updateUser(int user_id, string firstName, string lastName, string email, string password, string phone, string cin)
        {
            using var connection = _dbConnection.GetConnection();
            connection.Open();

            // Update User side
            using (var query1 = new MySqlCommand("UPDATE users SET FirstName = @fn, LastName = @ln, Email = @e, PasswordHash = @p WHERE UserId = @id", connection))
            {
                query1.Parameters.AddWithValue("@fn", firstName);
                query1.Parameters.AddWithValue("@ln", lastName);
                query1.Parameters.AddWithValue("@e", email);
                query1.Parameters.AddWithValue("@p", password);
                query1.Parameters.AddWithValue("@id", user_id);
                query1.ExecuteNonQuery();
            }

            // Update Client side
            using (var query2 = new MySqlCommand("UPDATE clients SET Phone = @ph, CIN = @cin WHERE UserId = @id", connection))
            {
                query2.Parameters.AddWithValue("@ph", phone);
                query2.Parameters.AddWithValue("@cin", cin);
                query2.Parameters.AddWithValue("@id", user_id);
                int rows = query2.ExecuteNonQuery();
                return rows > 0;
            }
        }

        public bool deleteUser(int user_id)
        {
            using var connection = _dbConnection.GetConnection();
            connection.Open();

            // Delete Client part first
            using (var query1 = new MySqlCommand("DELETE FROM clients WHERE UserId = @id", connection))
            {
                query1.Parameters.AddWithValue("@id", user_id);
                query1.ExecuteNonQuery();
            }

            // Delete User part second
            using (var query2 = new MySqlCommand("DELETE FROM users WHERE UserId = @id", connection))
            {
                query2.Parameters.AddWithValue("@id", user_id);
                int rows = query2.ExecuteNonQuery();
                return rows > 0;
            }
        }
    }
}