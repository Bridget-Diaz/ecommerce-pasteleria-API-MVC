namespace Proyecto_Pasteleria_MVC.Models
{
    public class PedidoDetalle
    {
        public int iddetalle { get; set; }
        public int idpedido { get; set; }
        public int idproducto { get; set; }
        public int cantidad { get; set; }
        public decimal preciounitario { get; set; }
        public decimal subtotal { get; set; }

        public Producto? producto { get; set; }
    }
}
