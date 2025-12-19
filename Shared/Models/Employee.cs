using System;

namespace location_de_voiture_.net.Shared.Models
    {
        /// <summary>
        /// Modèle représentant un employé
        /// </summary>
        public class Employee
        {
            public int EmployeeId { get; set; }
            public int UserId { get; set; }
            public DateTime HireDate { get; set; }
        }
    }
