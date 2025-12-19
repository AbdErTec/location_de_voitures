using location_de_voiture_.net.Shared.Models;
using System.Windows;
using location_de_voiture_.net.BackOffice;
using location_de_voiture.BackOffice.Views.adminViews;
using location_de_voiture.BackOffice.Views.employeeViews; // Add your employee views namespace

namespace location_de_voiture.BackOffice
{
    public partial class MainWindow : Window
    {
        private User _currentUser;

        public MainWindow()
        {
            InitializeComponent();

            // Récupérer l'utilisateur connecté
            if (App.Current.Properties["LoggedInUser"] is User user)
            {
                _currentUser = user;

                // Change window title based on role
                if (user.Role == UserRole.Admin)
                    this.Title = $"Administration - Bienvenue {user.FullName}";
                else if (user.Role == UserRole.Employee)
                    this.Title = $"Employé - Bienvenue {user.FullName}";

                // Navigate to default dashboard based on role
                if (user.Role == UserRole.Admin)
                    MainFrame.Navigate(new DashboardView()); // Admin dashboard
                else if (user.Role == UserRole.Employee)
                    MainFrame.Navigate(new EmployeeDashboard()); // Employee dashboard
            }
        }

        // Admin buttons
        private void BtnDashboard_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role == UserRole.Admin)
                MainFrame.Navigate(new DashboardView());
            else if (_currentUser.Role == UserRole.Employee)
                MainFrame.Navigate(new EmployeeDashboard());
        }

        private void BtnCars_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role == UserRole.Admin)
                MainFrame.Navigate(new CarsView());
            // optionally hide/disable for employees
        }

        private void BtnEmployees_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role == UserRole.Admin)
                MainFrame.Navigate(new EmployeesView());
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role == UserRole.Admin)
                MainFrame.Navigate(new ClientsView());
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.Role == UserRole.Admin)
                MainFrame.Navigate(new ExportView());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter ?",
                "Déconnexion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                App.Current.Properties.Remove("LoggedInUser");

                // Restart app
                System.Diagnostics.Process.Start(
                    System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);

                Application.Current.Shutdown(); // Make sure old process exits
            }
        }
    }
}
