using System;
using System.Data;
using System.Windows;
using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using location_de_voiture_.net.BackOffice.Services.employeeServices;

namespace location_de_voiture.BackOffice.Views.employeeViews
{
    public partial class PaymentWindow : Window
    {
        private int _rentalId;
        private decimal _totalAmount;
        private decimal _paidAmount;

        public PaymentWindow(int rentalId)
        {
            InitializeComponent();
            _rentalId = rentalId;
            LoadRentalInfo();
            LoadPaymentHistory();
        }

        /// <summary>
        /// Charge les informations de la location
        /// </summary>
        private void LoadRentalInfo()
        {
            try
            {
                Rental? rental = RentalService.GetRentalById(_rentalId);
                if (rental == null)
                {
                    MessageBox.Show("Location introuvable !", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.Close();
                    return;
                }

                _totalAmount = rental.TotalAmount;
                _paidAmount = PaymentService.GetTotalPaidForRental(_rentalId);
                decimal remaining = _totalAmount - _paidAmount;

                // Afficher les informations
                txtRentalInfo.Text = $"Location #{_rentalId} - {rental.StartDate:dd/MM/yyyy} au {rental.EndDate:dd/MM/yyyy}";
                txtTotalAmount.Text = $"Total : {_totalAmount:N2} MAD";
                txtPaidAmount.Text = $"Payé : {_paidAmount:N2} MAD";
                txtRemainingAmount.Text = $"Restant : {remaining:N2} MAD";

                // Pré-remplir le montant avec le solde restant
                txtAmount.Text = remaining > 0 ? remaining.ToString("F2") : "0.00";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Charge l'historique des paiements
        /// </summary>
        private void LoadPaymentHistory()
        {
            try
            {
                DataTable dt = PaymentService.GetPaymentsByRentalId(_rentalId);
                dgPayments.ItemsSource = dt.DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur de chargement : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Enregistrer le paiement
        /// </summary>
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation du montant
                if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount <= 0)
                {
                    MessageBox.Show("Veuillez entrer un montant valide.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtAmount.Focus();
                    return;
                }

                // Vérifier que le montant n'excède pas le solde restant
                decimal remaining = _totalAmount - _paidAmount;
                if (amount > remaining)
                {
                    var confirmResult = MessageBox.Show(
                        $"Le montant saisi ({amount:N2} MAD) dépasse le solde restant ({remaining:N2} MAD).\n\n" +
                        $"Voulez-vous continuer ?",
                        "Avertissement",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning
                    );

                    if (confirmResult == MessageBoxResult.No)
                        return;
                }

                // Récupérer les valeurs
                string paymentMethod = ((System.Windows.Controls.ComboBoxItem)cmbPaymentMethod.SelectedItem).Content.ToString() ?? "Espèces";
                string paymentStatus = ((System.Windows.Controls.ComboBoxItem)cmbPaymentStatus.SelectedItem).Content.ToString() ?? "Complété";

                // Mapper les valeurs en français vers l'anglais pour la BD
                string paymentMethodEn = paymentMethod switch
                {
                    "Espèces" => "Cash",
                    "Carte bancaire" => "Card",
                    "Virement bancaire" => "BankTransfer",
                    "Chèque" => "Check",
                    _ => "Cash"
                };

                string paymentStatusEn = paymentStatus switch
                {
                    "Complété" => "Completed",
                    "En attente" => "Pending",
                    _ => "Completed"
                };

                // Créer le paiement
                Payment payment = new Payment
                {
                    RentalId = _rentalId,
                    Amount = amount,
                    PaymentDate = DateTime.Now,
                    PaymentMethod = paymentMethodEn,
                    PaymentStatus = paymentStatusEn,
                    Notes = txtNotes.Text
                };

                // Enregistrer
                int resultRows = PaymentService.AddPayment(payment);

                if (resultRows > 0)
                {
                    MessageBox.Show(
                        $"✅ Paiement de {amount:N2} MAD enregistré avec succès !",
                        "Succès",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    // Rafraîchir
                    LoadRentalInfo();
                    LoadPaymentHistory();

                    // Réinitialiser le formulaire
                    txtAmount.Clear();
                    txtNotes.Clear();
                    cmbPaymentMethod.SelectedIndex = 0;
                    cmbPaymentStatus.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show(
                        "❌ Erreur lors de l'enregistrement du paiement.",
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
        /// Annuler et fermer
        /// </summary>
        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}