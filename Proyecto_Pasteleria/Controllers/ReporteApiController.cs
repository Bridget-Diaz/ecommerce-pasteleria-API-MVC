using Microsoft.AspNetCore.Mvc;
using Proyecto_Pasteleria.Repositorio;
using Proyecto_Pasteleria.Repositorio.Interfaces;
using Proyecto_Pasteleria_MVC.Repositorio;

namespace Proyecto_Pasteleria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReporteApiController : ControllerBase
    {
        private readonly IReporte _reporteDao;

        // Recibe el DAO por inyección de dependencias
        public ReporteApiController(IReporte reporteDao)
        {
            _reporteDao = reporteDao;
        }

        [HttpGet("topproductos")]
        public IActionResult TopProductos()
        {
            var lista = _reporteDao.TopProductos();
            return Ok(lista);
        }

        [HttpGet("canceladosventregados")]
        public IActionResult CanceladosVsEntregados()
        {
            var resultado = _reporteDao.CanceladosVsEntregados();
            return Ok(resultado);
        }

        [HttpGet("pedidosporestado")]
        public IActionResult PedidosPorEstado()
        {
            var resultado = _reporteDao.PedidosPorEstado();
            return Ok(resultado);
        }
    }
}
