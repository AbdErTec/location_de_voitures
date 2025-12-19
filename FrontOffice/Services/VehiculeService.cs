using location_de_voiture_.net.FrontOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
using MySql.Data.MySqlClient;

namespace location_de_voiture_.net.FrontOffice.Services
{
    public class VehiculeService
    {
        private readonly DbConnection _dbConnection;

        public VehiculeService(DbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        public List<Car> GetAllCars()
        {
            using var dbConnection = _dbConnection.GetConnection();
            dbConnection.Open();

            using (var query = new MySqlCommand("SELECT * FROM cars WHERE Status = 'Available'", dbConnection))
            {
                var reader = query.ExecuteReader();
                List<Car> cars = new List<Car>();
                while (reader.Read())
                {
                    cars.Add(new Car
                    {
                        CarId = reader.GetInt32("CarId"),
                        Brand = reader.GetString("Brand"),
                        Model = reader.GetString("Model"),
                        Year = reader.GetInt32("Year"),
                        LicensePlate = reader.GetString("LicensePlate"),
                        Status = reader.GetString("Status"),
                        DailyPrice = reader.GetDecimal("DailyPrice"),
                        ImagePath = reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString("ImagePath")
                    });
                }
                return cars;
            }
        }

        public Car? GetCarById(int id)
        {
            using var dbConnection = _dbConnection.GetConnection();
            dbConnection.Open();

            using (var query = new MySqlCommand("SELECT * FROM cars WHERE CarId = @id", dbConnection))
            {
                query.Parameters.AddWithValue("@id", id);
                var reader = query.ExecuteReader();
                if (reader.Read())
                {
                    return new Car
                    {
                        CarId = reader.GetInt32("CarId"),
                        Brand = reader.GetString("Brand"),
                        Model = reader.GetString("Model"),
                        Year = reader.GetInt32("Year"),
                        LicensePlate = reader.GetString("LicensePlate"),
                        Status = reader.GetString("Status"),
                        DailyPrice = reader.GetDecimal("DailyPrice"),
                        ImagePath = reader.IsDBNull(reader.GetOrdinal("ImagePath")) ? null : reader.GetString("ImagePath")
                    };
                }
                return null;
            }
        }
    }
}