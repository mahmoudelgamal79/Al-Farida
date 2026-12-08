using System.Drawing;
using System.Drawing.Imaging;


namespace AlFarida.BLL.Helpers;

public static class QRHelper
{
    /// <summary>
    /// Returns a QR code bitmap for the given text.
    /// Requires ZXing.Net — install: dotnet add package ZXing.Net.Bindings.Windows.Compatibility
    /// </summary>
    public static System.Drawing.Bitmap? GenerateQR(string text,
                                                    int size = 200)
    {
        try
        {
            var writer = new ZXing.BarcodeWriterPixelData
            {
                Format = ZXing.BarcodeFormat.QR_CODE,
                Options = new ZXing.Common.EncodingOptions
                { Width = size, Height = size, Margin = 1 }
            };
            var pd = writer.Write(text);
            var bmp = new System.Drawing.Bitmap(pd.Width, pd.Height,
                System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            var bmpData = bmp.LockBits(
                new System.Drawing.Rectangle(0, 0, pd.Width, pd.Height),
                System.Drawing.Imaging.ImageLockMode.WriteOnly,
                System.Drawing.Imaging.PixelFormat.Format32bppRgb);
            System.Runtime.InteropServices.Marshal.Copy(pd.Pixels, 0, bmpData.Scan0, pd.Pixels.Length);
            bmp.UnlockBits(bmpData);
            return bmp;
        }
        catch { return null; }
    }
}