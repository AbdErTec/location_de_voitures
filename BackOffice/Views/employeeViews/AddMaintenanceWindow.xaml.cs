using System;
using System.Data;
using System.Windows;
using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using location_de_voiture_.net.BackOffice.Services.employeeServices;
using location_de_voiture_.net.BackOffice.Services.sharedServices;

namespace location_de_voiture.BackOffice.Views.employeeViews
{
    public partial class AddMaintenanceWindow : Window
    {
        public AddMaintenanceWindow()
        {
            InitializeComponent();
            LoadCars();
            dpScheduledDate.SelectedDate = DateTime.Now.AddDays(7); // Par défaut dans 7 jours
        }

        /// <summary>
        /// Charge la liste des voitures
        /// </summary>
        private void LoadCars()
        {
            try
            {
                DataTable dt = CarService.GetAllCars();

                // Créer une liste d'objets pour le ComboBox
                var carList = new System.Collections.Generic.List<dynamic>();

                foreach (DataRow row in dt.Rows)
                {
                    carList.Add(new
                    {
                        CarId = Convert.ToInt32(row["CarId"]),
                        Display = $"{row["Brand"]} {row["Model"]} ({row["LicensePlate"]})"
                    });
                }

                cmbCar.ItemsSource = carList;

                if (carList.Count > 0)
                    cmbCar.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur de chargement : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Enregistrer l'entretien
        /// </summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (cmbCar.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez sélectionner un véhicule.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (dpScheduledDate.SelectedDate == null)
                {
                    MessageBox.Show("Veuillez sélectionner une date.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(txtMileage.Text, out int mileage) || mileage < 0)
                {
                    MessageBox.Show("Kilométrage invalide.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(txtCost.Text, out decimal cost) || cost < 0)
                {
                    MessageBox.Show("Coût invalide.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Créer l'objet Maintenance
                Maintenance maintenance = new Maintenance
                {
                    CarId = Convert.ToInt32(cmbCar.SelectedValue),
                    MaintenanceType = ((System.Windows.Controls.ComboBoxItem)cmbMaintenanceType.SelectedItem).Content.ToString() ?? "",
                    Description = txtDescription.Text,
                    ScheduledDate = dpScheduledDate.SelectedDate.Value,
                    Status = "Scheduled",
                    Cost = cost,
                    Mileage = mileage
                };

                // Enregistrer
                int resultRows = MaintenanceService.AddMaintenance(maintenance);

                if (resultRows > 0)
                {
                    // Mettre à jour le kilométrage de la voiture si fourni
                    if (mileage > 0)
                    {
                        MaintenanceService.UpdateCarMileage(maintenance.CarId, mileage);
                    }

                    MessageBox.Show(
                        "✅ Entretien planifié avec succès !",
                        "Succès",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "❌ Erreur lors de la planification.",
                        "Erreur",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Annuler
        /// </summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}