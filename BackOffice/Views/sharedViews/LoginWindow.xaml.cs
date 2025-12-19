using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using System.Windows;
using location_de_voiture_.net.BackOffice.Services.SharedServices;
using location_de_voiture.BackOffice;
using location_de_voiture.BackOffice.Views.employeeViews;

namespace location_de_voiture_.net.BackOffice.Views.sharedViews
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string email = TxtEmail.Text.Trim();
            string password = TxtPassword.Password.Trim();
            Console.WriteLine("Password in controller: " + password);

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            User? user = UserService.Login(email, password);

            if (user == null)
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Store the logged-in user
            App.Current.Properties["LoggedInUser"] = user;

            // Open main window based on role
            if (user.Role == UserRole.Admin)
            {
                MainWindow main = new MainWindow();
                Application.Current.MainWindow = main;
                main.Show();
            }
            else if (user.Role == UserRole.Employee)
            {
                EmployeeDashboard e_dashboard = new EmployeeDashboard();
                Application.Current.MainWindow = e_dashboard;
                e_dashboard.Show();
                // TODO: Open employee window
            }
            else
            {
                MessageBox.Show($"Rôle '{user.Role}' non reconnu. Accès refusé.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
                return;
            }

            // Close login window
            this.Close();
        }
    }
}