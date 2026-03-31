using Microsoft.AspNetCore.Mvc;
using Proyecto_Pasteleria_MVC.Models;

namespace Proyecto_Pasteleria_MVC.Controllers
{
    public class ReporteController : Controller
    {
        // Acción para la vista principal de reportes
        public IActionResult Index()
        {
            ViewBag.Titulo = "Reportes de Pedidos";
            return View();
        }
    }
}
