using Microsoft.AspNetCore.Mvc;
using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.DAO;
using System.Text;

namespace Proyecto_Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly usuarioDAO _usuarioDAO;
        //private readonly carritoDAO _carritoDAO;

        public UsuariosController()
        {
            _usuarioDAO = new usuarioDAO();
            // _carritoDAO = new carritoDAO();
        }

        [HttpPost("registro")]
        public async Task<ActionResult<string>> Registro([FromBody] Usuario reg)
        {
            try
            {
                var mensaje = await Task.Run(() => _usuarioDAO.registro(reg));
                return Ok(mensaje);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<Usuario>> Login([FromBody] Usuario login)
        {
            var usuario = await Task.Run(() => _usuarioDAO.login(login.email, login.password));
            if (usuario == null) return Unauthorized("Usuario o contraseña incorrectos");

            // ✅ MANTENER el carrito existente en lugar de limpiarlo
            // (Eliminar la llamada a DesactivarCarrito)

            return Ok(usuario);
        }

        // ✅ DEBE SER HttpPost
        [HttpPost("logout")]
        public async Task<ActionResult<string>> Logout([FromBody] LogoutRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.idusuario))
                    return BadRequest(new { message = "ID de usuario es requerido" });

                // ✅ SOLO LIMPIAR LA SESIÓN - NO LIMPIAR EL CARRITO
                HttpContext.Session.Remove("Usuario");

                return Ok(new { message = "Sesión cerrada correctamente", success = true });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al cerrar sesión", error = ex.Message });
            }
        }

        // Clase para el request de logout
        public class LogoutRequest
        {
            public string idusuario { get; set; }
        }
    }
}