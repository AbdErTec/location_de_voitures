using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Views.sharedViews;
using System.Windows;
using location_de_voiture_.net.BackOffice.Services;
using location_de_voiture_.net.BackOffice.Services.SharedServices;

namespace location_de_voiture_.net.BackOffice
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Ensure initial admin exists
            try
            {
                UserService.CreateInitialAdmin();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to create admin: {ex.Message}");
            }
            // Show login window (non-modal)
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}