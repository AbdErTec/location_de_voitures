using location_de_voiture_.net.BackOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
using MySql.Data.MySqlClient;
using System.Data;

namespace location_de_voiture_.net.BackOffice.Services.sharedServices
{
    public static class CarService
    {
        
        public static DataTable GetAllCars()
        {
            string query = @"
                SELECT CarId AS CarId, Brand AS Brand, Model AS Model, Year AS Year, 
                       LicensePlate AS LicensePlate, Status AS Status, 
                       DailyPrice AS DailyPrice, ImagePath AS ImagePath
                FROM cars
                ORDER BY Brand, Model";

            return DataAccess.DataAccess.GetDataTable(query);
        }

       
        public static Car? GetCarById(int carId)
        {
            string query = @"
                SELECT CarId, Brand, Model, Year, LicensePlate, Status, DailyPrice, ImagePath
                FROM cars
                WHERE CarId = @CarId";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@CarId", carId)
            };

            DataTable dt = DataAccess.DataAccess.GetDataTable(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Car
                {
                    CarId = Convert.ToInt32(row["CarId"]),
                    Brand = row["Brand"]?.ToString(),
                    Model = row["Model"]?.ToString(),
                    Year = Convert.ToInt32(row["Year"]),
                    LicensePlate = row["LicensePlate"]?.ToString(),
                    Status = row["Status"]?.ToString(),
                    DailyPrice = Convert.ToDecimal(row["DailyPrice"]),
                    ImagePath = row["ImagePath"]?.ToString()
                };
            }

            return null;
        }

        
        public static bool LicensePlateExists(string licensePlate)
        {
            string query = "SELECT COUNT(*) FROM cars WHERE LicensePlate = @LicensePlate";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@LicensePlate", licensePlate)
            };

            object? result = DataAccess.DataAccess.GetScalar(query, parameters);
            return result != null && Convert.ToInt32(result) > 0;
        }

        
        public static int AddCar(Car car)
        {
            string query = @"
                INSERT INTO cars (Brand, Model, Year, LicensePlate, Status, DailyPrice, ImagePath)
                VALUES (@Brand, @Model, @Year, @LicensePlate, @Status, @DailyPrice, @ImagePath)";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@Brand", car.Brand ?? (object)DBNull.Value),
                new MySqlParameter("@Model", car.Model ?? (object)DBNull.Value),
                new MySqlParameter("@Year", car.Year),
                new MySqlParameter("@LicensePlate", car.LicensePlate ?? (object)DBNull.Value),
                new MySqlParameter("@Status", car.Status ?? "Available"),
                new MySqlParameter("@DailyPrice", car.DailyPrice),
                new MySqlParameter("@ImagePath", car.ImagePath ?? (object)DBNull.Value)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

      
        public static int UpdateCar(Car car)
        {
            string query = @"
                UPDATE cars
                SET Brand = @Brand,
                    Model = @Model,
                    Year = @Year,
                    LicensePlate = @LicensePlate,
                    Status = @Status,
                    DailyPrice = @DailyPrice,
                    ImagePath = @ImagePath
                WHERE CarId = @CarId";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@CarId", car.CarId),
                new MySqlParameter("@Brand", car.Brand ?? (object)DBNull.Value),
                new MySqlParameter("@Model", car.Model ?? (object)DBNull.Value),
                new MySqlParameter("@Year", car.Year),
                new MySqlParameter("@LicensePlate", car.LicensePlate ?? (object)DBNull.Value),
                new MySqlParameter("@Status", car.Status ?? "Available"),
                new MySqlParameter("@DailyPrice", car.DailyPrice),
                new MySqlParameter("@ImagePath", car.ImagePath ?? (object)DBNull.Value)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        
        public static int DeleteCar(int carId)
        {
            string query = "DELETE FROM cars WHERE CarId = @CarId";

            MySqlParameter[] parameters = new MySqlParameter[]
            {
                new MySqlParameter("@CarId", carId)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }
    }
}

