using Microsoft.AspNetCore.Mvc;
using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.DAO;

namespace Proyecto_Pasteleria.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoApiController : ControllerBase
    {
        private readonly productoDAO _productoDAO;

        public ProductoApiController()
        {
            _productoDAO = new productoDAO();
        }

        // ✅ GET: api/ProductoApi
        [HttpGet]
        public IActionResult GetProductos()
        {
            try
            {
                var productos = _productoDAO.getProductos();
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        // ✅ GET: api/ProductoApi/{id}
        [HttpGet("{id}")]
        public IActionResult GetProducto(int id)
        {
            try
            {
                var producto = _productoDAO.getProductoById(id);

                if (producto == null)
                    return NotFound(new { message = $"Producto con ID {id} no encontrado." });

                return Ok(producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        // ✅ POST: api/ProductoApi
        [HttpPost]
        public IActionResult AddProducto([FromBody] Producto producto)
        {
            try
            {
                if (producto == null)
                    return BadRequest(new { message = "Los datos del producto son requeridos." });

                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(producto.nombre))
                    return BadRequest(new { message = "El nombre del producto es requerido." });

                if (producto.precio <= 0)
                    return BadRequest(new { message = "El precio debe ser mayor a 0." });

                if (producto.stock < 0)
                    return BadRequest(new { message = "El stock no puede ser negativo." });

                var mensaje = _productoDAO.addProducto(producto);
                return Ok(new { message = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear el producto", error = ex.Message });
            }
        }

        // ✅ PUT: api/ProductoApi/{id}
        [HttpPut("{id}")]
        public IActionResult UpdateProducto(int id, [FromBody] Producto producto)
        {
            try
            {
                if (producto == null)
                    return BadRequest(new { message = "Los datos del producto son requeridos." });

                if (id != producto.idproducto)
                    return BadRequest(new { message = "El ID del producto no coincide." });

                // Validaciones básicas
                if (string.IsNullOrWhiteSpace(producto.nombre))
                    return BadRequest(new { message = "El nombre del producto es requerido." });

                if (producto.precio <= 0)
                    return BadRequest(new { message = "El precio debe ser mayor a 0." });

                if (producto.stock < 0)
                    return BadRequest(new { message = "El stock no puede ser negativo." });

                // Verificar si el producto existe
                var productoExistente = _productoDAO.getProductoById(id);
                if (productoExistente == null)
                    return NotFound(new { message = $"Producto con ID {id} no encontrado." });

                var mensaje = _productoDAO.updateProducto(producto);
                return Ok(new { message = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al actualizar el producto", error = ex.Message });
            }
        }

        // ✅ DELETE: api/ProductoApi/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteProducto(int id)
        {
            try
            {
                // Verificar si el producto existe
                var productoExistente = _productoDAO.getProductoById(id);
                if (productoExistente == null)
                    return NotFound(new { message = $"Producto con ID {id} no encontrado." });

                var mensaje = _productoDAO.deleteProducto(id);
                return Ok(new { message = mensaje });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al eliminar el producto", error = ex.Message });
            }
        }
        // Proyecto_Pasteleria/Controllers/ProductoApiController.cs (AGREGAR este método)
        [HttpGet("stock/{id}")]
        public ActionResult<int> GetStockProducto(int id)
        {
            try
            {
                var producto = _productoDAO.getProductoById(id);

                if (producto == null)
                    return NotFound(new { message = $"Producto con ID {id} no encontrado." });

                return Ok(new { stock = producto.stock });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
        // En ProductoApiController.cs, agregar este método
        [HttpGet("categoria/{idcategoria}")]
        public ActionResult<IEnumerable<Producto>> GetProductosPorCategoria(int idcategoria)
        {
            try
            {
                var productos = _productoDAO.getProductosPorCategoria(idcategoria);
                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}
