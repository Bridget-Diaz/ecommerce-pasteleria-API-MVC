namespace Proyecto_Pasteleria.Models
{
    public class FinalizarPedidoViewModel
    {
        public string idusuario { get; set; }
        public string nombreCliente { get; set; }
        public string email { get; set; }
        public string? telefono { get; set; }
        public string direccion { get; set; }
        public string? distrito { get; set; }
        public string? ciudad { get; set; }
        public string metodoPago { get; set; } // Efectivo, Tarjeta, Transferencia
        public string? notas { get; set; }
    }
}
