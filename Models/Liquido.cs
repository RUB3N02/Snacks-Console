using SnacksConsole.Models;

namespace SnacksConsole.Models
{
    // Clase Liquido que hereda de Producto
    public class Liquido : Producto
    {
        // Propiedad
        public bool TieneGas { get; set; }
        // Propiedad
        public string Volumen { get; set; }
        // Constructor de la clase Liquido
        // Recibe los atributos comunes + los específicos de esta clase
        public Liquido(int id, string nombre, decimal precio, string descripcion,
                       int cantidad, DateTime caducidad, bool tieneGas, string volumen)
            : base(id, nombre, precio, descripcion, cantidad, caducidad)
        // Llama al constructor de Producto
        {
            // Inicializa las propiedades propias de Liquido
            TieneGas = tieneGas;
            Volumen = volumen;
        }
        // Método sobrescrito que indica la categoría del producto
        public override string TipoCategoria() => "Liquido";
        // Sobrescribe el método ToString
        public override string ToString()
        {
            // Operador ternario:
            string gas = TieneGas ? "Con gas" : "Sin gas";
            // Devuelve la información
            return base.ToString() + $" | {gas} | Volumen: {Volumen}";
        }
    }

}