using SnacksConsole.Models;

namespace SnacksConsole.Models
{   // Clase Dulce que hereda de Producto
    public class Dulce : Producto
    {   // Propiedad
        public bool TineneChocolate { get; set; }
        // Propiedad
        public string TipoAzucar { get; set; }
        // Constructor de la clase Dulce
        // Recibe todos los parámetros necesarios, incluyendo los de la clase base
        public Dulce(int id, string nombre, decimal precio, string descripcion, int cantidad, DateTime caducidad, bool tineneChocolate, string tipoAzucar)
            : base(id, nombre, precio, descripcion, cantidad, caducidad)
            // Llama al constructor de Producto
        {
            // Inicializa las propiedades propias de Dulce
            TineneChocolate = tineneChocolate;
            TipoAzucar = tipoAzucar;
        }
        // Método sobrescrito que devuelve la categoría del producto
        public override string TipoCategoria() => "Dulce";
        // Sobrescribe el método ToString
        public override string ToString()
        {
            // Operador ternario
            string choco = TineneChocolate ? "Con Chocolate" : "Sin Chocolate";
            // Devuelve la información base + la específica de Dulce
            return base.ToString() + $" | {choco} | Azucar:{TipoAzucar}" ;
        }
    }
}
