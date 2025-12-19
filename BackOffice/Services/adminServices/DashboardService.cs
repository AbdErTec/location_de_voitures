using System;
using System.Data;
using location_de_voiture_.net.BackOffice.DataAccess;

namespace location_de_voiture_.net.BackOffice.Services.adminServices
{
    public static class DashboardService
    {
        private static int ToIntSafe(object scalar)
        {
            if (scalar == null || scalar == DBNull.Value)
                return 0;
            if (scalar is long l) return (int)l;
            if (scalar is int i) return i;
            if (scalar is decimal d) return Convert.ToInt32(d);
            if (scalar is string s && int.TryParse(s, out var parsed)) return parsed;
            return Convert.ToInt32(scalar);
        }

        private static decimal ToDecimalSafe(object scalar)
        {
            if (scalar == null || scalar == DBNull.Value)
                return 0m;
            return Convert.ToDecimal(scalar);
        }

      
        public static int GetTotalCarsCount()
        {
            string query = "SELECT COUNT(*) FROM cars";
            return ToIntSafe(DataAccess.DataAccess.GetScalar(query));
        }

       
        public static int GetTotalClientsCount()
        {
            string query = "SELECT COUNT(*) FROM clients";
            return ToIntSafe(DataAccess.DataAccess.GetScalar(query));
        }

        public static int GetTotalEmployeesCount()
        {
            string query = "SELECT COUNT(*) FROM employees";
            return ToIntSafe(DataAccess.DataAccess.GetScalar(query));
        }

      
        public static decimal GetTotalRevenue()
        {
            string query = @"
                SELECT COALESCE(SUM(TotalPrice), 0) 
                FROM rentals 
                WHERE Status IN ('Completed', 'Active')";
            return ToDecimalSafe(DataAccess.DataAccess.GetScalar(query));
        }

       
        public static int GetTotalRentalsCount()
        {
            string query = "SELECT COUNT(*) FROM rentals";
            return ToIntSafe(DataAccess.DataAccess.GetScalar(query));
        }

        
        public static int GetNewClientsLast30Days()
        {
            string query = @"
                SELECT COUNT(*) FROM clients c 
                INNER JOIN users u ON u.UserId = c.UserId 
                WHERE u.CreatedDate >= DATE_SUB(CURRENT_DATE(), INTERVAL 30 DAY)";
            return ToIntSafe(DataAccess.DataAccess.GetScalar(query));
        }

        public static decimal GetAverageRentalDuration()
        {
            string query = @"
                SELECT COALESCE(AVG(DATEDIFF(EndDate, StartDate)), 0) 
                FROM rentals 
                WHERE Status IN ('Completed', 'Active')";
            return ToDecimalSafe(DataAccess.DataAccess.GetScalar(query));
        }

        
        public static decimal GetAverageRentalPrice()
        {
            string query = @"
                SELECT COALESCE(AVG(TotalPrice), 0) 
                FROM rentals 
                WHERE Status IN ('Completed', 'Active')";
            return ToDecimalSafe(DataAccess.DataAccess.GetScalar(query));
        }
    }
}