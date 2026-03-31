using System.ComponentModel.DataAnnotations;

namespace Proyecto_Pasteleria_MVC.Models
{
    public class Producto
    {
        [Display(Name = "ID Producto")]
        public int idproducto { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [Display(Name = "Nombre del Producto")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        public string? nombre { get; set; }

        [Display(Name = "Descripción")]
        [StringLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres")]
        public string? descripcion { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Display(Name = "Precio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        [DataType(DataType.Currency)]
        public decimal precio { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        [Display(Name = "Stock Disponible")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int stock { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        [Display(Name = "Categoría")]
        public int idcategoria { get; set; }

        [Display(Name = "Información de Categoría")]
        public Categoria? categoria { get; set; }

        [Display(Name = "URL de Imagen")]
        [Url(ErrorMessage = "Debe ser una URL válida")]
        public string? imagenUrl { get; set; }
    }
}