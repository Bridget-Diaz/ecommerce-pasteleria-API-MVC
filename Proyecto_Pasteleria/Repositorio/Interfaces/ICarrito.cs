using Proyecto_Pasteleria.Models;

namespace Proyecto_Pasteleria.Repositorio.Interfaces
{
    public interface ICarrito
    {
        Carrito? ObtenerCarritoUsuario(string idusuario);
        int CrearCarrito(string idusuario);
        string AgregarProducto(int idcarrito, CarritoDetalle detalle);
        string ActualizarCantidad(int iddetalle, int cantidad);
        string EliminarProducto(int iddetalle);
        string Checkout(int idcarrito);
    }
}
