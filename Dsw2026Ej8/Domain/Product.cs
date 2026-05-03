namespace Dsw2026Ej8;
public partial class ProductHelper
{
    //PROBLEMA 1
    public string ObtenerEtiquetaProducto(long code, string description, decimal price)
    {
        return $"[{code}] {description} - {FormatearPrecio(price)}";
    }

}
