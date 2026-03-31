using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Proyecto_Pasteleria_MVC.Models;

namespace Proyecto_Pasteleria_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Redirigir al catálogo de productos si el usuario está logueado
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (!string.IsNullOrEmpty(usuarioJson))
            {
                return RedirectToAction("Index", "Producto");
            }

            // Si no está logueado, redirigir al login
            return RedirectToAction("Login", "Usuario");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult AccesoDenegado()
        {
            return View();
        }

        public IActionResult AcercaDe()
        {
            return View();
        }

        public IActionResult Contacto()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}