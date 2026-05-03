namespace Dsw2026Ej8;

public class Product
{
    public string _description { get; private set; }

    public Product(string description)
    {
        _description = description;
    }

    public void SetDescription(string newDescription)
    {
        _description = newDescription;
    }

    public string NormalizarCodigoProducto(string code)
    {
        return code.ToProductCode();
    }


}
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
    //PROBLEMA 3
    public string CompararCopias(int originalValue, Product product)
    {
        var _localCopy = originalValue;
        _localCopy++;
        Product _productCopy = product;
        _productCopy.SetDescription("Cambio");
        return $"{originalValue}-{_localCopy}-{_productCopy._description}";
    }
}
