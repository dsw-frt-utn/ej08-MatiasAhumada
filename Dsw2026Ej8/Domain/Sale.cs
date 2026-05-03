namespace Dsw2026Ej8;

public class Sale
{

    public decimal _importe { get; set; }
    public Sale (decimal importe)
    {
        _importe = importe;
    }
    public virtual decimal CalculateTotal()
    {
        return _importe;
    }

    public decimal ObtenerImporteFinal(Sale sale)
    {
        return sale.CalculateTotal();
    }

}

