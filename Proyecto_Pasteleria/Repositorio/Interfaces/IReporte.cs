using System.Collections.Generic;

namespace Proyecto_Pasteleria.Repositorio.Interfaces


{


    public interface IReporte
    {
        List<object> TopProductos();
        object CanceladosVsEntregados();
        Dictionary<string, int> PedidosPorEstado();
    }

}
