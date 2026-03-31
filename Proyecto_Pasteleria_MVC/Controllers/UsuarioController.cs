using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Proyecto_Pasteleria_MVC.Models;
using System.Text;

namespace Proyecto_Pasteleria_MVC.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly string apiUrl = "https://localhost:7063/api/usuarios";

        // ======= Página Login =======
        [HttpGet]
        public IActionResult Login()
        {
            ViewBag.Mensaje = "BIENVENIDO";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(Usuario usuario)
        {
            using var client = new HttpClient();
            var json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{apiUrl}/login", content);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                var usuarioLogueado = JsonConvert.DeserializeObject<Usuario>(result);

                Console.WriteLine($"🔐 Usuario logueado: {usuarioLogueado.idusuario} - {usuarioLogueado.nombre}");

                // ✅ ELIMINAR ESTO - NO LIMPIAR EL CARRITO AL LOGIN
                // await Task.Run(() => _carritoDAO.DesactivarCarrito(usuario.idusuario));

                // Guardar en sesión
                HttpContext.Session.SetString("Usuario", result);

                return RedirectToAction("Bienvenida", new
                {
                    nombre = usuarioLogueado.nombre,
                    rol = usuarioLogueado.rol
                });
            }
            else
            {
                ViewBag.Mensaje = "Usuario o contraseña incorrectos. Intente nuevamente o regístrese.";
                return View();
            }
        }

        // ======= Página de Bienvenida =======
        [HttpGet]
        public IActionResult Bienvenida(string nombre, string rol)
        {
            ViewBag.Nombre = nombre;
            ViewBag.Rol = rol;
            return View();
        }

        // ======= Redirigir al Catálogo =======
        [HttpPost]
        public IActionResult IrAlCatalogo()
        {
            // Verificar si es administrador
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (!string.IsNullOrEmpty(usuarioJson))
            {
                var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);
                if (usuario.rol == "Administrador")
                {
                    return RedirectToAction("Index", "Producto", new { admin = true });
                }
            }

            return RedirectToAction("Index", "Producto");
        }

        // ======= Página Registro =======
        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(Usuario usuario)
        {
            usuario.rol = "Cliente"; // fuerza rol cliente

            using var client = new HttpClient();
            var json = JsonConvert.SerializeObject(usuario);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{apiUrl}/registro", content);
            ViewBag.Mensaje = await response.Content.ReadAsStringAsync();

            // Después de registrarse, volvemos al login
            if (response.IsSuccessStatusCode)
                return RedirectToAction("Login");

            return View();
        }

        // ======= Cerrar sesión =======
        // ✅ DEBE SER HttpGet
        [HttpGet]
        public IActionResult Logout()
        {
            // ✅ SOLO LIMPIAR LA SESIÓN - NO LIMPIAR EL CARRITO
            HttpContext.Session.Remove("Usuario");
            TempData["Success"] = "Sesión cerrada correctamente";
            return RedirectToAction("Login");

            // ❌ SE ELIMINA POR COMPLETO la llamada a la API para limpiar el carrito
        }

        // Este método SÍ existe en el MVC Controller
        private Usuario GetUsuarioActual()
        {
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            return usuarioJson != null ? JsonConvert.DeserializeObject<Usuario>(usuarioJson) : null;
        }
    }
}