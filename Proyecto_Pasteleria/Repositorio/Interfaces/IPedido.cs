using Proyecto_Pasteleria.Models;
using System.Collections.Generic;

namespace Proyecto_Pasteleria.Repositorio.Interfaces
{
    public interface IPedido
    {
        int FinalizarPedido(FinalizarPedidoViewModel model);
        Pedido? ObtenerPedido(int idpedido);
        List<Pedido> ListarPedidosUsuario(string idusuario);
        // Agregar a tu interfaz IPedido
        List<Pedido> ListarPedidosAdmin();
        bool ActualizarEstado(int idpedido, string nuevoEstado); // ← nuevo método
        bool EliminarPedido(int idpedido);

        List<Pedido> ListarPorFecha(DateTime? inicio, DateTime? fin);

    }
}
