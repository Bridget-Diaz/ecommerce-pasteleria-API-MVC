using System.ComponentModel.DataAnnotations;

namespace Proyecto_Pasteleria_MVC.Models
{
    public class FinalizarPedidoViewModel
    {
        public string idusuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string nombreCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string email { get; set; } = string.Empty;

        public string? telefono { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string direccion { get; set; } = string.Empty;

        public string? distrito { get; set; }
        public string? ciudad { get; set; }

        [Required(ErrorMessage = "Seleccione un método de pago")]
        public string metodoPago { get; set; } = "Efectivo";

        public string? notas { get; set; }
    }
}
