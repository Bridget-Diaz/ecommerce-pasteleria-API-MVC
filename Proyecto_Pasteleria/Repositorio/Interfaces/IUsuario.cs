using Proyecto_Pasteleria.Models;

namespace Proyecto_Pasteleria.Repositorio.Interfaces
{
    public interface IUsuario
    {
        IEnumerable<Usuario> getUsuarios();
        Usuario login(string email, string password);
        string registro(Usuario reg);
        string DesactivarUsuario(string idusuario); // ✅ NUEVO
        string ActivarUsuario(string idusuario);    // ✅ NUEVO
    }
}