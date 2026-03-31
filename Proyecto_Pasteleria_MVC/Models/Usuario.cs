using System.ComponentModel.DataAnnotations;

namespace Proyecto_Pasteleria_MVC.Models
{
    public class Usuario
    {
        [Display(Name = "Id Usuario")]
        public string? idusuario { get; set; }

        [Display(Name = "Nombre")]
        public string? nombre { get; set; }

        [Display(Name = "Apellido")]
        public string? apellido { get; set; }

        [Display(Name = "Email")]
        public string? email { get; set; }

        [Display(Name = "Contraseña")]
        public string? password { get; set; }

        [Display(Name = "Rol")]
        public string? rol { get; set; } // Cliente o Administrador

        [Display(Name = "Estado")]
        public bool activo { get; set; } = true; // ✅ NUEVO CAMPO
    }
}
