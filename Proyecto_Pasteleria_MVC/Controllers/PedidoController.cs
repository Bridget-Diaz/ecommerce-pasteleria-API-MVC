using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Proyecto_Pasteleria_MVC.Models;
using System.Drawing.Printing;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;


namespace Proyecto_Pasteleria_MVC.Controllers
{
    public class PedidoController : Controller
    {
        private readonly string apiUrl = "https://localhost:7063/api/PedidoApi";
        private readonly HttpClient _httpClient;


        public PedidoController()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }


        [HttpGet]
        public IActionResult Finalizar()
        {
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuarioJson))
            {
                TempData["Error"] = "Debes iniciar sesión para finalizar la compra.";
                return RedirectToAction("Login", "Usuario");
            }

            var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);

            var model = new FinalizarPedidoViewModel
            {
                idusuario = usuario.idusuario
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Finalizar(FinalizarPedidoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Por favor completa todos los campos requeridos.";
                return View(model);
            }

            try
            {
                var json = JsonConvert.SerializeObject(model);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{apiUrl}/finalizar", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = $"❌ Error al finalizar la compra: {errorMsg}";
                    return View(model);
                }

                var resultJson = await response.Content.ReadAsStringAsync();
                var pedidoCreado = JsonConvert.DeserializeObject<Pedido>(resultJson);

                if (pedidoCreado == null || pedidoCreado.idpedido <= 0)
                {
                    TempData["Error"] = "❌ No se pudo generar el pedido. Intente nuevamente.";
                    return View(model);
                }

                return RedirectToAction("Confirmacion", new { idpedido = pedidoCreado.idpedido });
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Error de conexión: {ex.Message}";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Confirmacion(int idpedido)
        {
            if (idpedido <= 0)
            {
                TempData["Error"] = "❌ Pedido inválido.";
                return RedirectToAction("Index", "Producto");
            }

            try
            {
                var response = await _httpClient.GetAsync($"{apiUrl}/{idpedido}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "❌ No se pudo obtener la información del pedido.";
                    return RedirectToAction("Index", "Producto");
                }

                var result = await response.Content.ReadAsStringAsync();
                var pedido = JsonConvert.DeserializeObject<Pedido>(result);

                if (pedido == null)
                {
                    TempData["Error"] = "❌ No se encontró el pedido solicitado.";
                    return RedirectToAction("Index", "Producto");
                }

                return View(pedido);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Error de conexión: {ex.Message}";
                return RedirectToAction("Index", "Producto");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Historial()
        {
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuarioJson))
            {
                TempData["Error"] = "Debes iniciar sesión para ver tus pedidos.";
                return RedirectToAction("Login", "Usuario");
            }

            var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);

            try
            {
                var response = await _httpClient.GetAsync($"{apiUrl}/historial/{usuario.idusuario}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "❌ No se pudo obtener tus pedidos.";
                    return RedirectToAction("Index", "Producto");
                }

                var result = await response.Content.ReadAsStringAsync();
                var pedidos = JsonConvert.DeserializeObject<List<Pedido>>(result);

                return View(pedidos);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ Error de conexión: {ex.Message}";
                return RedirectToAction("Index", "Producto");
            }
        }
        [HttpGet]
        public async Task<IActionResult> Detalle(int idpedido)
        {
            if (idpedido <= 0)
            {
                TempData["Error"] = "Pedido inválido.";
                return RedirectToAction("Historial");
            }

            try
            {
                var response = await _httpClient.GetAsync($"{apiUrl}/{idpedido}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "No se pudo obtener la información del pedido.";
                    return RedirectToAction("Historial");
                }

                var result = await response.Content.ReadAsStringAsync();
                var pedido = JsonConvert.DeserializeObject<Pedido>(result);

                if (pedido == null)
                {
                    TempData["Error"] = "No se encontró el pedido solicitado.";
                    return RedirectToAction("Historial");
                }

                return View(pedido);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return RedirectToAction("Historial");
            }
        }
        [HttpGet]
        public async Task<IActionResult> DescargarPDF(int idpedido)
        {
            // 1️⃣ Obtener el pedido desde tu API
            var response = await _httpClient.GetAsync($"{apiUrl}/{idpedido}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var result = await response.Content.ReadAsStringAsync();
            var pedido = JsonConvert.DeserializeObject<Pedido>(result);
            if (pedido == null)
                return NotFound();

            // 2️⃣ Crear el PDF
            using (MemoryStream stream = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
                PdfWriter.GetInstance(doc, stream);
                doc.Open();

                // --- Aquí va todo el código que te pasé antes ---
                // 2.1 Logo y título
                if (!string.IsNullOrEmpty("wwwroot/img/logo.png")) // reemplaza con tu logo real
                {
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance("wwwroot/img/logo.png");
                    logo.ScaleAbsolute(100f, 50f);
                    logo.Alignment = Element.ALIGN_LEFT;
                    doc.Add(logo);
                }

                Paragraph titulo = new Paragraph($"Pedido #{pedido.idpedido}", FontFactory.GetFont("Arial", 18, Font.BOLD, BaseColor.PINK));
                titulo.Alignment = Element.ALIGN_CENTER;
                titulo.SpacingAfter = 20f;
                doc.Add(titulo);

                // 2.2 Tabla con los productos (imagen, nombre, cantidad, precio, subtotal)
                PdfPTable table = new PdfPTable(5) { WidthPercentage = 100 };
                table.SetWidths(new float[] { 1f, 3f, 1f, 2f, 2f });

                BaseColor headerColor = new BaseColor(255, 105, 180);
                Font headerFont = FontFactory.GetFont("Arial", 12, Font.BOLD, BaseColor.WHITE);
                string[] headers = { "Imagen", "Producto", "Cant.", "Precio Unitario", "Subtotal" };
                foreach (var h in headers)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(h, headerFont));
                    cell.BackgroundColor = headerColor;
                    cell.HorizontalAlignment = Element.ALIGN_CENTER;
                    cell.Padding = 5f;
                    table.AddCell(cell);
                }

                BaseColor rowColor1 = BaseColor.WHITE;
                BaseColor rowColor2 = new BaseColor(255, 240, 245);
                bool alternate = false;

                foreach (var detalle in pedido.detalles!)
                {
                    BaseColor rowColor = alternate ? rowColor1 : rowColor2;
                    alternate = !alternate;

                    // Imagen
                    PdfPCell imgCell;
                    if (!string.IsNullOrEmpty(detalle.producto?.imagenUrl))
                    {
                        try
                        {
                            iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(detalle.producto.imagenUrl);
                            img.ScaleAbsolute(50f, 50f);
                            imgCell = new PdfPCell(img) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = rowColor };
                        }
                        catch
                        {
                            imgCell = new PdfPCell(new Phrase("No imagen")) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = rowColor };
                        }
                    }
                    else
                    {
                        imgCell = new PdfPCell(new Phrase("No imagen")) { HorizontalAlignment = Element.ALIGN_CENTER, BackgroundColor = rowColor };
                    }
                    table.AddCell(imgCell);

                    table.AddCell(new PdfPCell(new Phrase(detalle.producto?.nombre ?? "", FontFactory.GetFont("Arial", 12))) { BackgroundColor = rowColor });
                    table.AddCell(new PdfPCell(new Phrase(detalle.cantidad.ToString(), FontFactory.GetFont("Arial", 12))) { BackgroundColor = rowColor, HorizontalAlignment = Element.ALIGN_CENTER });
                    table.AddCell(new PdfPCell(new Phrase($"S/. {detalle.preciounitario:N2}", FontFactory.GetFont("Arial", 12))) { BackgroundColor = rowColor, HorizontalAlignment = Element.ALIGN_RIGHT });
                    table.AddCell(new PdfPCell(new Phrase($"S/. {detalle.subtotal:N2}", FontFactory.GetFont("Arial", 12))) { BackgroundColor = rowColor, HorizontalAlignment = Element.ALIGN_RIGHT });
                }

                doc.Add(table);

                // 2.3 Total
                PdfPTable resumen = new PdfPTable(1) { WidthPercentage = 50, HorizontalAlignment = Element.ALIGN_RIGHT };
                resumen.SpacingBefore = 10f;
                PdfPCell totalCell = new PdfPCell(new Phrase($"Total: S/. {pedido.total:N2}", FontFactory.GetFont("Arial", 14, Font.BOLD, BaseColor.PINK)));
                totalCell.HorizontalAlignment = Element.ALIGN_CENTER;
                totalCell.Padding = 8f;
                totalCell.BackgroundColor = new BaseColor(255, 240, 245);
                totalCell.Border = PdfPCell.NO_BORDER;
                resumen.AddCell(totalCell);
                doc.Add(resumen);

                // 2.4 Datos de envío
                PdfPTable envio = new PdfPTable(1) { WidthPercentage = 100 };
                envio.SpacingBefore = 20f;
                envio.SpacingAfter = 20f;
                PdfPCell envioCell = new PdfPCell();
                envioCell.Border = PdfPCell.NO_BORDER;
                envioCell.BackgroundColor = new BaseColor(255, 245, 250);
                envioCell.Padding = 10f;

                Paragraph envioText = new Paragraph($"Datos de envío:\nNombre: {pedido.facturacion?.nombreCliente}\nDirección: {pedido.facturacion?.direccion}, {pedido.facturacion?.distrito}, {pedido.facturacion?.ciudad}\nTeléfono: {pedido.facturacion?.telefono}\nEmail: {pedido.facturacion?.email}", FontFactory.GetFont("Arial", 12));
                envioCell.AddElement(envioText);
                envio.AddCell(envioCell);
                doc.Add(envio);

                doc.Close();

                // 3️⃣ Devolver PDF
                byte[] pdfBytes = stream.ToArray();
                return File(pdfBytes, "application/pdf", $"Pedido_{pedido.idpedido}.pdf");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Gestion()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{apiUrl}/admin/listar");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "No se pudieron cargar los pedidos.";
                    return View(new List<Pedido>());
                }

                var result = await response.Content.ReadAsStringAsync();
                var pedidos = JsonConvert.DeserializeObject<List<Pedido>>(result);
                return View(pedidos);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error de conexión: {ex.Message}";
                return View(new List<Pedido>());
            }
        }
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int idpedido, string nuevoEstado)
        {
            try
            {
                var json = JsonConvert.SerializeObject(new { idpedido, nuevoEstado });
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{apiUrl}/admin/estado", content);

                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "No se pudo actualizar el estado del pedido.";
                }
                else
                {
                    TempData["Exito"] = "✅ Estado actualizado correctamente.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("Gestion");
        }

        [HttpPost]
        public async Task<IActionResult> EliminarPedido(int idpedido)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{apiUrl}/eliminar/{idpedido}");

                if (!response.IsSuccessStatusCode)
                    TempData["Error"] = "No se pudo eliminar el pedido.";
                else
                    TempData["Exito"] = "✅ Pedido eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error: {ex.Message}";
            }

            return RedirectToAction("Gestion");
        }


    }
}
