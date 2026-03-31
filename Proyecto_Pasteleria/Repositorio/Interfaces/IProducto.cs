// Proyecto_Pasteleria/Repositorio/Interfaces/IProducto.cs
using Proyecto_Pasteleria.Models;

namespace Proyecto_Pasteleria.Repositorio.Interfaces
{
    public interface IProducto
    {
        IEnumerable<Producto> getProductos();
        Producto? getProductoById(int id);
        string addProducto(Producto reg);
        string updateProducto(Producto reg);
        string deleteProducto(int id);
        int verificarStock(int idproducto);
        IEnumerable<Producto> getProductosPorCategoria(int idcategoria);
    }
}