namespace SnacksConsole.Models// Espacio de nombres: organiza las clases del proyecto 
{
    // Clase abstracta: no se puede crear directamente (sirve como base para otras clases)
    public abstract class Producto
    {
        // Propiedades
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public string Descripcion { get; set; }
        public int Cantidad { get; set; }
        public DateTime Caducidad { get; set; }
        // Constructor: se ejecuta cuando se crea un producto
        protected Producto(int id, string nombre, decimal precio, string descripcion, int cantidad, DateTime caducidad)
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
            Descripcion = descripcion;
            Cantidad = cantidad;
            Caducidad = caducidad;



        }
        // Método
        public bool EstaProximoAAgotar() => Cantidad <= 5;
        // Método
        public bool EstaVencido() => Caducidad < DateTime.Now;
        // Método abstracto: OBLIGA a las clases hijas a definir el tipo de categoría
        public abstract string TipoCategoria();
        // Método que convierte el objeto en texto (para mostrarlo por consola)
        public override string ToString()
        {
            string alerta = EstaProximoAAgotar() ? " !  ¡STOCK BAJO!" : "";
            string vencido = EstaVencido() ? " X VENCIDO" : "";
            return $"[{Id}] {Nombre} | ${Precio:F2} | Stock: {Cantidad}{alerta}{vencido} | Vence: {Caducidad:dd/MM/yyyy} | {Descripcion}";
        }
    }
}