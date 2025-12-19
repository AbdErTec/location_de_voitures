using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;
using location_de_voiture_.net.Shared.Models;
using System.Linq;
using System.Collections.Generic;
using ClosedXML.Excel;
using location_de_voiture_.net.BackOffice.Services.adminServices;
using location_de_voiture_.net.BackOffice.Services.SharedServices;
using location_de_voiture_.net.BackOffice.Services.adminServices;
using location_de_voiture_.net.BackOffice.Services.sharedServices;
using location_de_voiture_.net.BackOffice.Services.SharedServices;
using location_de_voiture_.net.Shared.Models;

namespace CarRentalSystem.BackOffice.Services.AdminServices
{
    public static class ImportExportService
    {
        // ===== EXPORT =====
        public static bool ExportToCSV(DataTable dataTable, string defaultFileName)
        {
            try
            {
                var dialog = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = defaultFileName, DefaultExt = "csv" };
                if (dialog.ShowDialog() != true) return false;

                var csv = new StringBuilder();
                
                // Headers
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    csv.Append(EscapeCSV(dataTable.Columns[i].ColumnName));
                    if (i < dataTable.Columns.Count - 1) csv.Append(",");
                }
                csv.AppendLine();

                // Data
                foreach (DataRow row in dataTable.Rows)
                {
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        csv.Append(EscapeCSV(row[i]?.ToString() ?? ""));
                        if (i < dataTable.Columns.Count - 1) csv.Append(",");
                    }
                    csv.AppendLine();
                }

