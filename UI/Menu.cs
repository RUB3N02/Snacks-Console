using SnacksConsole.Data;
using SnacksConsole.Models;

namespace SnacksConsole.UI
{
    //Clase estática que controla toda la interfaz de consola
    public static class Menu
    {
        #region HELPERS
        private static void Titulo(string texto)
        {
            Console.Clear();// Limpia la pantalla
            Console.ForegroundColor = ConsoleColor.Cyan;// Cambia color a azul
            Console.WriteLine("  ==========================================");
            Console.WriteLine($"  =  MAQUINA DE SNACKS - {texto,-18}=");
            Console.WriteLine("  ==========================================");
            Console.ResetColor();// Restaura color original
        }

        private static void Separador() =>
            Console.WriteLine("  ------------------------------------------");
        // Lee texto desde consola
        private static string LeerTexto(string campo)
        {
            Console.Write($"  {campo}: ");
            return Console.ReadLine()?.Trim() ?? "";// Evita null
        }
        // Lee un número decimal
        private static decimal LeerDecimal(string campo)
        {
            while (true)
            {
                Console.Write($"  {campo}: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal v)) return v;
                Console.WriteLine("  Error: valor invalido, intenta de nuevo.");
            }
        }
        // Lee un número entero
        private static int LeerEntero(string campo)
        {
            while (true)
            {
                Console.Write($"  {campo}: ");
                if (int.TryParse(Console.ReadLine(), out int v)) return v;
                Console.WriteLine("  Error: valor invalido, intenta de nuevo.");
            }
        }
        // Lee una fecha con formato específico
        private static DateTime LeerFecha(string campo)
        {
            while (true)
            {
                Console.Write($"  {campo} (dd/mm/aaaa): ");
                if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy",
                    null, System.Globalization.DateTimeStyles.None, out DateTime f)) return f;
                Console.WriteLine("  Error: formato invalido, usa dd/mm/aaaa.");
            }
        }

        private static bool LeerSiNo(string campo)
        {
            while (true)
            {
                Console.Write($"  {campo} (s/n): ");
                string r = Console.ReadLine()?.ToLower() ?? "";
                if (r == "s") return true;
                if (r == "n") return false;
                Console.WriteLine("  Error: escribe 's' o 'n'.");
            }
        }
        // Muestra una lista de productos con colores según su estado
        private static void MostrarLista(IEnumerable<Producto> lista)
        {
            if (!lista.Any())
            {
                Console.WriteLine("\n  Sin productos en esta categoria.");
                return;
            }
            foreach (var p in lista)
            {
                if (p.EstaProximoAAgotar()) Console.ForegroundColor = ConsoleColor.Yellow;
                else if (p.EstaVencido()) Console.ForegroundColor = ConsoleColor.Red;
                else Console.ForegroundColor = ConsoleColor.White;
                // Muestra tipo + datos del producto
                Console.WriteLine($"  {p.TipoCategoria()} - {p}");
                Console.ResetColor();
            }
        }
        #endregion


        #region MENU PRINCIPAL 
        public static void Ejecutar()
        {
            // Bucle infinito hasta que el usuario elija salir
            while (true)
            {
                Titulo("MENU PRINCIPAL");
                // Muestra alertas de stock bajo
                Inventario.VerificarAlertas();
                Console.WriteLine();
                Console.WriteLine("  1. Mostrar Productos");
                Console.WriteLine("  2. Actualizar Producto");
                Console.WriteLine("  3. Borrar Producto");
                Console.WriteLine("  4. Agregar Producto");
                Console.WriteLine("  5. Salir");
                Separador();
                Console.Write("  Elige una opcion: ");
                // Lee opción del usuario
                switch (Console.ReadLine()?.Trim())
                {
                    case "1": MenuMostrar(); break;
                    case "2": MenuActualizar(); break;
                    case "3": MenuBorrar(); break;
                    case "4": MenuAgregar(); break;
                    case "5":
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n  Hasta luego!");
                        Console.ResetColor();
                        return;// Sale del programa
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("  Opcion invalida.");
                        Console.ResetColor();
                        Thread.Sleep(1000);// Pausa 1 segundo
                        break;
                }
            }
        }
        #endregion

