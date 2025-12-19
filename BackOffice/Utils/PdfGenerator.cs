using System;
using System.IO;
using System.Drawing;
using iTextSharp.text;
using iTextSharp.text.pdf;
using location_de_voiture_.net.Shared.Models;
using location_de_voiture_.net.BackOffice.Services;
using DocumentFormat.OpenXml.Wordprocessing;
using location_de_voiture_.net.BackOffice.Services.employeeServices;
using location_de_voiture_.net.BackOffice.Services.sharedServices;
using location_de_voiture_.net.BackOffice.Services.SharedServices;
using location_de_voiture_.net.Shared.Models;
using Document = iTextSharp.text.Document;
using PageSize = iTextSharp.text.PageSize;
using Paragraph = iTextSharp.text.Paragraph;

namespace location_de_voiture_.net.BackOffice.Utils
{
    public static class PdfGenerator
    {
        /// <summary>
        /// Génère un bon de location en PDF avec QR Code
        /// </summary>
        /// <param name="rentalId">ID de la location</param>
        /// <param name="outputPath">Chemin de sauvegarde du PDF</param>
        /// <returns>True si succès</returns>
        public static bool GenerateRentalReceipt(int rentalId, string outputPath)
        {
            try
            {
                // 1. Récupérer les informations de la location
                Rental? rental = RentalService.GetRentalById(rentalId);
                if (rental == null)
                    return false;

                Car? car = CarService.GetCarById(rental.CarId);
                Client? client = ClientService.GetClientById(rental.ClientId);
                User? user = client != null ? UserService.GetUserById(client.UserId) : null;

                if (car == null || client == null || user == null)
                    return false;

                // 2. Créer le document PDF
                Document document = new Document(PageSize.A4, 50, 50, 50, 50);
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(outputPath, FileMode.Create));
                document.Open();

                // 3. Ajouter le logo/titre
                BaseFont baseFont = BaseFont.CreateFont(BaseFont.HELVETICA_BOLD, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                iTextSharp.text.Font titleFont = new iTextSharp.text.Font(baseFont, 24, iTextSharp.text.Font.BOLD, BaseColor.DARK_GRAY);
                iTextSharp.text.Font headerFont = new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.BOLD, BaseColor.BLACK);
                iTextSharp.text.Font normalFont = new iTextSharp.text.Font(baseFont, 11, iTextSharp.text.Font.NORMAL, BaseColor.BLACK);

                Paragraph title = new Paragraph("🚗 BON DE LOCATION", titleFont);
                title.Alignment = Element.ALIGN_CENTER;
                title.SpacingAfter = 20;
                document.Add(title);

                // 4. Informations générales
                document.Add(new Paragraph($"N° Location : {rental.RentalId}", headerFont));
                document.Add(new Paragraph($"Date d'émission : {DateTime.Now:dd/MM/yyyy HH:mm}", normalFont));
                document.Add(new Paragraph($"Statut : {rental.Status}", normalFont));
                document.Add(new Paragraph("\n"));

                // 5. Informations client
                document.Add(new Paragraph("INFORMATIONS CLIENT", headerFont));
                document.Add(new Paragraph("─────────────────────────────", normalFont));
                document.Add(new Paragraph($"Nom complet : {user.FirstName} {user.LastName}", normalFont));
                document.Add(new Paragraph($"Email : {user.Email}", normalFont));
                document.Add(new Paragraph($"Téléphone : {client.Phone}", normalFont));
                document.Add(new Paragraph($"CIN : {client.CIN}", normalFont));
                document.Add(new Paragraph("\n"));

                // 6. Informations véhicule
                document.Add(new Paragraph("INFORMATIONS VÉHICULE", headerFont));
                document.Add(new Paragraph("─────────────────────────────", normalFont));
                document.Add(new Paragraph($"Marque : {car.Brand}", normalFont));
                document.Add(new Paragraph($"Modèle : {car.Model}", normalFont));
                document.Add(new Paragraph($"Année : {car.Year}", normalFont));
                document.Add(new Paragraph($"Plaque : {car.LicensePlate}", normalFont));
                document.Add(new Paragraph($"Tarif journalier : {car.DailyPrice:N2} MAD", normalFont));
                document.Add(new Paragraph("\n"));

                // 7. Détails de la location
                document.Add(new Paragraph("DÉTAILS DE LA LOCATION", headerFont));
                document.Add(new Paragraph("─────────────────────────────", normalFont));
                document.Add(new Paragraph($"Date de début : {rental.StartDate:dd/MM/yyyy}", normalFont));
                document.Add(new Paragraph($"Date de fin : {rental.EndDate:dd/MM/yyyy}", normalFont));
                int days = (rental.EndDate - rental.StartDate).Days;
                document.Add(new Paragraph($"Durée : {days} jour(s)", normalFont));
                document.Add(new Paragraph($"Montant total : {rental.TotalAmount:N2} MAD", headerFont));
                document.Add(new Paragraph("\n"));

                // 8. Générer et ajouter le QR Code
                string qrText = $"Rental-{rentalId}|{user.FullName}|{car.LicensePlate}|{rental.TotalAmount}MAD";
                string qrTempPath = Path.Combine(Path.GetTempPath(), $"qr_{rentalId}.png");

                QRCodeHelper.GenerateQRCode(qrText, qrTempPath);

                iTextSharp.text.Image qrImage = iTextSharp.text.Image.GetInstance(qrTempPath);
                qrImage.ScaleAbsolute(150f, 150f);
                qrImage.Alignment = Element.ALIGN_CENTER;
                document.Add(qrImage);

                // 9. Pied de page
                document.Add(new Paragraph("\n"));
                Paragraph footer = new Paragraph("Merci de votre confiance !", normalFont);
                footer.Alignment = Element.ALIGN_CENTER;
                document.Add(footer);

                // 10. Fermer le document
                document.Close();
                writer.Close();

                // 11. Nettoyer le QR temporaire
                if (File.Exists(qrTempPath))
                    File.Delete(qrTempPath);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}