                File.WriteAllText(dialog.FileName, csv.ToString(), Encoding.UTF8);
                MessageBox.Show($"Export réussi !\nFichier : {dialog.FileName}\nLignes : {dataTable.Rows.Count}", 
                    "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public static bool ExportToExcel(DataTable dataTable, string defaultFileName)
        {
            try
            {
                var dialog = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = defaultFileName, DefaultExt = "xlsx" };
                if (dialog.ShowDialog() != true) return false;

                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add(dataTable, "Données");
                    var headers = worksheet.Range(1, 1, 1, dataTable.Columns.Count);
                    headers.Style.Font.Bold = true;
                    headers.Style.Fill.BackgroundColor = XLColor.LightBlue;
                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(dialog.FileName);
                }

                MessageBox.Show($"Export réussi !\nFichier : {dialog.FileName}\nLignes : {dataTable.Rows.Count}", 
                    "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public static bool ExportCars() => ExportToCSV(CarService.GetAllCars(), $"Voitures_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        public static bool ExportClients() => ExportToCSV(ClientService.GetAllClients(), $"Clients_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        public static bool ExportEmployees() => ExportToCSV(EmployeeService.GetAllEmployees(), $"Employes_{DateTime.Now:yyyyMMdd_HHmmss}.csv");

        // ===== IMPORT =====
        public static bool ImportCars() => ImportCSV((fields) =>
        {
            if (fields.Count < 6) return (false, "Colonnes insuffisantes");
            if (CarService.LicensePlateExists(fields[3].Trim())) return (false, $"Plaque {fields[3]} existe");
            
            var car = new Car
            {
                Brand = fields[0].Trim(),
                Model = fields[1].Trim(),
                Year = int.Parse(fields[2].Trim()),
                LicensePlate = fields[3].Trim(),
                Status = fields[4].Trim(),
                DailyPrice = decimal.Parse(fields[5].Trim()),
                ImagePath = fields.Count > 6 ? fields[6].Trim() : null
            };
            CarService.AddCar(car);
            return (true, "");
        }, "Voitures");

        public static bool ImportClients() => ImportCSV((fields) =>
        {
            if (fields.Count < 5) return (false, "Colonnes insuffisantes");
            
            string email = fields[0].Trim();
            if (UserService.EmailExists(email)) return (false, $"Email {email} existe");

            var user = new User
            {
                Email = email,
                FirstName = fields[1].Trim(),
                LastName = fields[2].Trim(),
                Role = UserRole.Client,
                PasswordHash = UserService.HashPassword("Client123!")
            };

            int userId = UserService.CreateUser(user);
            if (userId <= 0) return (false, "Erreur création utilisateur");

            ClientService.AddClient(new Client { UserId = userId, Phone = fields[3].Trim(), CIN = fields[4].Trim() });
            return (true, "");
        }, "Clients");

        public static bool ImportEmployees() => ImportCSV((fields) =>
        {
            if (fields.Count < 4) return (false, "Colonnes insuffisantes");
            
            string email = fields[0].Trim();
            if (UserService.EmailExists(email)) return (false, $"Email {email} existe");

            var user = new User
            {
                Email = email,
                FirstName = fields[1].Trim(),
                LastName = fields[2].Trim(),
                Role = UserRole.Employee,
                PasswordHash = UserService.HashPassword("Employee123!")
            };

            int userId = UserService.CreateUser(user);
            if (userId <= 0) return (false, "Erreur création utilisateur");

            EmployeeService.AddEmployee(new Employee { UserId = userId, HireDate = DateTime.Parse(fields[3].Trim()) });
            return (true, "");
        }, "Employés");

        private static bool ImportCSV(Func<List<string>, (bool, string)> processRow, string itemType)
        {
            try
            {
                var dialog = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv", Title = $"Importer des {itemType}" };
                if (dialog.ShowDialog() != true) return false;

                string[] lines = File.ReadAllLines(dialog.FileName, Encoding.UTF8);
                if (lines.Length < 2) { MessageBox.Show("Fichier vide", "Erreur"); return false; }

                int success = 0, errors = 0;
                var errorList = new StringBuilder();

                for (int i = 1; i < lines.Length; i++)
                {
                    try
                    {
                        var (ok, msg) = processRow(ParseCSV(lines[i]));
                        if (ok) success++;
                        else { errors++; errorList.AppendLine($"Ligne {i + 1}: {msg}"); }
                    }
                    catch (Exception ex)
                    {
                        errors++;
                        errorList.AppendLine($"Ligne {i + 1}: {ex.Message}");
                    }
                }

                string result = $"Import terminé !\nRéussis : {success}\nErreurs : {errors}";
                if (errors > 0) result += $"\n\n{errorList}";

                MessageBox.Show(result, "Import", MessageBoxButton.OK, 
                    errors > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
                return success > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        // ===== UTILITIES =====
        private static string EscapeCSV(string field)
        {
            if (string.IsNullOrEmpty(field)) return "";
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\n")) 
                return "\"" + field.Replace("\"", "\"\"") + "\"";
            return field;
        }

        private static List<string> ParseCSV(string line)
        {
            var fields = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    // Check for escaped quote ("")
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++; // Skip next quote
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            fields.Add(current.ToString().Trim());
            return fields;
        }

        public static bool ImportFromExcel(string filePath, out DataTable dataTable)
        {
            dataTable = null;
            try
            {
                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    dataTable = new DataTable();

                    foreach (var cell in worksheet.FirstRowUsed().CellsUsed())
                        dataTable.Columns.Add(cell.Value.ToString());

                    foreach (var row in worksheet.RowsUsed().Skip(1))
                    {
                        var dataRow = dataTable.NewRow();
                        int col = 0;
                        foreach (var cell in row.CellsUsed())
                        {
                            if (col < dataTable.Columns.Count)
                                dataRow[col++] = cell.Value.ToString();
                        }
                        dataTable.Rows.Add(dataRow);
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public static bool ImportCarsFromDataTable(DataTable dt) => ImportFromDataTable(dt, (row) =>
        {
            var car = new Car
            {
                Brand = row[0].ToString().Trim(),
                Model = row[1].ToString().Trim(),
                Year = int.Parse(row[2].ToString().Trim()),
                LicensePlate = row[3].ToString().Trim(),
                Status = row[4].ToString().Trim(),
                DailyPrice = decimal.Parse(row[5].ToString().Trim()),
                ImagePath = dt.Columns.Count > 6 ? row[6].ToString().Trim() : null
            };
            if (CarService.LicensePlateExists(car.LicensePlate)) return (false, $"Plaque {car.LicensePlate} existe");
            CarService.AddCar(car);
            return (true, "");
        }, "Voitures");

        public static bool ImportClientsFromDataTable(DataTable dt) => ImportFromDataTable(dt, (row) =>
        {
            string email = row[0].ToString().Trim();
            if (UserService.EmailExists(email)) return (false, $"Email {email} existe");

            var user = new User
            {
                Email = email,
                FirstName = row[1].ToString().Trim(),
                LastName = row[2].ToString().Trim(),
                Role = UserRole.Client,
                PasswordHash = UserService.HashPassword("Client123!")
            };

            int userId = UserService.CreateUser(user);
            if (userId <= 0) return (false, "Erreur création utilisateur");

            ClientService.AddClient(new Client { UserId = userId, Phone = row[3].ToString().Trim(), CIN = row[4].ToString().Trim() });
            return (true, "");
        }, "Clients");

        public static bool ImportEmployeesFromDataTable(DataTable dt) => ImportFromDataTable(dt, (row) =>
        {
            string email = row[0].ToString().Trim();
            if (UserService.EmailExists(email)) return (false, $"Email {email} existe");

            var user = new User
            {
                Email = email,
                FirstName = row[1].ToString().Trim(),
                LastName = row[2].ToString().Trim(),
                Role = UserRole.Employee,
                PasswordHash = UserService.HashPassword("Employee123!")
            };

            int userId = UserService.CreateUser(user);
            if (userId <= 0) return (false, "Erreur création utilisateur");

            EmployeeService.AddEmployee(new Employee { UserId = userId, HireDate = DateTime.Parse(row[3].ToString().Trim()) });
            return (true, "");
        }, "Employés");

        private static bool ImportFromDataTable(DataTable dt, Func<DataRow, (bool, string)> processRow, string itemType)
        {
            try
            {
                int success = 0, errors = 0;
                var errorList = new StringBuilder();

                foreach (DataRow row in dt.Rows)
                {
                    try
                    {
                        var (ok, msg) = processRow(row);
                        if (ok) success++;
                        else { errors++; errorList.AppendLine(msg); }
                    }
                    catch (Exception ex)
                    {
                        errors++;
                        errorList.AppendLine(ex.Message);
                    }
                }

                string result = $"Import terminé !\nRéussis : {success}\nErreurs : {errors}";
                if (errors > 0) result += $"\n\n{errorList}";

                MessageBox.Show(result, "Import", MessageBoxButton.OK,
                    errors > 0 ? MessageBoxImage.Warning : MessageBoxImage.Information);
                return success > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}