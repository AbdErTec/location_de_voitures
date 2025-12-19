using System;
using System.Data;
using System.Windows;
using System.Windows.Threading;
using location_de_voiture_.net.BackOffice;
using location_de_voiture_.net.BackOffice.Services;
using location_de_voiture_.net.BackOffice.Services.employeeServices;
using location_de_voiture_.net.BackOffice.Utils;

namespace location_de_voiture.BackOffice.Views.employeeViews
{
    public partial class EmployeeDashboard : Window
    {
        private DispatcherTimer _timer;

        public EmployeeDashboard()
        {
            InitializeComponent();
            InitializeTimer();
            LoadAllData();
        }

        // ==========================================
        // INITIALISATION
        // ==========================================

        /// <summary>
        /// Initialise le timer pour afficher l'heure en temps réel
        /// </summary>
        private void InitializeTimer()
        {
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            _timer.Start();
            UpdateDateTime();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            UpdateDateTime();
        }

        private void UpdateDateTime()
        {
            txtDateTime.Text = DateTime.Now.ToString("dddd dd MMMM yyyy - HH:mm:ss");
        }

        // ==========================================
        // CHARGEMENT DES DONNÉES
        // ==========================================

        /// <summary>
        /// Charge toutes les données du dashboard
        /// </summary>
        private void LoadAllData()
        {
            try
            {
                LoadStatistics();
                LoadPendingRentals();
                LoadActiveRentals();
                LoadAllRentals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur lors du chargement des données :\n{ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Charge les statistiques (cards du haut)
        /// </summary>
        private void LoadStatistics()
        {
            txtPendingCount.Text = RentalService.GetPendingRentalsCount().ToString();
            txtActiveCount.Text = RentalService.GetActiveRentalsCount().ToString();
            txtCompletedTodayCount.Text = RentalService.GetCompletedTodayCount().ToString();
        }

        /// <summary>
        /// Charge les demandes en attente
        /// </summary>
        private void LoadPendingRentals()
        {
            DataTable dt = RentalService.GetPendingRentals();
            dgPendingRentals.ItemsSource = dt.DefaultView;
        }

        /// <summary>
        /// Charge les locations actives
        /// </summary>
        private void LoadActiveRentals()
        {
            DataTable dt = RentalService.GetActiveRentals();
            dgActiveRentals.ItemsSource = dt.DefaultView;
        }

        /// <summary>
        /// Charge toutes les locations
        /// </summary>
        private void LoadAllRentals()
        {
            DataTable dt = RentalService.GetAllRentals();
            dgAllRentals.ItemsSource = dt.DefaultView;
        }

        // ==========================================
        // BOUTON ACTUALISER
        // ==========================================

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadAllData();
            MessageBox.Show(
                "✅ Données actualisées !",
                "Actualisation",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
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
                Application.Current.Shutdown(); // Make sure old process exits
                

                // Restart app
                System.Diagnostics.Process.Start(
                    System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName);
            }
        }

        // ==========================================
        // GESTION DES DEMANDES EN ATTENTE
        // ==========================================

        /// <summary>
        /// Valider une demande de location
        /// </summary>
        /// <summary>
        /// Valider une demande de location
        /// </summary>
        private void BtnApprove_Click(object sender, RoutedEventArgs e)
        {
            if (dgPendingRentals.SelectedItem == null)
            {
                MessageBox.Show(
                    "⚠️ Veuillez sélectionner une demande à valider.",
                    "Attention",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            try
            {
                DataRowView row = (DataRowView)dgPendingRentals.SelectedItem;
                int rentalId = Convert.ToInt32(row["RentalId"]);
                string clientName = row["ClientName"].ToString() ?? "";
                string carInfo = $"{row["CarBrand"]} {row["CarModel"]}";

                var result = MessageBox.Show(
                    $"Voulez-vous valider cette demande ?\n\n" +
                    $"Client : {clientName}\n" +
                    $"Voiture : {carInfo}\n" +
                    $"Début : {Convert.ToDateTime(row["StartDate"]):dd/MM/yyyy}\n" +
                    $"Fin : {Convert.ToDateTime(row["EndDate"]):dd/MM/yyyy}",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    Console.WriteLine(rentalId);
                    bool success = RentalService.ApproveRental(rentalId);

                    if (success)
                    {
                        // ✅ VALIDATION RÉUSSIE → GÉNÉRER LE BON AUTOMATIQUEMENT

                        // Demander où sauvegarder le PDF
                        Microsoft.Win32.SaveFileDialog saveDialog = new Microsoft.Win32.SaveFileDialog
                        {
                            Filter = "PDF Files (*.pdf)|*.pdf",
                            FileName = $"Bon_Location_{rentalId}_{clientName}_{DateTime.Now:yyyyMMdd}.pdf",
                            Title = "Enregistrer le bon de location"
                        };

                        if (saveDialog.ShowDialog() == true)
                        {
                            bool pdfSuccess = PdfGenerator.GenerateRentalReceipt(rentalId, saveDialog.FileName);

                            if (pdfSuccess)
                            {
                                var openResult = MessageBox.Show(
                                    $"✅ Demande validée avec succès !\n" +
                                    $"La voiture est maintenant louée.\n\n" +
                                    $"📄 Bon de location généré :\n{saveDialog.FileName}\n\n" +
                                    $"Voulez-vous ouvrir le fichier ?",
                                    "Succès",
                                    MessageBoxButton.YesNo,
                                    MessageBoxImage.Information
                                );

                                if (openResult == MessageBoxResult.Yes)
                                {
                                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                    {
                                        FileName = saveDialog.FileName,
                                        UseShellExecute = true
                                    });
                                }
                            }
                            else
                            {
                                MessageBox.Show(
                                    "⚠️ Location validée, mais erreur lors de la génération du PDF.",
                                    "Avertissement",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Warning
                                );
                            }
                        }
                        else
                        {
                            // L'utilisateur a annulé la sauvegarde, mais la location est validée
                            MessageBox.Show(
                                "✅ Demande validée avec succès !\n" +
                                "La voiture est maintenant louée.\n\n" +
                                "⚠️ Le bon n'a pas été généré (sauvegarde annulée).",
                                "Succès",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information
                            );
                        }

                        LoadAllData(); // Actualiser toutes les données
                    }
                    else
                    {
                        MessageBox.Show(
                            "❌ Erreur lors de la validation de la demande.",
                            "Erreur",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur : {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Refuser une demande de location
        /// </summary>
        private void BtnReject_Click(object sender, RoutedEventArgs e)
        {
            if (dgPendingRentals.SelectedItem == null)
            {
                MessageBox.Show(
                    "⚠️ Veuillez sélectionner une demande à refuser.",
                    "Attention",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            try
            {
                DataRowView row = (DataRowView)dgPendingRentals.SelectedItem;
                int rentalId = Convert.ToInt32(row["RentalId"]);
                string clientName = row["ClientName"].ToString() ?? "";

                var result = MessageBox.Show(
                    $"Voulez-vous refuser cette demande ?\n\nClient : {clientName}",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.Yes)
                {
                    bool success = RentalService.RejectRental(rentalId);

                    if (success)
                    {
                        MessageBox.Show(
                            "✅ Demande refusée.",
                            "Succès",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                        );
                        LoadAllData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "❌ Erreur lors du refus de la demande.",
                            "Erreur",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur : {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        /// <summary>
        /// Générer un bon de location en PDF (à implémenter)
        /// </summary>
        /// <summary>
        /// Régénérer un bon de location (pour les locations actives)
        /// </summary>
        private void BtnGeneratePdf_Click(object sender, RoutedEventArgs e)
        {
            // Vérifier d'abord l'onglet actif
            var selectedTab = tabControl.SelectedIndex;
            DataRowView? row = null;

            if (selectedTab == 0) // Onglet Demandes en attente
            {
                if (dgPendingRentals.SelectedItem != null)
                    row = (DataRowView)dgPendingRentals.SelectedItem;
            }
            else if (selectedTab == 1) // Onglet Locations actives
            {
                if (dgActiveRentals.SelectedItem != null)
                    row = (DataRowView)dgActiveRentals.SelectedItem;
            }

            if (row == null)
            {
                MessageBox.Show(
                    "⚠️ Veuillez sélectionner une location.",
                    "Attention",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            try
            {
                int rentalId = Convert.ToInt32(row["RentalId"]);
                string clientName = row["ClientName"].ToString() ?? "";

                // Demander où sauvegarder le PDF
                Microsoft.Win32.SaveFileDialog saveDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PDF Files (*.pdf)|*.pdf",
                    FileName = $"Bon_Location_{rentalId}_{clientName}_{DateTime.Now:yyyyMMdd}.pdf",
                    Title = "Enregistrer le bon de location"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    bool success = PdfGenerator.GenerateRentalReceipt(rentalId, saveDialog.FileName);

                    if (success)
                    {
                        var result = MessageBox.Show(
                            $"✅ Bon de location généré avec succès !\n\n{saveDialog.FileName}\n\nVoulez-vous ouvrir le fichier ?",
                            "Succès",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Information
                        );

                        if (result == MessageBoxResult.Yes)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = saveDialog.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                    else
                    {
                        MessageBox.Show(
                            "❌ Erreur lors de la génération du PDF.",
                            "Erreur",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur : {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        // ==========================================
        // GESTION DES LOCATIONS ACTIVES
        // ==========================================

        /// <summary>
        /// Terminer une location active
        /// </summary>
        private void BtnComplete_Click(object sender, RoutedEventArgs e)
        {
            if (dgActiveRentals.SelectedItem == null)
            {
                MessageBox.Show(
                    "⚠️ Veuillez sélectionner une location à terminer.",
                    "Attention",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            try
            {
                DataRowView row = (DataRowView)dgActiveRentals.SelectedItem;
                int rentalId = Convert.ToInt32(row["RentalId"]);
                string clientName = row["ClientName"].ToString() ?? "";
                string carInfo = $"{row["CarBrand"]} {row["CarModel"]} ({row["LicensePlate"]})";

                var result = MessageBox.Show(
                    $"Terminer cette location ?\n\n" +
                    $"Client : {clientName}\n" +
                    $"Voiture : {carInfo}\n\n" +
                    $"La voiture sera remise en statut 'Disponible'.",
                    "Confirmation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result == MessageBoxResult.Yes)
                {
                    bool success = RentalService.CompleteRental(rentalId);

                    if (success)
                    {
                        MessageBox.Show(
                            "✅ Location terminée avec succès !\nLa voiture est de nouveau disponible.",
                            "Succès",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information
                        );
                        LoadAllData();
                    }
                    else
                    {
                        MessageBox.Show(
                            "❌ Erreur lors de la finalisation de la location.",
                            "Erreur",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur : {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        // ==========================================
        // NETTOYAGE
        // ==========================================

        protected override void OnClosed(EventArgs e)
        {
            _timer?.Stop();
            base.OnClosed(e);
        }
        /// <summary>
        /// Ouvrir la fenêtre de gestion des paiements
        /// </summary>
        private void BtnManagePayments_Click(object sender, RoutedEventArgs e)
        {
            if (dgActiveRentals.SelectedItem == null)
            {
                MessageBox.Show(
                    "⚠️ Veuillez sélectionner une location.",
                    "Attention",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                );
                return;
            }

            try
            {
                DataRowView row = (DataRowView)dgActiveRentals.SelectedItem;
                int rentalId = Convert.ToInt32(row["RentalId"]);

                // Ouvrir la fenêtre de paiement
                PaymentWindow paymentWindow = new PaymentWindow(rentalId);
                paymentWindow.ShowDialog();

                // Rafraîchir après fermeture
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Erreur : {ex.Message}",
                    "Erreur",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }
        /// <summary>
        /// Ouvrir la fenêtre de gestion des entretiens
        /// </summary>
        private void BtnMaintenance_Click(object sender, RoutedEventArgs e)
        {
            MaintenanceWindow maintenanceWindow = new MaintenanceWindow();
            maintenanceWindow.ShowDialog();
        }
    }

}