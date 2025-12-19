using location_de_voiture_.net.BackOffice.Services;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using location_de_voiture_.net.BackOffice.Services.adminServices;

namespace location_de_voiture.BackOffice.Views.adminViews
{
    public partial class DashboardView : Page
    {
        private DispatcherTimer _refreshTimer;

        public DashboardView()
        {
            InitializeComponent();

            LoadStats();

            // Configurer le timer pour rafraîchir automatiquement toutes les 30 secondes
            _refreshTimer = new DispatcherTimer();
            _refreshTimer.Interval = TimeSpan.FromSeconds(30);
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadStats();
        }

        /// <summary>
        /// Charge toutes les statistiques du dashboard
        /// </summary>
        private void LoadStats()
        {
            try
            {
               
                TxtTotalCars.Text = DashboardService.GetTotalCarsCount().ToString();
                TxtTotalClients.Text = 
                    DashboardService.GetTotalClientsCount().ToString();
               
                TxtNewClients.Text = DashboardService.GetNewClientsLast30Days().ToString();

             
                decimal avgDuration = DashboardService.GetAverageRentalDuration();
                TxtAvgDuration.Text = $"{avgDuration:N1} jours";

                decimal avgPrice = DashboardService.GetAverageRentalPrice();
                TxtAvgPrice.Text = $"{avgPrice:N2} MAD";

                decimal totalRevenue = DashboardService.GetTotalRevenue();
                TxtTotalRevenue.Text = $"{totalRevenue:N2} MAD";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur lors du chargement du dashboard :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Nettoyage lors de la fermeture de la page
        /// </summary>
        ~DashboardView()
        {
            if (_refreshTimer != null)
            {
                _refreshTimer.Stop();
                _refreshTimer = null;
            }
        }
    }
}