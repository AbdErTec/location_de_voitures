using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace location_de_voiture_.net.BackOffice.Utils
{
    public static class QRCodeHelper
    {
        /// <summary>
        /// Génère un QR Code et retourne le chemin du fichier image
        /// </summary>
        /// <param name="text">Texte à encoder dans le QR Code</param>
        /// <param name="outputPath">Chemin de sauvegarde du fichier PNG</param>
        /// <returns>Chemin complet du fichier créé</returns>
        public static string GenerateQRCode(string text, string outputPath)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
                    {
                        qrCodeImage.Save(outputPath, ImageFormat.Png);
                        return outputPath;
                    }
                }
            }
        }

        /// <summary>
        /// Génère un QR Code en mémoire (Bitmap)
        /// </summary>
        public static Bitmap GenerateQRCodeBitmap(string text)
        {
            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(text, QRCodeGenerator.ECCLevel.Q);
                using (QRCode qrCode = new QRCode(qrCodeData))
                {
                    return qrCode.GetGraphic(20);
                }
            }
        }
    }
}