using location_de_voiture_.net.BackOffice.DataAccess;
using location_de_voiture_.net.Shared.Models;
using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace location_de_voiture_.net.BackOffice.Services.employeeServices
{
    public static class PaymentService
    {
        // ==========================================
        // AJOUTER UN PAIEMENT
        // ==========================================

        /// <summary>
        /// Enregistrer un nouveau paiement
        /// </summary>
        public static int AddPayment(Payment payment)
        {
            string query = @"
                INSERT INTO payments (RentalId, Amount, PaymentDate, PaymentMethod, PaymentStatus, Notes)
                VALUES (@RentalId, @Amount, @PaymentDate, @PaymentMethod, @PaymentStatus, @Notes)";

            MySqlParameter[] parameters = {
                new MySqlParameter("@RentalId", payment.RentalId),
                new MySqlParameter("@Amount", payment.Amount),
                new MySqlParameter("@PaymentDate", payment.PaymentDate),
                new MySqlParameter("@PaymentMethod", payment.PaymentMethod),
                new MySqlParameter("@PaymentStatus", payment.PaymentStatus),
                new MySqlParameter("@Notes", payment.Notes ?? (object)DBNull.Value)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        // ==========================================
        // RÉCUPÉRER LES PAIEMENTS
        // ==========================================

        /// <summary>
        /// Récupère tous les paiements d'une location
        /// </summary>
        public static DataTable GetPaymentsByRentalId(int rentalId)
        {
            string query = @"
                SELECT PaymentId, RentalId, Amount, PaymentDate, 
                       PaymentMethod, PaymentStatus, Notes
                FROM payments
                WHERE RentalId = @RentalId
                ORDER BY PaymentDate DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@RentalId", rentalId)
            };

            return DataAccess.DataAccess.GetDataTable(query, parameters);
        }

        /// <summary>
        /// Récupère tous les paiements avec détails de location
        /// </summary>
        public static DataTable GetAllPaymentsWithDetails()
        {
            string query = @"
                SELECT 
                    p.PaymentId,
                    p.RentalId,
                    p.Amount,
                    p.PaymentDate,
                    p.PaymentMethod,
                    p.PaymentStatus,
                    p.Notes,
                    CONCAT(u.FirstName, ' ', u.LastName) AS ClientName,
                    CONCAT(c.Brand, ' ', c.Model) AS CarInfo,
                    r.TotalPrice AS RentalTotal
                FROM payments p
                INNER JOIN rentals r ON p.RentalId = r.RentalId
                INNER JOIN clients cl ON r.ClientId = cl.ClientId
                INNER JOIN users u ON cl.UserId = u.UserId
                INNER JOIN cars c ON r.CarId = c.CarId
                ORDER BY p.PaymentDate DESC";

            return DataAccess.DataAccess.GetDataTable(query);
        }

        // ==========================================
        // CALCULS ET STATISTIQUES
        // ==========================================

        /// <summary>
        /// Calcule le montant total payé pour une location
        /// </summary>
        public static decimal GetTotalPaidForRental(int rentalId)
        {
            string query = @"
                SELECT COALESCE(SUM(Amount), 0) 
                FROM payments 
                WHERE RentalId = @RentalId 
                AND PaymentStatus = 'Completed'";

            MySqlParameter[] parameters = {
                new MySqlParameter("@RentalId", rentalId)
            };

            object? result = DataAccess.DataAccess.GetScalar(query, parameters);
            return result != null ? Convert.ToDecimal(result) : 0;
        }

        /// <summary>
        /// Calcule le montant restant à payer pour une location
        /// </summary>
        public static decimal GetRemainingBalance(int rentalId)
        {
            // 1. Récupérer le montant total de la location
            Rental? rental = RentalService.GetRentalById(rentalId);
            if (rental == null)
                return 0;

            // 2. Calculer le montant payé
            decimal totalPaid = GetTotalPaidForRental(rentalId);

            // 3. Retourner le solde restant
            return rental.TotalAmount - totalPaid;
        }

        /// <summary>
        /// Vérifie si une location est entièrement payée
        /// </summary>
        public static bool IsFullyPaid(int rentalId)
        {
            decimal remaining = GetRemainingBalance(rentalId);
            return remaining <= 0;
        }

        /// <summary>
        /// Récupère le total des paiements d'aujourd'hui
        /// </summary>
        public static decimal GetTodayPaymentsTotal()
        {
            string query = @"
                SELECT COALESCE(SUM(Amount), 0) 
                FROM payments 
                WHERE DATE(PaymentDate) = CURDATE() 
                AND PaymentStatus = 'Completed'";

            object? result = DataAccess.DataAccess.GetScalar(query);
            return result != null ? Convert.ToDecimal(result) : 0;
        }

        // ==========================================
        // MISE À JOUR ET SUPPRESSION
        // ==========================================

        /// <summary>
        /// Mettre à jour un paiement
        /// </summary>
        public static int UpdatePayment(Payment payment)
        {
            string query = @"
                UPDATE payments
                SET Amount = @Amount,
                    PaymentMethod = @PaymentMethod,
                    PaymentStatus = @PaymentStatus,
                    Notes = @Notes
                WHERE PaymentId = @PaymentId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@PaymentId", payment.PaymentId),
                new MySqlParameter("@Amount", payment.Amount),
                new MySqlParameter("@PaymentMethod", payment.PaymentMethod),
                new MySqlParameter("@PaymentStatus", payment.PaymentStatus),
                new MySqlParameter("@Notes", payment.Notes ?? (object)DBNull.Value)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }

        /// <summary>
        /// Supprimer un paiement
        /// </summary>
        public static int DeletePayment(int paymentId)
        {
            string query = "DELETE FROM payments WHERE PaymentId = @PaymentId";

            MySqlParameter[] parameters = {
                new MySqlParameter("@PaymentId", paymentId)
            };

            return DataAccess.DataAccess.ExecuteNonQuery(query, parameters);
        }
    }
}