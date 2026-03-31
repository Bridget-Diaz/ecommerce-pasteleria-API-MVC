using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Proyecto_Pasteleria.Models;
using Proyecto_Pasteleria.Repositorio;
using Proyecto_Pasteleria.Repositorio.Interfaces;
using System.Collections.Generic;

namespace Proyecto_Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidoApiController : ControllerBase
    {
        private readonly IPedido _pedidoRepo;

        public PedidoApiController(IPedido pedidoRepo)
        {
            _pedidoRepo = pedidoRepo;
        }


        [HttpPost("finalizar")]
        public ActionResult<Pedido> FinalizarPedido([FromBody] FinalizarPedidoViewModel model)
        {
            if (model == null)
                return BadRequest(new { mensaje = "Datos de pedido no proporcionados" });

            int idpedido = _pedidoRepo.FinalizarPedido(model);

            if (idpedido <= 0)
                return BadRequest(new { mensaje = "❌ No se pudo generar el pedido. Intente nuevamente." });

            var pedido = _pedidoRepo.ObtenerPedido(idpedido);
            if (pedido == null)
                return BadRequest(new { mensaje = "No se pudo obtener el pedido creado" });

            return Ok(pedido); // Devuelve el objeto Pedido
        }

        [HttpGet("{id}")]
        public ActionResult<Pedido> ObtenerPedido(int id)
        {
            var pedido = _pedidoRepo.ObtenerPedido(id);
            if (pedido == null)
                return NotFound(new { mensaje = "Pedido no encontrado" });

            return Ok(pedido);
        }

       
        [HttpGet("historial/{idUsuario}")]
        public IActionResult ListarPedidosUsuario(string idUsuario)
        {
            var pedidos = _pedidoRepo.ListarPedidosUsuario(idUsuario);
            if (pedidos == null || !pedidos.Any())
                return NotFound(new { mensaje = "No se encontraron pedidos." });

            return Ok(pedidos);
        }
        [HttpGet("admin/listar")]
        public ActionResult<List<Pedido>> ListarPedidosAdmin()
        {
            try
            {
                var pedidos = _pedidoRepo.ListarPedidosAdmin();
                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }
        [HttpPut("actualizarestado/{id}/{estado}")]
        public ActionResult CambiarEstado(int id, string estado)
        {
            try
            {
                bool exito = _pedidoRepo.ActualizarEstado(id, estado);
                if (exito)
                    return Ok(new { success = true, nuevoEstado = estado });
                else
                    return Ok(new { success = false, message = "No se pudo actualizar el pedido" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete("eliminar/{id}")]
        public ActionResult EliminarPedido(int id)
        {
            try
            {
                bool exito = _pedidoRepo.EliminarPedido(id);
                if (exito)
                    return Ok(new { success = true });
                else
                    return Ok(new { success = false, message = "No se pudo eliminar el pedido" });
            }
            catch (Exception ex)
            {
                return Ok(new { success = false, message = ex.Message });
            }
        }



    }
}
