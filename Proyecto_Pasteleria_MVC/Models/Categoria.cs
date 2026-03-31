using System.ComponentModel.DataAnnotations;

namespace Proyecto_Pasteleria_MVC.Models
{
    public class Categoria
    {
        [Display(Name = "ID Categoría")]
        public int idcategoria { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [Display(Name = "Nombre de Categoría")]
        [StringLength(50, ErrorMessage = "El nombre no puede exceder los 50 caracteres")]
        public string? nombre { get; set; }
    }
}