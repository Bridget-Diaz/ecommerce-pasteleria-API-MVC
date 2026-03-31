using System.ComponentModel.DataAnnotations;

namespace Proyecto_Pasteleria.Models
{
    public class Producto
    {
        public int idproducto { get; set; }
        public string? nombre { get; set; }
        public string? descripcion { get; set; }
        public decimal precio { get; set; }
        public int stock { get; set; }
        public string? imagenUrl { get; set; }
        // 🔹 Relación con categoría
        public int idcategoria { get; set; }
        public Categoria? categoria { get; set; }
    }
}
