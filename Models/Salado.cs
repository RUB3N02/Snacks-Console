using SnacksConsole.Models;

namespace SnacksConsole.Models
{
    // Clase Salado que hereda de Producto
    public class Salado : Producto
    {
        // Propiedad
        public bool TienePicante { get; set; }
        // Propiedad
        public string TipoSal {  get; set; }
        // Constructor de la clase Salado
        // Recibe todos los parámetros necesarios, incluyendo los de la clase base Producto
        public Salado(int id, string nombre, decimal precio, string descripcion, int cantidad, DateTime caducidad, bool tienePicante, string tipoSal) 
            : base(id, nombre, precio, descripcion, cantidad, caducidad)
              // Llama al constructor de la clase base Producto
        {
            // Inicializa las propiedades propias de Salado
            TienePicante = tienePicante;
            TipoSal = tipoSal;
        }
        // Método sobrescrito que devuelve el tipo de categoría del producto
        public override string TipoCategoria() => "Salado";
        // Sobrescritura del método ToString para mostrar información del objeto como texto
        public override string ToString()
        {
            // Operador ternario
            string picante = TienePicante ? "Con picante" : "Sin picante";
            // Llama al ToString de la clase base y añade información extra de esta clase
            return base.ToString() + $" | {picante} | Sal: {TipoSal}";
        }

    }
}