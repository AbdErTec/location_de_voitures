using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using location_de_voiture_.net.BackOffice.Services.sharedServices;

namespace location_de_voiture.BackOffice.Views.adminViews
{
    public partial class CarForm : Window
    {
        private Car? _car;
        private bool _isEditMode;

        private string? _selectedImagePath;

        public CarForm()
        {
            InitializeComponent();
            _isEditMode = false;
            CmbStatus.ItemsSource = new System.Collections.Generic.List<string> { "Available", "Rented", "Maintenance" };
            CmbStatus.SelectedIndex = 0; // Available par défaut
        }

        public CarForm(Car car) : this()
        {
            _car = car;
            _isEditMode = true;
            TxtTitle.Text = "MODIFIER UNE VOITURE";
            LoadCarData();
        }

        private void LoadCarData()
        {
            if (_car != null)
            {
                TxtBrand.Text = _car.Brand ?? "";
                TxtModel.Text = _car.Model ?? "";
                TxtYear.Text = _car.Year.ToString();
                TxtLicensePlate.Text = _car.LicensePlate ?? "";
                TxtDailyPrice.Text = _car.DailyPrice.ToString("F2");

                // Sélectionner le statut
                if (!string.IsNullOrEmpty(_car.Status))
                {
                    var statusList = CmbStatus.ItemsSource as System.Collections.Generic.List<string>;
                    int index = statusList?.IndexOf(_car.Status) ?? -1;
                    if (index >= 0)
                    {
                        CmbStatus.SelectedIndex = index;
                    }
                }

                // Charger l'image si elle existe
                if (!string.IsNullOrEmpty(_car.ImagePath))
                {
                    _selectedImagePath = _car.ImagePath;
                    TxtImagePath.Text = Path.GetFileName(_car.ImagePath);
                    LoadImagePreview(_car.ImagePath);
                }
            }

        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                if (_isEditMode && _car != null)
                {
                    // Copier l'image si une nouvelle image a été sélectionnée
                    if (!string.IsNullOrEmpty(_selectedImagePath) && _selectedImagePath != _car.ImagePath)
                    {
                        string? savedImagePath = CopyImageToProject(_selectedImagePath, TxtLicensePlate.Text.Trim().ToUpper());
                        _car.ImagePath = savedImagePath ?? _car.ImagePath;
                    }

                    // Modification
                    _car.Brand = TxtBrand.Text.Trim();
                    _car.Model = TxtModel.Text.Trim();
                    _car.Year = int.Parse(TxtYear.Text.Trim());
                    _car.LicensePlate = TxtLicensePlate.Text.Trim().ToUpper();
                    _car.Status = CmbStatus.SelectedItem?.ToString() ?? "Available";
                    _car.DailyPrice = decimal.Parse(TxtDailyPrice.Text.Trim());

                    int result = CarService.UpdateCar(_car);
                    if (result > 0)
                    {
                        MessageBox.Show("Voiture modifiée avec succès!", "Succès",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de la modification de la voiture.", "Erreur",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Vérifier si la plaque existe déjà
                    string licensePlate = TxtLicensePlate.Text.Trim().ToUpper();
                    if (CarService.LicensePlateExists(licensePlate))
                    {
                        MessageBox.Show("Cette plaque d'immatriculation est déjà utilisée.", "Erreur",
                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // Copier l'image si une image a été sélectionnée
                    string? savedImagePath = null;
                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                        savedImagePath = CopyImageToProject(_selectedImagePath, licensePlate);
                    }

                    // Créer la voiture
                    Car newCar = new Car
                    {
                        Brand = TxtBrand.Text.Trim(),
                        Model = TxtModel.Text.Trim(),
                        Year = int.Parse(TxtYear.Text.Trim()),
                        LicensePlate = licensePlate,
                        Status = CmbStatus.SelectedItem?.ToString() ?? "Available",
                        DailyPrice = decimal.Parse(TxtDailyPrice.Text.Trim()),
                        ImagePath = savedImagePath
                    };

                    int result = CarService.AddCar(newCar);
                    if (result > 0)
                    {
                        MessageBox.Show("Voiture ajoutée avec succès!", "Succès",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de l'ajout de la voiture.", "Erreur",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur:\n{ex.Message}", "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TxtBrand.Text))
            {
                MessageBox.Show("Veuillez entrer la marque.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtModel.Text))
            {
                MessageBox.Show("Veuillez entrer le modèle.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtYear.Text) || !int.TryParse(TxtYear.Text, out int year) || year < 1900 || year > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Veuillez entrer une année valide.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtLicensePlate.Text))
            {
                MessageBox.Show("Veuillez entrer la plaque d'immatriculation.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtDailyPrice.Text) || !decimal.TryParse(TxtDailyPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Veuillez entrer un tarif journalier valide.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (CmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un statut.", "Validation",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void BtnSelectImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Images (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Tous les fichiers (*.*)|*.*",
                Title = "Sélectionner une image"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedImagePath = openFileDialog.FileName;
                TxtImagePath.Text = Path.GetFileName(_selectedImagePath);
                LoadImagePreview(_selectedImagePath);
            }
        }

        private void LoadImagePreview(string imagePath)
        {
            try
            {
                string fullPath = imagePath;

                // Si c'est un chemin relatif (depuis la base de données), construire le chemin complet
                if (!Path.IsPathRooted(imagePath))
                {
                    fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);
                }

                if (File.Exists(fullPath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ImgPreview.Source = bitmap;
                }
                else
                {
                    ImgPreview.Source = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement de l'image:\n{ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                ImgPreview.Source = null;
            }
        }

        private string? CopyImageToProject(string sourcePath, string licensePlate)
        {
            try
            {
                // Créer le dossier Images/Cars s'il n'existe pas
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Cars");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                // Générer un nom de fichier unique basé sur la plaque
                string extension = Path.GetExtension(sourcePath);
                string fileName = $"{licensePlate.Replace(" ", "_")}{extension}";
                string destinationPath = Path.Combine(imagesFolder, fileName);

                // Si le fichier existe déjà, ajouter un timestamp
                if (File.Exists(destinationPath))
                {
                    fileName = $"{licensePlate.Replace(" ", "_")}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                    destinationPath = Path.Combine(imagesFolder, fileName);
                }

                // Copier l'image
                File.Copy(sourcePath, destinationPath, true);
                return Path.Combine("Images", "Cars", fileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la copie de l'image:\n{ex.Message}",
                    "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }
        }
    }
}

