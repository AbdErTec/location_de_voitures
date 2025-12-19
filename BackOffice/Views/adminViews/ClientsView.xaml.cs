using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using location_de_voiture_.net.BackOffice.Services.sharedServices;

namespace location_de_voiture.BackOffice.Views.adminViews
{
    public partial class ClientsView : Page
    {
        private DataTable clientsData;
        private DataView clientsView;

        private int currentPage = 1;
        private int pageSize = 10;
        private int totalPages = 1;

        public ClientsView()
        {
            InitializeComponent();
            Loaded += ClientsView_Loaded;
        }

        private void ClientsView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadClients();
        }

        private void LoadClients()
        {
            try
            {
                clientsData = ClientService.GetAllClients();
                if (clientsData != null && clientsData.Rows.Count > 0)
                {
                    clientsView = clientsData.DefaultView;
                    ApplySearch();
                }
                else
                {
                    clientsView = null;
                    DgClients.ItemsSource = null;
                    TxtPageInfo.Text = "Aucun client";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des clients:\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplySearch()
        {
            if (clientsView == null) return;

            string searchText = TxtSearch.Text.Trim().ToLower().Replace("'", "''");

            string filter = "";

            if (!string.IsNullOrEmpty(searchText))
            {
                filter = $"FirstName LIKE '%{searchText}%' OR LastName LIKE '%{searchText}%' OR CIN LIKE '%{searchText}%' OR Email LIKE '%{searchText}%'";
            }

            clientsView.RowFilter = filter;

            totalPages = (int)Math.Ceiling((double)clientsView.Count / pageSize);
            currentPage = 1;
            ShowCurrentPage();
        }

        private void ShowCurrentPage()
        {
            if (clientsView == null) return;

            DataTable pageTable = clientsView.ToTable().Clone();
            int start = (currentPage - 1) * pageSize;
            int end = Math.Min(start + pageSize, clientsView.Count);

            for (int i = start; i < end; i++)
                pageTable.ImportRow(clientsView[i].Row);

            DgClients.ItemsSource = pageTable.DefaultView;
            TxtPageInfo.Text = clientsView.Count > 0 ? $"Page {currentPage} / {totalPages}" : "Aucun client";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplySearch();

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
            ClientForm form = new ClientForm();
            form.Closed += (s, args) => LoadClients();
            form.ShowDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgClients.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un client à modifier.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DataRowView rowView = (DataRowView)DgClients.SelectedItem;
            int clientId = Convert.ToInt32(rowView["ClientId"]);

            Client? client = ClientService.GetClientById(clientId);
            if (client != null)
            {
                ClientForm form = new ClientForm(client);
                form.Closed += (s, args) => LoadClients();
                form.ShowDialog();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgClients.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un client à supprimer.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DataRowView rowView = (DataRowView)DgClients.SelectedItem;
            int clientId = Convert.ToInt32(rowView["ClientId"]);
            string clientInfo = $"{rowView["FirstName"]} {rowView["LastName"]} (CIN: {rowView["CIN"]})";

            MessageBoxResult result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer le client :\n{clientInfo}?\nCela supprimera aussi l'utilisateur associé.",
                "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                int deleteResult = ClientService.DeleteClient(clientId);
                if (deleteResult > 0)
                {
                    MessageBox.Show("Client supprimé avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadClients();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la suppression du client.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}