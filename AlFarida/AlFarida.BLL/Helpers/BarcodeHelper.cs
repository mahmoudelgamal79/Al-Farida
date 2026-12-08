using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace AlFarida.BLL.Helpers
{
    public static class BarcodeHelper
    {
        public static string GenerateBarcode(int productId) =>
            $"FAR{productId:D8}{DateTime.Now.Ticks % 1000:D3}";
    }
}
