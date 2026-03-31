using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Proyecto_Pasteleria_MVC.Models;
using System.Text;

namespace Proyecto_Pasteleria_MVC.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly string apiUrl = "https://localhost:7063/api/CategoriaApi";

        // ======= Lista de Categorías (accesible para todos) =======
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            List<Categoria> categorias = new List<Categoria>();

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync(apiUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        categorias = JsonConvert.DeserializeObject<List<Categoria>>(result);
                    }
                    else
                    {
                        TempData["Error"] = "Error al cargar las categorías";
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
            }

            // Verificar si es administrador
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (!string.IsNullOrEmpty(usuarioJson))
            {
                var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);
                ViewBag.EsAdministrador = usuario.rol == "Administrador";
            }
            else
            {
                ViewBag.EsAdministrador = false;
            }

            return View(categorias);
        }

        // ======= Crear Categoría (solo administradores) =======
        [HttpGet]
        public IActionResult Crear()
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Categoria categoria)
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            if (ModelState.IsValid)
            {
                try
                {
                    using (var client = new HttpClient())
                    {
                        var json = JsonConvert.SerializeObject(categoria);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        var response = await client.PostAsync(apiUrl, content);
                        if (response.IsSuccessStatusCode)
                        {
                            TempData["Success"] = "Categoría creada correctamente";
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            var errorContent = await response.Content.ReadAsStringAsync();
                            ModelState.AddModelError(string.Empty, "Error al crear la categoría: " + errorContent);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error de conexión: {ex.Message}");
                }
            }

            return View(categoria);
        }

        // ======= Editar Categoría (solo administradores) =======
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            Categoria categoria = null;

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync($"{apiUrl}/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        categoria = JsonConvert.DeserializeObject<Categoria>(result);
                    }
                    else
                    {
                        TempData["Error"] = "Error al cargar la categoría";
                        return RedirectToAction("Index");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return RedirectToAction("Index");
            }

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Categoria categoria)
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            if (id != categoria.idcategoria)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    using (var client = new HttpClient())
                    {
                        var json = JsonConvert.SerializeObject(categoria);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        var response = await client.PutAsync($"{apiUrl}/{id}", content);
                        if (response.IsSuccessStatusCode)
                        {
                            TempData["Success"] = "Categoría actualizada correctamente";
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            var errorContent = await response.Content.ReadAsStringAsync();
                            ModelState.AddModelError(string.Empty, "Error al actualizar la categoría: " + errorContent);
                        }
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Error de conexión: {ex.Message}");
                }
            }

            return View(categoria);
        }

        // ======= Eliminar Categoría (solo administradores) =======
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            Categoria categoria = null;

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync($"{apiUrl}/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        categoria = JsonConvert.DeserializeObject<Categoria>(result);
                    }
                    else
                    {
                        TempData["Error"] = "Error al cargar la categoría";
                        return RedirectToAction("Index");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return RedirectToAction("Index");
            }

            if (categoria == null)
            {
                return NotFound();
            }

            return View(categoria);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.DeleteAsync($"{apiUrl}/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        TempData["Success"] = "Categoría eliminada correctamente";
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        TempData["Error"] = "Error al eliminar la categoría: " + errorContent;
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // ======= Método auxiliar para verificar administrador =======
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