using System.Diagnostics.Contracts;

namespace Dsw2026Ej8;

public class WholesaleSale : Sale
{
    public WholesaleSale(decimal importe) : base(importe)
    {
    }
    public override decimal CalculateTotal()
    {
        return _importe * 0.9m;
    }
}