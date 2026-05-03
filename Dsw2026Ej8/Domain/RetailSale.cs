namespace Dsw2026Ej8;

public class RetailSale : Sale
{
    public RetailSale(decimal importe) : base(importe) { }
    public override decimal CalculateTotal()
    {
        return _importe;
    }
}