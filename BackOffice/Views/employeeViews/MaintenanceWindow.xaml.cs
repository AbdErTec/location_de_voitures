using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using location_de_voiture_.net.BackOffice.Services;
using location_de_voiture_.net.BackOffice.Services.employeeServices;

namespace location_de_voiture.BackOffice.Views.employeeViews
{
    public partial class MaintenanceWindow : Window
    {
        public MaintenanceWindow()
        {
            InitializeComponent();
            LoadData();
            LoadAlerts();
        }

        /// <summary>
        /// Charge les données selon le filtre
        /// </summary>
        private void LoadData()
        {
            try
            {
                DataTable dt;

                var selectedItem = (ComboBoxItem)cmbFilter.SelectedItem;
                string filter = selectedItem?.Content.ToString() ?? "Tous les entretiens";

                switch (filter)
                {
                    case "Planifiés":
                        dt = MaintenanceService.GetAllMaintenanceWithDetails();
                        dt.DefaultView.RowFilter = "Status = 'Scheduled'";
                        break;

                    case "Complétés":
                        dt = MaintenanceService.GetAllMaintenanceWithDetails();
                        dt.DefaultView.RowFilter = "Status = 'Completed'";
                        break;

                    case "En retard":
                        dt = MaintenanceService.GetOverdueMaintenance();
                        break;

                    default:
                        dt = MaintenanceService.GetAllMaintenanceWithDetails();
                        break;
                }

                dgMaintenance.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Charge les alertes
        /// </summary>
        private void LoadAlerts()
        {
            try
            {
                int upcomingCount = MaintenanceService.GetUpcomingMaintenanceCount(7);
                int overdueCount = MaintenanceService.GetOverdueMaintenanceCount();

                txtUpcomingCount.Text = upcomingCount.ToString();
                txtOverdueCount.Text = overdueCount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Ajouter un nouvel entretien
        /// </summary>
        private void BtnAddMaintenance_Click(object sender, RoutedEventArgs e)
        {
            AddMaintenanceWindow addWindow = new AddMaintenanceWindow();
            addWindow.ShowDialog();
            LoadData();
            LoadAlerts();
        }

        /// <summary>
        /// Voir les entretiens à venir
        /// </summary>
        private void BtnViewUpcoming_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataTable dt = MaintenanceService.GetUpcomingMaintenance(7);
                dgMaintenance.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Voir les entretiens en retard
        /// </summary>
        private void BtnViewOverdue_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataTable dt = MaintenanceService.GetOverdueMaintenance();
                dgMaintenance.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Marquer un entretien comme complété
        /// </summary>
        private void BtnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (dgMaintenance.SelectedItem == null)
            {
                MessageBox.Show("⚠️ Veuillez sélectionner un entretien.", "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                DataRowView row = (DataRowView)dgMaintenance.SelectedItem;
                int maintenanceId = Convert.ToInt32(row["MaintenanceId"]);
                string status = row["Status"].ToString() ?? "";

                if (status == "Completed")
                {
                    MessageBox.Show("Cet entretien est déjà complété.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Demander le coût réel
                string costInput = Microsoft.VisualBasic.Interaction.InputBox(
                    "Entrez le coût réel de l'entretien (MAD) :",
                    "Coût de l'entretien",
                    "0.00"
                );

                if (string.IsNullOrEmpty(costInput))
                    return;

                if (!decimal.TryParse(costInput, out decimal actualCost))
                {
                    MessageBox.Show("Montant invalide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                bool success = MaintenanceService.CompleteMaintenance(maintenanceId, actualCost);

                if (success)
                {
                    MessageBox.Show("✅ Entretien marqué comme complété !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                    LoadAlerts();
                }
                else
                {
                    MessageBox.Show("❌ Erreur lors de la mise à jour.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Actualiser les données
        /// </summary>
        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            LoadAlerts();
            MessageBox.Show("✅ Données actualisées !", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Fermer la fenêtre
        /// </summary>
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Changement de filtre
        /// </summary>
        private void CmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgMaintenance != null)
                LoadData();
        }
    }
}