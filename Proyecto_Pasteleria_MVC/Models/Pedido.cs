namespace Proyecto_Pasteleria_MVC.Models
{
    public class Pedido
    {
        public int idpedido { get; set; }
        public string idusuario { get; set; }
        public DateTime fecha { get; set; }
        public decimal total { get; set; }
        public string estado { get; set; } = "Pendiente"; // Pendiente, Confirmado, Cancelado

        public Facturacion? facturacion { get; set; }
        public List<PedidoDetalle>? detalles { get; set; }
    }
}
