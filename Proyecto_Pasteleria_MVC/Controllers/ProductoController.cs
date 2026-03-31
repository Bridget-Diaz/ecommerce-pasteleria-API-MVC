    using Microsoft.AspNetCore.Mvc;
    using Newtonsoft.Json;
    using Proyecto_Pasteleria_MVC.Models;
    using System.Text;

    namespace Proyecto_Pasteleria_MVC.Controllers
    {
        public class ProductoController : Controller
        {
            private readonly string apiUrl = "https://localhost:7063/api/ProductoApi";
            private readonly string apiCategoriasUrl = "https://localhost:7063/api/CategoriaApi";
            private readonly HttpClient _httpClient;

            public ProductoController()
            {
                _httpClient = new HttpClient();
                _httpClient.Timeout = TimeSpan.FromSeconds(30);
            }

            // ======= LISTA DE PRODUCTOS CON FILTROS =======
            [HttpGet]
            public async Task<IActionResult> Index(string search = "", int categoriaId = 0)
            {
                try
                {
                    // Obtener todos los productos
                    var response = await _httpClient.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        var productos = JsonConvert.DeserializeObject<List<Producto>>(result);

                        // Aplicar filtros
                        if (!string.IsNullOrEmpty(search))
                        {
                            productos = productos.Where(p =>
                                p.nombre.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                p.descripcion.Contains(search, StringComparison.OrdinalIgnoreCase))
                                .ToList();
                        }

                        if (categoriaId > 0)
                        {
                            productos = productos.Where(p => p.idcategoria == categoriaId).ToList();
                        }

                        // Obtener categorías para el dropdown
                        var categoriasResponse = await _httpClient.GetAsync(apiCategoriasUrl);
                        if (categoriasResponse.IsSuccessStatusCode)
                        {
                            var categoriasResult = await categoriasResponse.Content.ReadAsStringAsync();
                            var categorias = JsonConvert.DeserializeObject<List<Categoria>>(categoriasResult);
                            ViewBag.Categorias = categorias;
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

                        // Pasar los filtros actuales a la vista
                        ViewBag.SearchTerm = search;
                        ViewBag.CategoriaSeleccionada = categoriaId;

                        return View(productos ?? new List<Producto>());
                    }
                    else
                    {
                        ViewBag.Error = $"Error: {response.StatusCode} - {response.ReasonPhrase}";
                        return View(new List<Producto>());
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Error = $"Error de conexión: {ex.Message}";
                    return View(new List<Producto>());
                }
            }

            [HttpGet("Detalles/{id}")]
            public async Task<IActionResult> Detalles(int id)
            {
                // ✅ VALIDAR ID VÁLIDO
                if (id <= 0)
                {
                    TempData["Error"] = "ID de producto inválido";
                    return RedirectToAction("Index");
                }

                Console.WriteLine($"🔍 Solicitando detalles para producto ID: {id}");

                try
                {
                    var response = await _httpClient.GetAsync($"{apiUrl}/{id}");
                    Console.WriteLine($"📦 Response status: {response.StatusCode}");

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        var producto = JsonConvert.DeserializeObject<Producto>(result);

                        if (producto == null)
                        {
                            TempData["Error"] = "Producto no encontrado";
                            return RedirectToAction("Index");
                        }

                        Console.WriteLine($"✅ Producto cargado: {producto.idproducto} - {producto.nombre}");
                        return View(producto);
                    }
                    else
                    {
                        Console.WriteLine($"❌ Error API: {response.StatusCode}");
                        TempData["Error"] = "Error al cargar el producto";
                        return RedirectToAction("Index");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"💥 Exception: {ex.Message}");
                    TempData["Error"] = "Error de conexión";
                    return RedirectToAction("Index");
                }
            }
        // ======= CREAR PRODUCTO (SOLO ADMIN) =======
        [HttpGet("Crear")]
        public async Task<IActionResult> Crear()
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            // Garantizar que siempre haya una lista, aunque esté vacía
            var categorias = await ObtenerCategorias();
            ViewBag.Categorias = categorias ?? new List<Categoria>();

            return View(new Producto());
        }

        [HttpPost("Crear")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Producto producto)
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            if (ModelState.IsValid)
            {
                try
                {
                    var json = JsonConvert.SerializeObject(producto);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");

                    var response = await _httpClient.PostAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                        return RedirectToAction("Index");
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        ModelState.AddModelError("", $"Error al crear producto: {errorContent}");
                    }
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error de conexión: {ex.Message}");
                }
            }

            // Recargar categorías si hay error de validación
            var categorias = await ObtenerCategorias();
            ViewBag.Categorias = categorias ?? new List<Categoria>();
            return View(producto);
        }




        // ======= EDITAR PRODUCTO (SOLO ADMIN) =======
        [HttpGet("Editar/{id}")]
            public async Task<IActionResult> Editar(int id)
            {
                if (!EsAdministrador())
                    return RedirectToAction("AccesoDenegado", "Home");

                try
                {
                    var response = await _httpClient.GetAsync($"{apiUrl}/{id}");

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        var producto = JsonConvert.DeserializeObject<Producto>(result);

                        if (producto == null)
                        {
                            TempData["Error"] = "Producto no encontrado";
                            return RedirectToAction("Index");
                        }

                        return View(producto);
                    }
                    else
                    {
                        TempData["Error"] = $"Error: {response.StatusCode} - {response.ReasonPhrase}";
                        return RedirectToAction("Index");
                    }
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"Error de conexión: {ex.Message}";
                    return RedirectToAction("Index");
                }
            }

            [HttpPost("Editar/{id}")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Editar(int id, Producto producto)
            {
                if (!EsAdministrador())
                    return RedirectToAction("AccesoDenegado", "Home");

                if (id != producto.idproducto)
                {
                    ModelState.AddModelError("", "ID del producto no coincide");
                    return View(producto);
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        var json = JsonConvert.SerializeObject(producto);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        var response = await _httpClient.PutAsync($"{apiUrl}/{id}", content);

                        if (response.IsSuccessStatusCode)
                            return RedirectToAction("Index");
                        else
                        {
                            var errorContent = await response.Content.ReadAsStringAsync();
                            ModelState.AddModelError("", $"Error al actualizar producto: {errorContent}");
                        }
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", $"Error de conexión: {ex.Message}");
                    }
                }

                return View(producto);
            }

        // ======= ELIMINAR PRODUCTO (SOLO ADMIN) =======
        [HttpGet("Eliminar/{id}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            try
            {
                var response = await _httpClient.GetAsync($"{apiUrl}/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadAsStringAsync();
                    var producto = JsonConvert.DeserializeObject<Producto>(result);

                    if (producto == null)
                    {
                        TempData["Error"] = "Producto no encontrado";
                        return RedirectToAction("Index");
                    }

                    return View(producto);
                }
                else
                {
                    TempData["Error"] = $"Error: {response.StatusCode} - {response.ReasonPhrase}";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // Acción POST corregida
        [HttpPost("Eliminar/{id}"), ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            if (!EsAdministrador())
                return RedirectToAction("AccesoDenegado", "Home");

            try
            {
                var response = await _httpClient.DeleteAsync($"{apiUrl}/{id}");

                if (response.IsSuccessStatusCode)
                    return RedirectToAction("Index");
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = $"Error al eliminar producto: {errorContent}";
                    return RedirectToAction("Eliminar", new { id });
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return RedirectToAction("Eliminar", new { id });
            }
        }


        // ======= MÉTODO AUXILIAR PARA VERIFICAR ADMIN =======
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


            // ======= MÉTODO AUXILIAR PARA OBTENER CATEGORÍAS =======
            private async Task<List<Categoria>> ObtenerCategorias()
            {
                try
                {
                    var response = await _httpClient.GetAsync(apiCategoriasUrl);
                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadAsStringAsync();
                        return JsonConvert.DeserializeObject<List<Categoria>>(result) ?? new List<Categoria>();
                    }
                }
                catch
                {
                    // Si hay error, retornar lista vacía
                }
                return new List<Categoria>();
            }

        }
    }