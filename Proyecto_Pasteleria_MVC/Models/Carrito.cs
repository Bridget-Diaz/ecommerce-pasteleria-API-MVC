namespace Proyecto_Pasteleria_MVC.Models
{
    public class Carrito
    {
        public int idcarrito { get; set; }
        public string idusuario { get; set; }
        public string estado { get; set; }
        public DateTime fechacreacion { get; set; }
        public List<CarritoDetalle>? detalles { get; set; }
    }
}
