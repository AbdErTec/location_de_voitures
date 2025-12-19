using System;

namespace location_de_voiture_.net.Shared.Models
{
    /// <summary>
    /// Modèle représentant un utilisateur
    /// </summary>
    public class User
    {
        public int UserId { get; set; }

        // Alias pour compatibilité éventuelle
        public int Id
        {
            get => UserId;
            set => UserId = value;
        }

        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public UserRole Role { get; set; } // "Admin", "Employee", "Client"

        public DateTime CreatedDate { get; set; }
        public string FullName => $"{FirstName} {LastName}";
    }

    public enum UserRole
    {
        Admin,
        Employee,
        Client
    }
}

