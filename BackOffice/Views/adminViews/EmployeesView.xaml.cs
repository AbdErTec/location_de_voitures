using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using location_de_voiture_.net.BackOffice.Services.adminServices;

namespace location_de_voiture.BackOffice.Views.adminViews
{
    public partial class EmployeesView : Page
    {
        private DataTable employeesData;
        private DataView employeesView;

        private int currentPage = 1;
        private int pageSize = 10;
        private int totalPages = 1;

        public EmployeesView()
        {
            InitializeComponent();
            Loaded += EmployeesView_Loaded;
        }

        private void EmployeesView_Loaded(object sender, RoutedEventArgs e)
        {
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                employeesData = EmployeeService.GetAllEmployees();
                if (employeesData != null && employeesData.Rows.Count > 0)
                {
                    employeesView = employeesData.DefaultView;
                    ApplySearch();
                }
                else
                {
                    employeesView = null;
                    DgEmployees.ItemsSource = null;
                    TxtPageInfo.Text = "Aucun employé";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des employés:\n{ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplySearch()
        {
            if (employeesView == null) return;

            string searchText = TxtSearch.Text.Trim().ToLower().Replace("'", "''");

            string filter = "";

            if (!string.IsNullOrEmpty(searchText))
            {
                filter = $"FirstName LIKE '%{searchText}%' OR LastName LIKE '%{searchText}%' OR Email LIKE '%{searchText}%'";
            }

            employeesView.RowFilter = filter;

            totalPages = (int)Math.Ceiling((double)employeesView.Count / pageSize);
            currentPage = 1;
            ShowCurrentPage();
        }

        private void ShowCurrentPage()
        {
            if (employeesView == null) return;

            DataTable pageTable = employeesView.ToTable().Clone();
            int start = (currentPage - 1) * pageSize;
            int end = Math.Min(start + pageSize, employeesView.Count);

            for (int i = start; i < end; i++)
                pageTable.ImportRow(employeesView[i].Row);

            DgEmployees.ItemsSource = pageTable.DefaultView;
            TxtPageInfo.Text = employeesView.Count > 0 ? $"Page {currentPage} / {totalPages}" : "Aucun employé";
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
            EmployeeForm form = new EmployeeForm();
            form.Closed += (s, args) => LoadEmployees();
            form.ShowDialog();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (DgEmployees.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un employé à modifier.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DataRowView rowView = (DataRowView)DgEmployees.SelectedItem;
            int employeeId = Convert.ToInt32(rowView["EmployeeId"]);

            location_de_voiture_.net.Shared.Models.Employee? emp = EmployeeService.GetEmployeeById(employeeId);
            if (emp != null)
            {
                EmployeeForm form = new EmployeeForm(emp);
                form.Closed += (s, args) => LoadEmployees();
                form.ShowDialog();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DgEmployees.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un employé à supprimer.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            DataRowView rowView = (DataRowView)DgEmployees.SelectedItem;
            int employeeId = Convert.ToInt32(rowView["EmployeeId"]);
            string employeeInfo = $"{rowView["FirstName"]} {rowView["LastName"]}";

            MessageBoxResult result = MessageBox.Show(
                $"Êtes-vous sûr de vouloir supprimer l'employé :\n{employeeInfo}?",
                "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                int deleteResult = EmployeeService.DeleteEmployee(employeeId);
                if (deleteResult > 0)
                {
                    MessageBox.Show("Employé supprimé avec succès!", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadEmployees();
                }
                else
                {
                    MessageBox.Show("Erreur lors de la suppression de l'employé.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}