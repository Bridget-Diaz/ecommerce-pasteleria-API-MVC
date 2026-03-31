using Proyecto_Pasteleria.Models;

namespace Proyecto_Pasteleria.Repositorio.Interfaces
{
    public interface ICategoria
    {
        IEnumerable<Categoria> getCategorias();
        Categoria getCategoriaById(int id);
        string addCategoria(Categoria reg);
        string updateCategoria(Categoria reg);
        string deleteCategoria(int id);
    }
}