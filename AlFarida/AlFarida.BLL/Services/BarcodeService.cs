namespace AlFarida.BLL.Services;

public static class BarcodeService
{
    public static string Generate(int productId) =>
        $"FAR{productId:D8}{DateTime.Now.Ticks % 1000:D3}";

    public static bool IsValid(string barcode) =>
        !string.IsNullOrWhiteSpace(barcode) && barcode.Length >= 8;
}