using location_de_voiture_.net.BackOffice.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using CarRentalSystem.BackOffice.Services.AdminServices;
using location_de_voiture_.net.BackOffice.Services.adminServices;
using location_de_voiture_.net.BackOffice.Services.adminServices;
using location_de_voiture_.net.BackOffice.Services.sharedServices;

namespace location_de_voiture.BackOffice.Views.adminViews
{
    public partial class ExportView : Page
    {
        public ExportView()
        {
            InitializeComponent();
        }

        // ==================== EXPORT CSV ====================
        private void BtnExport_Click(object sender, RoutedEventArgs e)
        {
            if (CmbExportType.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un type de données à exporter.",
                    "Export CSV", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string exportType = ((ComboBoxItem)CmbExportType.SelectedItem).Tag.ToString();

            switch (exportType)
            {
                case "Cars":
                    ImportExportService.ExportCars();
                    break;
                case "Clients":
                    ImportExportService.ExportClients();
                    break;
                case "Employees":
                    ImportExportService.ExportEmployees();
                    break;
                default:
                    MessageBox.Show("Type d'export non reconnu.",
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
            }
        }

        // ==================== EXPORT EXCEL ====================
        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            if (CmbExportType.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un type de données à exporter.",
                    "Export Excel", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string exportType = ((ComboBoxItem)CmbExportType.SelectedItem).Tag.ToString();

            switch (exportType)
            {
                case "Cars":
                    ImportExportService.ExportToExcel(
                        CarService.GetAllCars(),
                        $"Voitures_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                    break;
                case "Clients":
                    ImportExportService.ExportToExcel(
                        ClientService.GetAllClients(),
                        $"Clients_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                    break;
                case "Employees":
                    ImportExportService.ExportToExcel(
                        EmployeeService.GetAllEmployees(),
                        $"Employes_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                    break;
                default:
                    MessageBox.Show("Type d'export non reconnu.",
                        "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    break;
            }
        }

    }
}