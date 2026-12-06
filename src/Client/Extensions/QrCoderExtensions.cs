using QRCoder;

namespace Tellurian.Trains.MeetingApp.Client.Extensions;

internal static class QrCoderExtensions
{
    extension(string text)
    {
        public string QRCode()
        {
            var png = text.AsPng();
            return $"data:image/png;base64,{Convert.ToBase64String(png)}";
        }
    }

    extension(string data)
    {
        private byte[] AsPng()
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrData);
            return qrCode.GetGraphic(40);
        }
    }
}