        #region 1 MOSTRAR
        private static void MenuMostrar()
        {
            Titulo("MOSTRAR PRODUCTOS");
            Console.WriteLine("\n  1. Salados");
            Console.WriteLine("  2. Dulces");
            Console.WriteLine("  3. Liquidos");
            Console.WriteLine("  4. Todos");
            Separador();
            Console.Write("  Elige una opcion: ");
            // Filtra productos según el tipo elegido
            IEnumerable<Producto> lista = Console.ReadLine()?.Trim() switch
            {
                "1" => Inventario.Productos.OfType<Salado>(),
                "2" => Inventario.Productos.OfType<Dulce>(),
                "3" => Inventario.Productos.OfType<Liquido>(),
                "4" => Inventario.Productos,
                _ => Enumerable.Empty<Producto>()
            };

            Console.WriteLine();
            MostrarLista(lista);
            Console.WriteLine("\n  Presiona Enter para continuar...");
            Console.ReadLine();
        }
        #endregion

          #region 2 ACTUALIZAR
        private static void MenuActualizar()
        {
            Titulo("ACTUALIZAR PRODUCTO");
            MostrarLista(Inventario.Productos);
            Separador();
            int id = LeerEntero("ID del producto a actualizar");
            // Busca el producto por ID
            var producto = Inventario.Productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  Producto no encontrado.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            Console.WriteLine($"\n  Editando: {producto.Nombre}  (Enter para no cambiar)");
            Separador();

            string nombre = LeerTexto("Nuevo nombre");
            if (!string.IsNullOrEmpty(nombre)) producto.Nombre = nombre;

            Console.Write("  Nuevo precio: ");
            string precioStr = Console.ReadLine() ?? "";
            if (decimal.TryParse(precioStr, out decimal precio)) producto.Precio = precio;

            string desc = LeerTexto("Nueva descripcion");
            if (!string.IsNullOrEmpty(desc)) producto.Descripcion = desc;

            Console.Write("  Nueva cantidad: ");
            string cantStr = Console.ReadLine() ?? "";
            if (int.TryParse(cantStr, out int cant)) producto.Cantidad = cant;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  Producto [{producto.Id}] actualizado correctamente.");
            Console.ResetColor();
            Thread.Sleep(1500);
        }
        #endregion


        #region 3 BORRAR
        private static void MenuBorrar()
        {
            Titulo("BORRAR PRODUCTO");
            MostrarLista(Inventario.Productos);
            Separador();
            int id = LeerEntero("ID del producto a borrar");

            var producto = Inventario.Productos.FirstOrDefault(p => p.Id == id);
            if (producto == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("  Producto no encontrado.");
                Console.ResetColor();
                Thread.Sleep(1500);
                return;
            }

            Console.WriteLine($"\n  Seguro que deseas borrar [{producto.Nombre}]?");
            // Confirmación antes de borrar
            if (LeerSiNo("Confirmar"))
            {
                Inventario.Productos.Remove(producto);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("  Producto eliminado.");
                Console.ResetColor();
            }
            else Console.WriteLine("  Operacion cancelada.");

            Thread.Sleep(1500);
        }
        #endregion
        #region 4 AGREGAR 
        private static void MenuAgregar()
        {
            Titulo("AGREGAR PRODUCTO");
            Console.WriteLine("  1. Salado");
            Console.WriteLine("  2. Dulce");
            Console.WriteLine("  3. Liquido");
            Separador();
            Console.Write("  Tipo: ");
            string tipo = Console.ReadLine()?.Trim() ?? "";
            // Validación del tipo
            if (tipo is not ("1" or "2" or "3"))
            {
                Console.WriteLine("  Tipo invalido.");
                Thread.Sleep(1000);
                return;
            }
            // Datos comunes
            int id = Inventario.SiguienteId();
            string nombre = LeerTexto("Nombre");
            decimal precio = LeerDecimal("Precio");
            string desc = LeerTexto("Descripcion");
            int cantidad = LeerEntero("Cantidad");
            DateTime caducidad = LeerFecha("Caducidad");

            // Creación del objeto según el tipo (polimorfismo)
            Producto nuevo = tipo switch
            {
                "1" => new Salado(id, nombre, precio, desc, cantidad, caducidad,
                            LeerSiNo("Tiene picante?"),
                            LeerTexto("Tipo de sal (Normal/Marina/Rosa)")),
                "2" => new Dulce(id, nombre, precio, desc, cantidad, caducidad,
                            LeerSiNo("Tiene chocolate?"),
                            LeerTexto("Tipo de azucar (Blanca/Morena/Sin azucar)")),
                _ => new Liquido(id, nombre, precio, desc, cantidad, caducidad,
                            LeerSiNo("Tiene gas?"),
                            LeerTexto("Volumen (ej: 355ml, 600ml, 1L)")),
            };
            // Se agrega al inventario
            Inventario.Productos.Add(nuevo);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  Producto [{nuevo.Id}] '{nuevo.Nombre}' agregado correctamente.");
            Console.ResetColor();
            Thread.Sleep(1800);
        }
        #endregion
    }
}