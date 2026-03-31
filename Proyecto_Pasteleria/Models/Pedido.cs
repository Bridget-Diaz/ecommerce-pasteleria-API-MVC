using Proyecto_Pasteleria.Models;

namespace Proyecto_Pasteleria.Models
{
    public class Pedido
    {
        public int idpedido { get; set; }
        public string idusuario { get; set; }
        public int idcarrito { get; set; }
        public decimal total { get; set; }
        public string estado { get; set; } = "Pendiente"; // Pendiente, Confirmado, Cancelado
        public DateTime fecha { get; set; } = DateTime.Now;

        public List<PedidoDetalle>? detalles { get; set; }
        public Facturacion? facturacion { get; set; }
    }
}
