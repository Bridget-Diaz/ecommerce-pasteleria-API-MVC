using Microsoft.AspNetCore.Mvc;
using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.DAO;
using Proyecto_Pasteleria.Repositorio.Interfaces;

namespace Proyecto_Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioApiController : ControllerBase
    {
        private readonly IUsuario _usuarioDAO;
        private readonly ILogger<UsuarioApiController> _logger;

        public UsuarioApiController(IUsuario usuarioDAO, ILogger<UsuarioApiController> logger)
        {
            _usuarioDAO = usuarioDAO;
            _logger = logger;
        }

        // GET: api/UsuarioApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            try
            {
                var usuarios = await Task.Run(() => _usuarioDAO.getUsuarios());
                return Ok(usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // PUT: api/UsuarioApi/desactivar/{id}
        [HttpPut("desactivar/{id}")]
        public async Task<ActionResult<string>> DesactivarUsuario(string id)
        {
            try
            {
                _logger.LogInformation($"Intentando desactivar usuario: {id}");
                var mensaje = await Task.Run(() => _usuarioDAO.DesactivarUsuario(id));
                _logger.LogInformation($"Usuario {id} desactivado: {mensaje}");
                return Ok(new { success = true, message = mensaje });
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al desactivar usuario {id}: {ex.Message}");
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // ✅ DEBE SER HttpPut (coincide con el cambio anterior)
        [HttpPut("activar/{id}")]
        public async Task<ActionResult<string>> ActivarUsuario(string id)
        {
            try
            {
                var mensaje = await Task.Run(() => _usuarioDAO.ActivarUsuario(id));
                return Ok(new { success = true, message = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}