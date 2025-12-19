using location_de_voiture_.net.BackOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace location_de_voiture_.net.BackOffice.Services.employeeServices
{
    public static class RentalService
    {
        // ==========================================
        // RÉCUPÉRER LES LOCATIONS
        // ==========================================

        /// <summary>
        /// Récupère toutes les locations avec détails
        /// </summary>
        public static DataTable GetAllRentals()
        {
            string query = @"
                SELECT 
                    r.RentalId,
                    r.StartDate,
                    r.EndDate,
                    r.Status,
                    r.TotalPrice,
                    r.CreatedDate,
                    c.Brand AS CarBrand,
                    c.Model AS CarModel,
                    c.LicensePlate,
                    CONCAT(u.FirstName, ' ', u.LastName) AS ClientName,
                    u.Email AS ClientEmail,
                    cl.Phone AS ClientPhone
                FROM rentals r
                INNER JOIN cars c ON r.CarId = c.CarId
                INNER JOIN clients cl ON r.ClientId = cl.ClientId
                INNER JOIN users u ON cl.UserId = u.UserId
                ORDER BY r.CreatedDate DESC";

            return DataAccess.DataAccess.GetDataTable(query);
        }

        /// <summary>
        /// Récupère les demandes en attente (Planned)
        /// </summary>
        public static DataTable GetPendingRentals()
        {
            string query = @"
                SELECT 
                    r.RentalId,
                    r.StartDate,
                    r.EndDate,
                    r.TotalPrice,
                    r.CreatedDate,
                    c.Brand AS CarBrand,
                    c.Model AS CarModel,
                    c.LicensePlate,
                    CONCAT(u.FirstName, ' ', u.LastName) AS ClientName,
                    u.Email AS ClientEmail,
                    cl.Phone AS ClientPhone
                FROM rentals r
                INNER JOIN cars c ON r.CarId = c.CarId
                INNER JOIN clients cl ON r.ClientId = cl.ClientId
                INNER JOIN users u ON cl.UserId = u.UserId
                WHERE r.Status = 'Pending'
                ORDER BY r.CreatedDate ASC";

            return DataAccess.DataAccess.GetDataTable(query);
        }

        /// <summary>
        /// Récupère les locations actives
        /// </summary>
        public static DataTable GetActiveRentals()
        {
            string query = @"
                SELECT 
                    r.RentalId,
                    r.StartDate,
                    r.EndDate,
                    r.TotalPrice,
                    c.Brand AS CarBrand,
                    c.Model AS CarModel,
                    c.LicensePlate,
                    CONCAT(u.FirstName, ' ', u.LastName) AS ClientName,
                    cl.Phone AS ClientPhone
                FROM rentals r
                INNER JOIN cars c ON r.CarId = c.CarId
                INNER JOIN clients cl ON r.ClientId = cl.ClientId
                INNER JOIN users u ON cl.UserId = u.UserId
                WHERE r.Status = 'Active'
                ORDER BY r.EndDate ASC";

            return DataAccess.DataAccess.GetDataTable(query);
        }

        /// <summary>
        /// Récupère une location par ID
        /// </summary>
        public static Rental? GetRentalById(int rentalId)
        {
            string query = @"
                SELECT RentalId, CarId, ClientId, StartDate, EndDate, 
                       Status, TotalPrice, CreatedDate
                FROM rentals
                WHERE RentalId = @RentalId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@RentalId", rentalId)
            };

            DataTable dt = DataAccess.DataAccess.GetDataTable(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Rental
                {
                    RentalId = Convert.ToInt32(row["RentalId"]),
                    CarId = Convert.ToInt32(row["CarId"]),
                    ClientId = Convert.ToInt32(row["ClientId"]),
                    StartDate = Convert.ToDateTime(row["StartDate"]),
                    EndDate = Convert.ToDateTime(row["EndDate"]),
                    Status = row["Status"].ToString() ?? "",
                    TotalAmount = Convert.ToDecimal(row["TotalPrice"]),
                    CreatedDate = Convert.ToDateTime(row["CreatedDate"])
                };
            }

            return null;
        }

        // ==========================================
        // VALIDER / REFUSER LES DEMANDES
        // ==========================================

        /// <summary>
        /// Valider une demande de location (Planned → Active)
        /// </summary>
        public static bool ApproveRental(int rentalId)
        {
            // Console.WriteLine("Rental");
            try
            {
                // 1. Récupérer la location
                Rental? rental = GetRentalById(rentalId);
                Console.WriteLine(rental.CarId+ ", " + rental.ClientId+ ", " + rental.Status);
                if (rental == null || rental.Status != "Pending")
                    // Console.WriteLine("Rental isnt pending");
                    return false;
                
                Console.WriteLine("Updating rental...");    
                string updateRentalQuery = @"
                    UPDATE rentals 
                    SET Status = 'Active' 
                    WHERE RentalId = @RentalId";
                
                MySqlParameter[] rentalParams = {
                    new MySqlParameter("@RentalId", rentalId)
                };
                
                // 3. Mettre à jour le statut de la voiture
                string updateCarQuery = @"
                    UPDATE cars 
                    SET Status = 'Reserved' 
                    WHERE CarId = @CarId";
                
                MySqlParameter[] carParams = {
                    new MySqlParameter("@CarId", rental.CarId)
                };
                
                int rows1 = DataAccess.DataAccess.ExecuteNonQuery(updateRentalQuery, rentalParams);
                int rows2 = DataAccess.DataAccess.ExecuteNonQuery(updateCarQuery, carParams);
                Console.WriteLine("Updated");
                return rows1 > 0 && rows2 > 0;
            }
            catch (Exception exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Refuser une demande de location (Planned → Cancelled)
        /// </summary>
        public static bool RejectRental(int rentalId)
        {
            try
            {
                string query = @"
                    UPDATE rentals 
                    SET Status = 'Cancelled' 
                    WHERE RentalId = @RentalId AND Status = 'Pending'";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@RentalId", rentalId)
                };

                int rows = DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
                return rows > 0;
            }
            catch
            {
                return false;
            }
        }

        // ==========================================
        // TERMINER UNE LOCATION
        // ==========================================

        /// <summary>
        /// Terminer une location (Active → Completed)
        /// </summary>
        public static bool CompleteRental(int rentalId)
        {
            try
            {
                // 1. Récupérer la location
                Rental? rental = GetRentalById(rentalId);
                if (rental == null || rental.Status != "Active")
                    return false;

                // 2. Mettre à jour le statut de la location
                string updateRentalQuery = @"
                    UPDATE rentals 
                    SET Status = 'Completed' 
                    WHERE RentalId = @RentalId";

                MySqlParameter[] rentalParams = {
                    new MySqlParameter("@RentalId", rentalId)
                };

                // 3. Remettre la voiture disponible
                string updateCarQuery = @"
                    UPDATE cars 
                    SET Status = 'Available' 
                    WHERE CarId = @CarId";

                MySqlParameter[] carParams = {
                    new MySqlParameter("@CarId", rental.CarId)
                };

                int rows1 = DataAccess.DataAccess.ExecuteNonQuery(updateRentalQuery, rentalParams);
                int rows2 = DataAccess.DataAccess.ExecuteNonQuery(updateCarQuery, carParams);

                return rows1 > 0 && rows2 > 0;
            }
            catch
            {
                return false;
            }
        }

        // ==========================================
        // STATISTIQUES POUR L'EMPLOYÉ
        // ==========================================

        /// <summary>
        /// Nombre de demandes en attente
        /// </summary>
        public static int GetPendingRentalsCount()
        {
            string query = "SELECT COUNT(*) FROM rentals WHERE Status = 'Pending'";
            object? result = DataAccess.DataAccess.GetScalar(query);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        /// <summary>
        /// Nombre de locations actives
        /// </summary>
        public static int GetActiveRentalsCount()
        {
            string query = "SELECT COUNT(*) FROM rentals WHERE Status = 'Active'";
            object? result = DataAccess.DataAccess.GetScalar(query);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        /// <summary>
        /// Nombre de locations complétées aujourd'hui
        /// </summary>
        public static int GetCompletedTodayCount()
        {
            string query = @"
                SELECT COUNT(*) 
                FROM rentals 
                WHERE Status = 'Completed' 
                AND DATE(EndDate) = CURDATE()";

            object? result = DataAccess.DataAccess.GetScalar(query);
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}