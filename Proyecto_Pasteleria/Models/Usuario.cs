using System.ComponentModel.DataAnnotations;

namespace Proyecto_Pasteleria.Models
{
    public class Usuario
    {
        public string? idusuario { get; set; }
        public string? nombre { get; set; }
        public string? apellido { get; set; }
        public string? email { get; set; }
        public string? password { get; set; }
        public string? rol { get; set; } // Cliente / Administrador

        public bool activo { get; set; } = true; // ✅ NUEVO CAMPO

    }
}
