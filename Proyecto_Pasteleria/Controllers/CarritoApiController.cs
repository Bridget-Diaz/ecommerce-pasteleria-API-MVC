using Microsoft.AspNetCore.Mvc;
using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio.Interfaces;

namespace Proyecto_Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarritoApiController : ControllerBase
    {
        private readonly ICarrito _carritoRepo;

        public CarritoApiController(ICarrito carritoRepo)
        {
            _carritoRepo = carritoRepo;
        }

        // 1. Obtener el carrito de un usuario
        [HttpGet("usuario/{idusuario}")]
        public ActionResult<Carrito> ObtenerCarritoUsuario(string idusuario)
        {
            var carrito = _carritoRepo.ObtenerCarritoUsuario(idusuario);
            if (carrito == null)
                return NotFound(new { mensaje = "El usuario no tiene carrito" });

            return Ok(carrito);
        }

        // 2. Crear carrito nuevo para usuario
        [HttpPost("crear/{idusuario}")]
        public ActionResult CrearCarrito(string idusuario)
        {
            var idcarrito = _carritoRepo.CrearCarrito(idusuario);
            return Ok(new { mensaje = "Carrito creado correctamente", idcarrito });
        }

        // 3. Agregar producto al carrito
        [HttpPost("usuario/{idusuario}/agregar")]
        public ActionResult AgregarProducto(string idusuario, [FromBody] CarritoDetalle detalle)
        {
            // Obtener o crear carrito pendiente
            var carrito = _carritoRepo.ObtenerCarritoUsuario(idusuario);
            if (carrito == null) return BadRequest(new { mensaje = "Error al obtener carrito" });

            var resultado = _carritoRepo.AgregarProducto(carrito.idcarrito, detalle);
            return Ok(new { mensaje = resultado });
        }


        // 4. Actualizar cantidad
        [HttpPut("detalle/{iddetalle}/cantidad/{cantidad}")]
        public ActionResult ActualizarCantidad(int iddetalle, int cantidad)
        {
            var resultado = _carritoRepo.ActualizarCantidad(iddetalle, cantidad);
            return Ok(new { mensaje = resultado });
        }

        // 5. Eliminar producto
        [HttpDelete("detalle/{iddetalle}")]
        public ActionResult EliminarProducto(int iddetalle)
        {
            var resultado = _carritoRepo.EliminarProducto(iddetalle);
            return Ok(new { mensaje = resultado });
        }

        // 6. Checkout
        [HttpPost("{idcarrito}/checkout")]
        public ActionResult Checkout(int idcarrito)
        {
            var resultado = _carritoRepo.Checkout(idcarrito);
            return Ok(new { mensaje = resultado });
        }


    }
}
