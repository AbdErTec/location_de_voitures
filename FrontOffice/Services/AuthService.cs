using location_de_voiture_.net.FrontOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
using MySql.Data.MySqlClient;

namespace location_de_voiture_.net.FrontOffice.Services
{
    public class AuthService
    {
        private readonly DbConnection db;

        public AuthService(DbConnection DB) => db = DB;

        public User? RegisterUser(string firstName, string lastName, string email, string password, string phone, string cin)
        {
            using var conn = db.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();

            try {
                // 1. Create User
                string userSql = "INSERT INTO users (FirstName, LastName, Email, PasswordHash, Role, CreatedDate) VALUES (@fn, @ln, @e, @p, 'Client', NOW()); SELECT LAST_INSERT_ID();";
                using var cmd1 = new MySqlCommand(userSql, conn, trans);
                cmd1.Parameters.AddWithValue("@fn", firstName);
                cmd1.Parameters.AddWithValue("@ln", lastName);
                cmd1.Parameters.AddWithValue("@e", email);
                cmd1.Parameters.AddWithValue("@p", password);
                int userId = Convert.ToInt32(cmd1.ExecuteScalar());

                // 2. Create Client (1-1 relation)
                string clientSql = "INSERT INTO clients (UserId, Phone, CIN) VALUES (@uid, @ph, @cin)";
                using var cmd2 = new MySqlCommand(clientSql, conn, trans);
                cmd2.Parameters.AddWithValue("@uid", userId);
                cmd2.Parameters.AddWithValue("@ph", phone);
                cmd2.Parameters.AddWithValue("@cin", cin);
                cmd2.ExecuteNonQuery();

                trans.Commit();
                return new User { UserId = userId, FirstName = firstName, Email = email };
            } 
            catch { trans.Rollback(); return null; }
        }

        public User? LoginUser(string email, string password)
        {
            using var conn = db.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM users WHERE Email = @e AND PasswordHash = @p";
            
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@e", email);
            cmd.Parameters.AddWithValue("@p", password);

            using var reader = cmd.ExecuteReader();
            if (reader.Read()) {
                return new User {
                    UserId = (int)reader["UserId"],
                    FirstName = reader["FirstName"].ToString() ?? "",
                    LastName = reader["LastName"].ToString() ?? "",
                    Email = reader["Email"].ToString() ?? "",
                    Role = Enum.Parse<UserRole>(reader["Role"].ToString() ?? "Client")
                };
            }
            return null;
        }
    }
}