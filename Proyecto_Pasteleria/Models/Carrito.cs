namespace Proyecto_Pasteleria.Models
{
    public class Carrito
    {
        public int idcarrito { get; set; }
        public string idusuario { get; set; }
        public string estado { get; set; } = "Pendiente";
        public DateTime fechacreacion { get; set; } = DateTime.Now;

        public List<CarritoDetalle>? detalles { get; set; }
    }
}
