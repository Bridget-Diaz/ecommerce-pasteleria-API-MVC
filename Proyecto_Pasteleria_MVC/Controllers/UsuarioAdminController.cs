using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Proyecto_Pasteleria_MVC.Models;
using System.Text;

namespace Proyecto_Pasteleria_MVC.Controllers
{
    public class UsuarioAdminController : Controller
    {
        private readonly string apiUrl = "https://localhost:7063/api/UsuarioApi";

        // GET: UsuarioAdmin
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            try
            {
                using var client = new HttpClient();
                var response = await client.GetAsync(apiUrl);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var usuarios = JsonConvert.DeserializeObject<List<Usuario>>(result);
                    return View(usuarios ?? new List<Usuario>());
                }
                else
                {
                    TempData["Error"] = "Error al cargar los usuarios";
                    return View(new List<Usuario>());
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return View(new List<Usuario>());
            }
        }

        // POST: UsuarioAdmin/Desactivar/{id}
        // POST: UsuarioAdmin/Desactivar/{id}
        [HttpPut] // ✅ CAMBIAR A HttpPut
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(string id)
        {
            if (!EsAdministrador())
                return Json(new { success = false, message = "Acceso denegado" });

            try
            {
                using var client = new HttpClient();

                // ✅ AGREGAR headers para CORS y contenido
                var request = new HttpRequestMessage(HttpMethod.Put, $"{apiUrl}/desactivar/{id}");
                request.Headers.Add("X-Requested-With", "XMLHttpRequest");

                var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<dynamic>(result);
                    return Json(new { success = true, message = data?.message ?? "Usuario desactivado correctamente" });
                }
                else
                {
                    return Json(new { success = false, message = $"Error al desactivar usuario: {response.StatusCode}" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // POST: UsuarioAdmin/Activar/{id}
        [HttpPut] // ✅ CAMBIAR A HttpPut
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activar(string id)
        {
            if (!EsAdministrador())
                return Json(new { success = false, message = "Acceso denegado" });

            try
            {
                using var client = new HttpClient();

                // ✅ AGREGAR headers para CORS y contenido
                var request = new HttpRequestMessage(HttpMethod.Put, $"{apiUrl}/activar/{id}");
                request.Headers.Add("X-Requested-With", "XMLHttpRequest");

                var response = await client.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<dynamic>(result);
                    return Json(new { success = true, message = data?.message ?? "Usuario activado correctamente" });
                }
                else
                {
                    return Json(new { success = false, message = $"Error al activar usuario: {response.StatusCode}" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        private bool EsAdministrador()
        {
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (!string.IsNullOrEmpty(usuarioJson))
            {
                var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);
                return usuario?.rol == "Administrador";
            }
            return false;
        }
    }
}