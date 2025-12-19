using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using System;
using System.Windows;
using location_de_voiture_.net.BackOffice.Services.adminServices;
using location_de_voiture_.net.BackOffice.Services.SharedServices;

namespace location_de_voiture.BackOffice.Views.adminViews
{
    public partial class EmployeeForm : Window
    {
        private location_de_voiture_.net.Shared.Models.Employee? _employee;
        private bool _isEditMode;

        public EmployeeForm()
        {
            InitializeComponent();
            _isEditMode = false;
            DpHireDate.SelectedDate = DateTime.Today;
        }

        public EmployeeForm(location_de_voiture_.net.Shared.Models.Employee employee) : this()
        {
            _employee = employee;
            _isEditMode = true;
            TxtTitle.Text = "MODIFIER UN EMPLOYÉ";
            // Masquer le champ mot de passe en mode édition
            TxtPassword.Visibility = Visibility.Collapsed;
            LblPassword.Visibility = Visibility.Collapsed;
            LoadEmployeeData();
        }

        private void LoadEmployeeData()
        {
            if (_employee is null) return;

            var user = UserService.GetUserById(_employee.UserId);
            if (user is not null)
            {
                TxtFirstName.Text = user.FirstName;
                TxtLastName.Text = user.LastName;
                TxtEmail.Text = user.Email;
            }

            DpHireDate.SelectedDate = _employee.HireDate;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput()) return;

                if (_isEditMode && _employee is not null)
                {
                   
                    var user = UserService.GetUserById(_employee.UserId);
                    if (user is not null)
                    {
                        user.FirstName = TxtFirstName.Text.Trim();
                        user.LastName = TxtLastName.Text.Trim();
                        user.Email = TxtEmail.Text.Trim();
                        UserService.UpdateUser(user);

                        _employee.HireDate = DpHireDate.SelectedDate ?? DateTime.Today;
                        EmployeeService.UpdateEmployee(_employee);

                        MessageBox.Show("Employé modifié avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                    }
                }
                else
                {
                    
                    var email = TxtEmail.Text.Trim();

                    if (UserService.EmailExists(email))
                    {
                        MessageBox.Show("Cet email est déjà utilisé.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var plainPassword = TxtPassword.Password.Trim();
                    var passwordHash = UserService.HashPassword(plainPassword);

                    var newUser = new User
                    {
                        FirstName = TxtFirstName.Text.Trim(),
                        LastName = TxtLastName.Text.Trim(),
                        Email = email,
                        PasswordHash = passwordHash,
                        Role = UserRole.Employee,
                        CreatedDate = DateTime.Now
                    };

                    int userId = UserService.CreateUser(newUser);
                    if (userId > 0)
                    {
                        var newEmployee = new location_de_voiture_.net.Shared.Models.Employee
                        {
                            UserId = userId,
                            HireDate = DpHireDate.SelectedDate ?? DateTime.Today
                        };

                        EmployeeService.AddEmployee(newEmployee);
                        MessageBox.Show("Employé ajouté avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                        DialogResult = true;
                    }
                    else
                    {
                        MessageBox.Show("Erreur lors de la création de l'utilisateur.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur:\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TxtEmail.Text))
            {
                MessageBox.Show("Veuillez entrer l'email.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!TxtEmail.Text.Contains("@") || !TxtEmail.Text.Contains("."))
            {
                MessageBox.Show("Veuillez entrer un email valide.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtFirstName.Text))
            {
                MessageBox.Show("Veuillez entrer le prénom.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtLastName.Text))
            {
                MessageBox.Show("Veuillez entrer le nom.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!_isEditMode)
            {
                if (string.IsNullOrWhiteSpace(TxtPassword.Password))
                {
                    MessageBox.Show("Veuillez entrer un mot de passe.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                if (TxtPassword.Password.Trim().Length < 6)
                {
                    MessageBox.Show("Le mot de passe doit contenir au moins 6 caractères.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            if (DpHireDate.SelectedDate == null)
            {
                MessageBox.Show("Veuillez sélectionner une date d'embauche.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
