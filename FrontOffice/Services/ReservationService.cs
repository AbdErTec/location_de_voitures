using location_de_voiture_.net.Shared.Models;
using MySql.Data.MySqlClient;
using location_de_voiture_.net.FrontOffice.DataAccess;

namespace location_de_voiture_client_.net.FrontOffice.Services
{
    public class ReservationService
    {
        private readonly DbConnection _dbConnection;

        public ReservationService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public bool CreateReservation(int carId, int clientId, DateTime start, DateTime end, decimal price)
        {
            using var conn = _dbConnection.GetConnection();
            conn.Open();
            string sql = "INSERT INTO rentals (CarId, ClientId, StartDate, EndDate, TotalPrice, Status) VALUES (@c, @cl, @s, @e, @p, 'Pending')";
            
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@c", carId);
            cmd.Parameters.AddWithValue("@cl", clientId);
            cmd.Parameters.AddWithValue("@s", start);
            cmd.Parameters.AddWithValue("@e", end);
            cmd.Parameters.AddWithValue("@p", price);

            return cmd.ExecuteNonQuery() > 0;
        }
        
        public List<Rental> GetReservationsByUserIdLastMonth(int? userId)
        {
            using var connection = _dbConnection.GetConnection();
            connection.Open();

            // SQL joins rentals to clients (to filter by UserId) and cars (to get Brand/Model)
            string sql = @"
        SELECT r.RentalId, r.StartDate, r.EndDate, r.Status, r.TotalPrice, 
               c.Brand, c.Model 
        FROM rentals r 
        INNER JOIN clients cl ON r.ClientId = cl.ClientId 
        INNER JOIN cars c ON r.CarId = c.CarId 
        WHERE cl.UserId = @id 
        AND r.StartDate >= DATE_SUB(CURRENT_DATE(), INTERVAL 30 DAY)";

            using (var query = new MySqlCommand(sql, connection))
            {
                query.Parameters.AddWithValue("@id", userId);
        
                using var reader = query.ExecuteReader();
                var reservations = new List<location_de_voiture_.net.Shared.Models.Rental>();

                while (reader.Read())
                {
                    var rental = new location_de_voiture_.net.Shared.Models.Rental
                    {
                        RentalId = reader.GetInt32("RentalId"),
                        StartDate = reader.GetDateTime("StartDate"),
                        EndDate = reader.GetDateTime("EndDate"),
                        Status = reader.GetString("Status"),
                        TotalAmount = reader.GetDecimal("TotalPrice"),
                       
                        Brand = reader.GetString("Brand"),
                        Model = reader.GetString("Model")
                    };
                    reservations.Add(rental);
                }
        
                return reservations;
            }
        }

        public List<Rental> GetReservationsByClientId(int clientId)
        {
            using var conn = _dbConnection.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM rentals WHERE ClientId = @id";
            
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", clientId);
            
            var list = new List<Rental>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Rental {
                    RentalId = (int)reader["RentalId"],
                    CarId = (int)reader["CarId"],
                    ClientId = (int)reader["ClientId"],
                    StartDate = (DateTime)reader["StartDate"],
                    EndDate = (DateTime)reader["EndDate"],
                    Status = reader["Status"].ToString(),
                    TotalAmount = (decimal)reader["TotalPrice"]
                });
            }
            return list;
        }

        public Rental GetReservationsById(int Id)
        {
            using var conn = _dbConnection.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM rentals WHERE RentalId = @id";
            
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", Id);
            
            var list = new List<Rental>();
            using var reader = cmd.ExecuteReader();
            Rental r = null; 
            if (reader.Read())
            {
                r = new Rental {
                    RentalId = (int)reader["RentalId"],
                    CarId = (int)reader["CarId"],
                    ClientId = (int)reader["ClientId"],
                    StartDate = (DateTime)reader["StartDate"],
                    EndDate = (DateTime)reader["EndDate"],
                    Status = reader["Status"].ToString(),
                    TotalAmount = (decimal)reader["TotalPrice"]
                };
            }
            return r;
        }
        
        
        public bool DeleteReservation(int id)
        {
            using var conn = _dbConnection.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM rentals WHERE RentalId = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}