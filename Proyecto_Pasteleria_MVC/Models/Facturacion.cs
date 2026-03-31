namespace Proyecto_Pasteleria_MVC.Models
{
    public class Facturacion
    {
        public int idfacturacion { get; set; }
        public int idpedido { get; set; }

        public string nombreCliente { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
        public string? telefono { get; set; }

        public string direccion { get; set; } = string.Empty;
        public string? distrito { get; set; }
        public string? ciudad { get; set; }

        public string metodoPago { get; set; } = "Efectivo"; // Efectivo, Tarjeta, Transferencia
        public string? notas { get; set; }
    }
}
