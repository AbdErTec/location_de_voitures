using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using System;
using System.Windows;
using location_de_voiture_.net.BackOffice.Services.sharedServices;
using location_de_voiture_.net.BackOffice.Services.SharedServices;
using location_de_voiture_.net.Shared.Models;

namespace location_de_voiture.BackOffice.Views.adminViews
{
    public partial class ClientForm : Window
    {
        private Client? _client;
        private bool _isEditMode;

        public ClientForm()
        {
            InitializeComponent();
            _isEditMode = false;
        }

        public ClientForm(Client client) : this()
        {
            _client = client;
            _isEditMode = true;
            TxtTitle.Text = "MODIFIER UN CLIENT";

            TxtPassword.Visibility = Visibility.Collapsed;
            LblPassword.Visibility = Visibility.Collapsed;

            LoadClientData();
        }

        private void LoadClientData()
        {
            var user = UserService.GetUserById(_client.UserId);

            TxtEmail.Text = user.Email;
            TxtFirstName.Text = user.FirstName;
            TxtLastName.Text = user.LastName;

            TxtPhone.Text = _client.Phone;
            TxtCIN.Text = _client.CIN;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            if (_isEditMode)
            {
                var user = UserService.GetUserById(_client.UserId);

                user.FirstName = TxtFirstName.Text.Trim();
                user.LastName = TxtLastName.Text.Trim();
                user.Email = TxtEmail.Text.Trim();

                UserService.UpdateUser(user);

                _client.Phone = TxtPhone.Text.Trim();
                _client.CIN = TxtCIN.Text.Trim();

                ClientService.UpdateClient(_client);

                MessageBox.Show("Client modifié avec succès.");
                DialogResult = true;
            }
            else
            {
                if (UserService.EmailExists(TxtEmail.Text))
                {
                    MessageBox.Show("Email déjà utilisé.");
                    return;
                }

                var hashed = UserService.HashPassword(TxtPassword.Password.Trim());

                int userId = UserService.CreateUser(new User
                {
                    FirstName = TxtFirstName.Text.Trim(),
                    LastName = TxtLastName.Text.Trim(),
                    Email = TxtEmail.Text.Trim(),
                    PasswordHash = hashed,
                    Role = UserRole.Client,
                    CreatedDate = DateTime.Now
                });

                ClientService.AddClient(new Client
                {
                    UserId = userId,
                    Phone = TxtPhone.Text.Trim(),
                    CIN = TxtCIN.Text.Trim(),
                    
                });

                MessageBox.Show("Client ajouté avec succès.");
                DialogResult = true;
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(TxtEmail.Text)) return Warn("Email requis.");
            if (string.IsNullOrWhiteSpace(TxtFirstName.Text)) return Warn("Prénom requis.");
            if (string.IsNullOrWhiteSpace(TxtLastName.Text)) return Warn("Nom requis.");
            if (!_isEditMode && TxtPassword.Password.Length < 6) return Warn("Mot de passe trop court.");

            return true;
        }

        private bool Warn(string msg)
        {
            MessageBox.Show(msg, "Validation");
            return false;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
