using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.DataAccess;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace location_de_voiture_.net.BackOffice.Services.SharedServices
{
    public static class UserService
    {
        /// <summary>
        /// Hash a password using SHA256
        /// </summary>
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);
                byte[] hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        /// <summary>
        /// Create a new user with hashed password
        /// </summary>
        public static int CreateUser(User user)
        {
            string query = @"
                INSERT INTO `users` (Email, FirstName, LastName, PasswordHash, Role)
                VALUES (@Email, @FirstName, @LastName, @PasswordHash, @Role)";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@Email", user.Email),
                new MySqlParameter("@FirstName", user.FirstName),
                new MySqlParameter("@LastName", user.LastName),
                new MySqlParameter("@PasswordHash", user.PasswordHash),
                new MySqlParameter("@Role", user.Role.ToString()) // Convert enum to string
            };

            return DataAccess.DataAccess.ExecuteInsertAndGetId(query, parameters);
        }

        /// <summary>
        /// Get user by ID
        /// </summary>
        public static User? GetUserById(int userId)
        {
            string query = @"
                SELECT UserId, Email, FirstName, LastName, PasswordHash, Role
                FROM `users`
                WHERE UserId = @Id";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@Id", userId)
            };

            DataTable dt = DataAccess.DataAccess.GetDataTable(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new User
                {
                    UserId = Convert.ToInt32(row["UserId"]),
                    Email = row["Email"].ToString() ?? "",
                    FirstName = row["FirstName"].ToString() ?? "",
                    LastName = row["LastName"].ToString() ?? "",
                    PasswordHash = row["PasswordHash"].ToString() ?? "",
                    Role = (UserRole)Enum.Parse(typeof(UserRole), row["Role"].ToString() ?? "Client") // Parse string to enum
                };
            }

            return null;
        }

        /// <summary>
        /// Check if email already exists
        /// </summary>
        public static bool EmailExists(string email)
        {
            string query = "SELECT COUNT(*) FROM `users` WHERE Email = @Email";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@Email", email)
            };

            object? result = DataAccess.DataAccess.GetScalar(query, parameters);
            return result != null && Convert.ToInt32(result) > 0;
        }

        /// <summary>
        /// Update user information (not password)
        /// </summary>
        public static int UpdateUser(User user)
        {
            string query = @"
                UPDATE `users`
                SET Email = @Email,
                    FirstName = @FirstName,
                    LastName = @LastName,
                    Role = @Role
                WHERE UserId = @Id";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@Id", user.UserId),
                new MySqlParameter("@Email", user.Email),
                new MySqlParameter("@FirstName", user.FirstName),
                new MySqlParameter("@LastName", user.LastName),
                new MySqlParameter("@Role", user.Role.ToString()) // Convert enum to string
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Delete user
        /// </summary>
        public static int DeleteUser(int userId)
        {
            string query = "DELETE FROM `users` WHERE UserId = @Id";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@Id", userId)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Login with email and password
        /// </summary>
        public static User? Login(string email, string password)
        {
            Console.WriteLine("credentials in service: " + email + ", " + password);
            string query = @"
                SELECT UserId, Email, FirstName, LastName, PasswordHash, Role
                FROM `users`
                WHERE Email = @Email";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@Email", email)
            };

            DataTable dt = DataAccess.DataAccess.GetDataTable(query, parameters);

            if (dt.Rows.Count == 0)
                return null; // Email doesn't exist

            DataRow row = dt.Rows[0];
            string storedHash = row["PasswordHash"].ToString() ?? "";
            // string inputHash = password;
            string inputHash = HashPassword(password);

            if (storedHash != inputHash)
                return null; // Password incorrect

            // Login successful
            return new User
            {
                Id = Convert.ToInt32(row["UserId"]),
                Email = row["Email"].ToString() ?? "",
                FirstName = row["FirstName"].ToString() ?? "",
                LastName = row["LastName"].ToString() ?? "",
                PasswordHash = storedHash,
                Role = (UserRole)Enum.Parse(typeof(UserRole), row["Role"].ToString() ?? "Client"), // Parse string to enum
            };
        }

        /// <summary>
        /// Create initial admin user if doesn't exist
        /// </summary>
        public static void CreateInitialAdmin()
        {
            Console.WriteLine("WE re here");
            if (EmailExists("admin@carrentaldb.com"))
            {
                Console.WriteLine("Admin already exists");
                return;
            }

            User admin = new User
            {
                Email = "admin@carrentaldb.com",
                FirstName = "Admin",
                LastName = "System",
                PasswordHash = HashPassword("Admin123!"),
                Role = UserRole.Admin // Use enum directly
            };

            CreateUser(admin);
            Console.WriteLine("Admin created successfully!");
        }
    }
}