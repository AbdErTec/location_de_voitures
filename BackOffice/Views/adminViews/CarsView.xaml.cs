using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using location_de_voiture_.net.BackOffice.Services.sharedServices;
using location_de_voiture_.net.Shared.Models;

namespace location_de_voiture.BackOffice.Views.adminViews
{
    public partial class CarsView : Page
    {
        private DataTable carsData;
        private DataView carsView;

        private int currentPage = 1;
        private int pageSize = 10;
        private int totalPages = 1;

        public CarsView()
        {
            InitializeComponent();
            Loaded += CarsView_Loaded;
        }

        private void CarsView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCars();
        }

        private void LoadCars()
        {
            try
            {
                carsData = CarService.GetAllCars();
                if (carsData != null && carsData.Rows.Count > 0)
                {
                    carsView = carsData.DefaultView;
                    ApplyFilterAndSearch();
                }
                else
                {
                    carsView = null;
                    DgCars.ItemsSource = null;
                    TxtPageInfo.Text = "Aucune voiture";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des voitures:\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilterAndSearch()
        {
            if (carsView == null) return;

            string searchText = TxtSearch.Text.Trim().ToLower().Replace("'", "''");
            string selectedStatus = (CmbFilterStatus.SelectedItem as ComboBoxItem)?.Content.ToString();

            string filter = "";

            if (!string.IsNullOrEmpty(searchText))
                filter = $"Brand LIKE '%{searchText}%' OR Model LIKE '%{searchText}%'";

            if (!string.IsNullOrEmpty(selectedStatus) && selectedStatus != "Tous")
            {
                if (!string.IsNullOrEmpty(filter)) filter += " AND ";
                filter += $"Status = '{selectedStatus}'";
            }

            carsView.RowFilter = filter;

            totalPages = (int)Math.Ceiling((double)carsView.Count / pageSize);
            currentPage = 1;
            ShowCurrentPage();
        }

        private void ShowCurrentPage()
        {
            if (carsView == null) return;

            DataTable pageTable = carsView.ToTable().Clone();
            int start = (currentPage - 1) * pageSize;
            int end = Math.Min(start + pageSize, carsView.Count);

            for (int i = start; i < end; i++)
                pageTable.ImportRow(carsView[i].Row);

            DgCars.ItemsSource = pageTable.DefaultView;
            TxtPageInfo.Text = carsView.Count > 0 ? $"Page {currentPage} / {totalPages}" : "Aucune voiture";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilterAndSearch();
        private void CmbFilterStatus_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilterAndSearch();

        private void BtnPrevPage_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                ShowCurrentPage();
            }
        }

        private void BtnNextPage_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                ShowCurrentPage();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            CarForm form = new CarForm();
            form.Closed += (s, args) => LoadCars();
            form.ShowDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgCars.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner une voiture à modifier.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DataRowView rowView = (DataRowView)DgCars.SelectedItem;
            int carId = Convert.ToInt32(rowView["CarId"]);

            Car? car = CarService.GetCarById(carId);
            if (car != null)
            {
                CarForm form = new CarForm(car);
                form.Closed += (s, args) => LoadCars();
                form.ShowDialog();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgCars.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner une voiture à supprimer.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DataRowView rowView = (DataRowView)DgCars.SelectedItem;
            int carId = Convert.ToInt32(rowView["CarId"]);
            string carInfo = $"{rowView["Brand"]} {rowView["Model"]} ({rowView["LicensePlate"]})";

            MessageBoxResult result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer la voiture :\n{carInfo}?",
                "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                int deleteResult = CarService.DeleteCar(carId);
                if (deleteResult > 0)
                {
                    MessageBox.Show("Voiture supprimée avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadCars();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la suppression de la voiture.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    // Convertisseur pour afficher les images
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || value == DBNull.Value || string.IsNullOrEmpty(value.ToString()))
                return null;

            string imagePath = value.ToString();
            try
            {
                string fullPath = Path.IsPathRooted(imagePath) ? imagePath : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);
                if (!File.Exists(fullPath)) return null;

                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
            catch { }

            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
