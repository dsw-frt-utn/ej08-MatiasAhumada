namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PROBLEMA 1 
            var helper = new ProductHelper();
            string etiqueta = helper.ObtenerEtiquetaProducto(123, "Laptop", 1500.50m);
            Console.WriteLine(etiqueta);

            //PROBLEMA 2
            string resumenVenta = helper.CrearResumenVenta(456, "Mouse", 5, 25.99m);
            Console.WriteLine(resumenVenta);

            //PROBLEMA 3
            var product = new Product("Mouse");
            string result = helper.CompararCopias(10, product);
            Console.WriteLine(result);

            //PROBLEMA 4
            var note = new Note();
            double promedio1 = note.CalcularPromedio(8, 9, 10);
            Console.WriteLine($"Promedio: {promedio1}");

            double promedio2 = note.CalcularPromedio(8, null, 10);
            Console.WriteLine($"Promedio con null: {promedio2}");

            double promedio3 = note.CalcularPromedio(null, null, null);
            Console.WriteLine($"Promedio todo null: {promedio3}");

            double promedio4 = note.CalcularPromedio(5, 15, -5);
            Console.WriteLine($"Promedio con inválidos: {promedio4}");
            //PROBLEMA 5
            var sale = new Sale(100m);
            Sale ventaMinorista = new RetailSale(1000m);
            Sale ventaMayorista = new WholesaleSale(1000m);

            Console.WriteLine($"Retail: {sale.ObtenerImporteFinal(ventaMinorista)}");
            Console.WriteLine($"Wholesale: {sale.ObtenerImporteFinal(ventaMayorista)}");

            //PROBLEMA 6
            string codigo1 = product.NormalizarCodigoProducto(" ab 123 x ");
            Console.WriteLine($"Código normalizado: {codigo1}");

            string codigo2 = product.NormalizarCodigoProducto(null);
            Console.WriteLine($"Código null: {codigo2}");

            string codigo3 = product.NormalizarCodigoProducto("  producto  test  ");
            Console.WriteLine($"Código con espacios: {codigo3}");

        }

    }
}
