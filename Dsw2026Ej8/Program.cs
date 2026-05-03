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
        }

    }
}
