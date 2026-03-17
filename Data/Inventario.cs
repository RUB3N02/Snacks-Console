using SnacksConsole.Models;


namespace SnacksConsole.Data
{
    //Clase estática: no se puede instanciar, sirve como contenedor global de datos
    public static class Inventario
    {
        // Lista de productos (puede contener cualquier tipo que herede de Producto)
        public static List<Producto> Productos { get; private set; } = new List<Producto>();
        // Constructor estático: se ejecuta UNA sola vez al iniciar la aplicación
        static Inventario()
        {
            Productos.Add(new Salado(1, "Doritos Flamin Hot", 18.50m, "Totopos sabor picante", 4, DateTime.Now.AddMonths(6), true, "Marina"));
            Productos.Add(new Salado(2, "Ruffles Original", 15.00m, "Papas fritas onduladas", 10, DateTime.Now.AddMonths(5), false, "Normal"));
            Productos.Add(new Dulce(3, "Snickers", 22.00m, "Barra de chocolate con cacahuate", 8, DateTime.Now.AddMonths(8), true, "Blanca"));
            Productos.Add(new Dulce(4, "Gomitas Osito", 10.00m, "Gomitas de fruta variadas", 5, DateTime.Now.AddMonths(12), false, "Morena"));
            Productos.Add(new Liquido(5, "Coca-Cola 600ml", 20.00m, "Refresco de cola clasico", 12, DateTime.Now.AddMonths(10), true, "600ml"));
            Productos.Add(new Liquido(6, "Agua Mineral", 14.00m, "Agua natural sin sabor", 3, DateTime.Now.AddMonths(18), false, "500ml"));
        }
        // Método que calcula el siguiente ID disponible
        public static int SiguienteId() =>
            Productos.Count > 0 ? Productos.Max(p => p.Id) + 1 : 1;
        // Método que verifica productos con bajo stock
        public static void VerificarAlertas()
        {
            var bajos = Productos.Where(p => p.EstaProximoAAgotar()).ToList();
            if (bajos.Any())
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n  *** ALERTA: STOCK BAJO ***");
                foreach (var p in bajos)
                    Console.WriteLine($"  - {p.Nombre} ({p.Cantidad} unidades)");
                Console.ResetColor();
            }
        }
   

    }
}