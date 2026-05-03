namespace Dsw2026Ej8;

public partial class ProductHelper
{
    //PROBLEMA 1
    public string ObtenerEtiquetaProducto(long code, string description, decimal price)
    {
        return $"[{code}] {description} - {FormatearPrecio(price)}";
    }
    //PROBLEMA 2
    public string CrearResumenVenta(long productCode, string productDescription, int quiantity, decimal unitPrice)
    {
        var _quantityValidate = quiantity <= 0 ? 0 : quiantity;
        var _total = _quantityValidate * unitPrice;
        var anonima = new { Code = productCode, Description = productDescription, Quantity = quiantity, Total = _total };
        return $"{anonima.Code} - {anonima.Description} = {FormatearPrecio(anonima.Total)}";
    }
}
