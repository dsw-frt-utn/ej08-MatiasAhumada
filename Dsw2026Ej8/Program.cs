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

        }
    }
}
