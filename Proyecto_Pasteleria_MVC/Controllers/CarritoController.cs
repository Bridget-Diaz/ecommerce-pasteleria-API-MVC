using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Proyecto_Pasteleria_MVC.Models;
using System.Text;

namespace Proyecto_Pasteleria_MVC.Controllers
{
    public class CarritoController : Controller
    {
        private readonly string apiUrl = "https://localhost:7063/api/CarritoApi";
        private readonly HttpClient _httpClient;

        public CarritoController()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        // ======= LISTAR CARRITO DEL USUARIO =======
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuarioJson))
            {
                TempData["Error"] = "Debes iniciar sesión para ver el carrito.";
                return RedirectToAction("Login", "Usuario");
            }

            var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);

            try
            {
                var response = await _httpClient.GetAsync($"{apiUrl}/usuario/{usuario.idusuario}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var carrito = JsonConvert.DeserializeObject<Carrito>(result);
                    return View(carrito ?? new Carrito { detalles = new List<CarritoDetalle>() });
                }
                else
                {
                    TempData["Error"] = $"Error: {response.StatusCode} - {response.ReasonPhrase}";
                    return View(new Carrito { detalles = new List<CarritoDetalle>() });
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return View(new Carrito { detalles = new List<CarritoDetalle>() });
            }
        }

        // ======= AGREGAR PRODUCTO AL CARRITO =======
        [HttpPost]
        public async Task<IActionResult> Agregar(int idproducto, int cantidad = 1)
        {
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuarioJson))
            {
                TempData["Error"] = "Debes iniciar sesión para agregar productos al carrito.";
                return RedirectToAction("Login", "Usuario");
            }

            var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);

            try
            {
                // Crear objeto CarritoDetalle a enviar
                var json = JsonConvert.SerializeObject(new
                {
                    idproducto,
                    cantidad
                });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Llamada al endpoint correcto de la API
                var response = await _httpClient.PostAsync($"{apiUrl}/usuario/{usuario.idusuario}/agregar", content);

                if (response.IsSuccessStatusCode)
                    TempData["Mensaje"] = "✅ Producto agregado al carrito";
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = $"❌ No se pudo agregar el producto. {errorMsg}";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
            }

            return RedirectToAction("Index", "Producto");
        }

        // ======= ACTUALIZAR CANTIDAD =======
        [HttpPost]
        public async Task<IActionResult> ActualizarCantidad(int iddetalle, int cantidad)
        {
            try
            {
                var response = await _httpClient.PutAsync(
                    $"{apiUrl}/detalle/{iddetalle}/cantidad/{cantidad}", null);

                if (response.IsSuccessStatusCode)
                    TempData["Mensaje"] = "🔄 Cantidad actualizada";
                else
                    TempData["Error"] = "❌ No se pudo actualizar la cantidad";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // ======= ELIMINAR PRODUCTO DEL CARRITO =======
        [HttpPost]
        public async Task<IActionResult> Eliminar(int iddetalle)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{apiUrl}/detalle/{iddetalle}");

                if (response.IsSuccessStatusCode)
                    TempData["Mensaje"] = "🗑️ Producto eliminado del carrito";
                else
                    TempData["Error"] = "❌ No se pudo eliminar el producto";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // ======= CHECKOUT =======
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuarioJson))
            {
                TempData["Error"] = "Debes iniciar sesión para realizar la compra.";
                return RedirectToAction("Login", "Usuario");
            }

            var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);

            try
            {
                // Obtener carrito pendiente del usuario
                var responseCarrito = await _httpClient.GetAsync($"{apiUrl}/usuario/{usuario.idusuario}");
                if (!responseCarrito.IsSuccessStatusCode)
                {
                    TempData["Error"] = "❌ No se encontró un carrito pendiente";
                    return RedirectToAction("Index");
                }

                var resultCarrito = await responseCarrito.Content.ReadAsStringAsync();
                var carrito = JsonConvert.DeserializeObject<Carrito>(resultCarrito);

                if (carrito == null || carrito.detalles.Count == 0)
                {
                    TempData["Error"] = "❌ No hay productos en el carrito";
                    return RedirectToAction("Index");
                }

                // Checkout
                var response = await _httpClient.PostAsync($"{apiUrl}/{carrito.idcarrito}/checkout", null);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Mensaje"] = "✅ Compra realizada correctamente";
                    return RedirectToAction("Index", "Producto");
                }
                else
                {
                    TempData["Error"] = "❌ No se pudo completar la compra";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
