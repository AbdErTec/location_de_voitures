using location_de_voiture_.net.BackOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace location_de_voiture_.net.BackOffice.Services.employeeServices
{
    public static class MaintenanceService
    {
        // ==========================================
        // GESTION DES ENTRETIENS
        // ==========================================

        /// <summary>
        /// Ajouter un entretien planifié
        /// </summary>
        public static int AddMaintenance(Maintenance maintenance)
        {
            string query = @"
                INSERT INTO maintenance (CarId, MaintenanceType, Description, ScheduledDate, 
                                        Status, Cost, Mileage)
                VALUES (@CarId, @MaintenanceType, @Description, @ScheduledDate, 
                        @Status, @Cost, @Mileage)";

            MySqlParameter[] parameters = {
                new MySqlParameter("@CarId", maintenance.CarId),
                new MySqlParameter("@MaintenanceType", maintenance.MaintenanceType),
                new MySqlParameter("@Description", maintenance.Description ?? (object)DBNull.Value),
                new MySqlParameter("@ScheduledDate", maintenance.ScheduledDate),
                new MySqlParameter("@Status", maintenance.Status),
                new MySqlParameter("@Cost", maintenance.Cost),
                new MySqlParameter("@Mileage", maintenance.Mileage)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Récupère tous les entretiens avec détails des voitures
        /// </summary>
        public static DataTable GetAllMaintenanceWithDetails()
        {
            string query = @"
                SELECT 
                    m.MaintenanceId,
                    m.CarId,
                    CONCAT(c.Brand, ' ', c.Model, ' (', c.LicensePlate, ')') AS CarInfo,
                    m.MaintenanceType,
                    m.Description,
                    m.ScheduledDate,
                    m.CompleteDate,
                    m.Status,
                    m.Cost,
                    m.Mileage,
                    m.CreatedDate
                FROM maintenance m
                INNER JOIN cars c ON m.CarId = c.CarId
                ORDER BY m.ScheduledDate ASC";

            return DataAccess.DataAccess.GetDataTable(query);
        }

        /// <summary>
        /// Récupère les entretiens d'une voiture
        /// </summary>
        public static DataTable GetMaintenanceByCarId(int carId)
        {
            string query = @"
                SELECT MaintenanceId, MaintenanceType, Description, ScheduledDate,
                       CompleteDate, Status, Cost, Mileage
                FROM maintenance
                WHERE CarId = @CarId
                ORDER BY ScheduledDate DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@CarId", carId)
            };

            return DataAccess.DataAccess.GetDataTable(query, parameters);
        }

        /// <summary>
        /// Marquer un entretien comme complété
        /// </summary>
        public static bool CompleteMaintenance(int maintenanceId, decimal actualCost)
        {
            try
            {
                string query = @"
                    UPDATE maintenance
                    SET Status = 'Completed',
                        CompleteDate = NOW(),
                        Cost = @Cost
                    WHERE MaintenanceId = @MaintenanceId";

                MySqlParameter[] parameters = {
                    new MySqlParameter("@MaintenanceId", maintenanceId),
                    new MySqlParameter("@Cost", actualCost)
                };

                int rows = DataAccess.DataAccess.ExecuteNonQuery(query, parameters);

                if (rows > 0)
                {
                    // Mettre à jour la date de dernier entretien de la voiture
                    UpdateCarLastMaintenance(maintenanceId);
                }

                return rows > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Met à jour la date de dernier entretien de la voiture
        /// </summary>
        private static void UpdateCarLastMaintenance(int maintenanceId)
        {
            string query = @"
                UPDATE cars c
                INNER JOIN maintenance m ON c.CarId = m.CarId
                SET c.LastMaintenanceDate = m.CompleteDate
                WHERE m.MaintenanceId = @MaintenanceId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@MaintenanceId", maintenanceId)
            };

            DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        // ==========================================
        // ALERTES ET NOTIFICATIONS
        // ==========================================

        /// <summary>
        /// Récupère les entretiens urgents (dans les 7 prochains jours)
        /// </summary>
        public static DataTable GetUpcomingMaintenance(int days = 7)
        {
            string query = @"
                SELECT 
                    m.MaintenanceId,
                    CONCAT(c.Brand, ' ', c.Model, ' (', c.LicensePlate, ')') AS CarInfo,
                    m.MaintenanceType,
                    m.ScheduledDate,
                    DATEDIFF(m.ScheduledDate, CURDATE()) AS DaysRemaining
                FROM maintenance m
                INNER JOIN cars c ON m.CarId = c.CarId
                WHERE m.Status = 'Scheduled'
                AND m.ScheduledDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL @Days DAY)
                ORDER BY m.ScheduledDate ASC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@Days", days)
            };

            return DataAccess.DataAccess.GetDataTable(query, parameters);
        }

        /// <summary>
        /// Compte les entretiens urgents
        /// </summary>
        public static int GetUpcomingMaintenanceCount(int days = 7)
        {
            string query = @"
                SELECT COUNT(*) 
                FROM maintenance
                WHERE Status = 'Scheduled'
                AND ScheduledDate BETWEEN CURDATE() AND DATE_ADD(CURDATE(), INTERVAL @Days DAY)";

            MySqlParameter[] parameters = {
                new MySqlParameter("@Days", days)
            };

            object? result = DataAccess.DataAccess.GetScalar(query, parameters);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        /// <summary>
        /// Récupère les entretiens en retard
        /// </summary>
        public static DataTable GetOverdueMaintenance()
        {
            string query = @"
                SELECT 
                    m.MaintenanceId,
                    CONCAT(c.Brand, ' ', c.Model, ' (', c.LicensePlate, ')') AS CarInfo,
                    m.MaintenanceType,
                    m.ScheduledDate,
                    DATEDIFF(CURDATE(), m.ScheduledDate) AS DaysOverdue
                FROM maintenance m
                INNER JOIN cars c ON m.CarId = c.CarId
                WHERE m.Status = 'Scheduled'
                AND m.ScheduledDate < CURDATE()
                ORDER BY m.ScheduledDate ASC";

            return DataAccess.DataAccess.GetDataTable(query);
        }

        /// <summary>
        /// Compte les entretiens en retard
        /// </summary>
        public static int GetOverdueMaintenanceCount()
        {
            string query = @"
                SELECT COUNT(*) 
                FROM maintenance
                WHERE Status = 'Scheduled'
                AND ScheduledDate < CURDATE()";

            object? result = DataAccess.DataAccess.GetScalar(query);
            return result != null ? Convert.ToInt32(result) : 0;
        }

        // ==========================================
        // MISE À JOUR DU KILOMÉTRAGE
        // ==========================================

        /// <summary>
        /// Met à jour le kilométrage d'une voiture
        /// </summary>
        public static int UpdateCarMileage(int carId, int mileage)
        {
            string query = "UPDATE cars SET Mileage = @Mileage WHERE CarId = @CarId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@CarId", carId),
                new MySqlParameter("@Mileage", mileage)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Vérifie si une voiture nécessite un entretien basé sur le kilométrage
        /// </summary>
        public static bool NeedsMileageBasedMaintenance(int carId, int interval = 5000)
        {
            string query = @"
                SELECT c.Mileage, COALESCE(MAX(m.Mileage), 0) AS LastMaintenanceMileage
                FROM cars c
                LEFT JOIN maintenance m ON c.CarId = m.CarId AND m.Status = 'Completed'
                WHERE c.CarId = @CarId
                GROUP BY c.CarId, c.Mileage";

            MySqlParameter[] parameters = {
                new MySqlParameter("@CarId", carId)
            };

            DataTable dt = DataAccess.DataAccess.GetDataTable(query, parameters);

            if (dt.Rows.Count > 0)
            {
                int currentMileage = Convert.ToInt32(dt.Rows[0]["Mileage"]);
                int lastMaintenance = Convert.ToInt32(dt.Rows[0]["LastMaintenanceMileage"]);

                return (currentMileage - lastMaintenance) >= interval;
            }

            return false;
        }
    }
}