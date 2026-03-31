using Microsoft.AspNetCore.Mvc;
using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.DAO;
using Proyecto_Pasteleria.Repositorio.Interfaces;

namespace Proyecto_Pasteleria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaApiController : ControllerBase
    {
        private readonly ICategoria _categoriaDAO;

        public CategoriaApiController(ICategoria categoriaDAO)
        {
            _categoriaDAO = categoriaDAO;
        }

        // GET: api/categoriaapi
        [HttpGet]
        public ActionResult<IEnumerable<Categoria>> GetCategorias()
        {
            try
            {
                var categorias = _categoriaDAO.getCategorias();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // GET: api/categoriaapi/{id}
        [HttpGet("{id}")]
        public ActionResult<Categoria> GetCategoria(int id)
        {
            try
            {
                var categoria = _categoriaDAO.getCategoriaById(id);
                if (categoria == null)
                    return NotFound("Categoría no encontrada.");

                return Ok(categoria);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }

        // POST: api/categoriaapi
        [HttpPost]
        public ActionResult<string> AddCategoria([FromBody] Categoria reg)
        {
            try
            {
                if (reg == null)
                    return BadRequest("Datos inválidos.");

                var mensaje = _categoriaDAO.addCategoria(reg);
                return Ok(new { success = true, message = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // PUT: api/categoriaapi/{id}
        [HttpPut("{id}")]
        public ActionResult<string> UpdateCategoria(int id, [FromBody] Categoria reg)
        {
            try
            {
                if (reg == null || id != reg.idcategoria)
                    return BadRequest("Datos inválidos.");

                var mensaje = _categoriaDAO.updateCategoria(reg);
                return Ok(new { success = true, message = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // DELETE: api/categoriaapi/{id}
        [HttpDelete("{id}")]
        public ActionResult<string> DeleteCategoria(int id)
        {
            try
            {
                var mensaje = _categoriaDAO.deleteCategoria(id);
                return Ok(new { success = true, message = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = $"Error: {ex.Message}" });
            }
        }
    }
}