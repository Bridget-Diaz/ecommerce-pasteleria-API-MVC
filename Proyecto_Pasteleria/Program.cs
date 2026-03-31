using Microsoft.Extensions.Caching.Distributed;
using Proyecto_Pasteleria.Repositorio;
using Proyecto_Pasteleria.Repositorio.DAO;
using Proyecto_Pasteleria.Repositorio.Interfaces;
using Proyecto_Pasteleria_MVC.Repositorio;

var builder = WebApplication.CreateBuilder(args);

// CONFIGURACIÓN DEL SERVIDOR
builder.Services.AddControllersWithViews();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();
builder.Services.AddHttpClient("PasteleriaAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7063/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// 📌 REGISTRO DE DEPENDENCIAS (CORREGIDO)
// Se ha consolidado el registro de ILocal en un solo lugar.
// Se usa AddScoped, que es más apropiado para servicios de base de datos.
builder.Services.AddScoped<IUsuario, usuarioDAO>();
builder.Services.AddScoped<IProducto, productoDAO>();
builder.Services.AddScoped<ICarrito, CarritoDAO>();
builder.Services.AddScoped<ICategoria, categoriaDAO>();
builder.Services.AddScoped<IPedido, PedidoDAO>();
builder.Services.AddScoped<IReporte, ReporteDAO>();


// 📌 El registro de IConfiguration para localDAO ya no es necesario aquí,
// ya que AddScoped se encarga de resolver la dependencia del constructor.

// CONFIGURACIÓN DE CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddCors(options =>
{
    options.AddPolicy("Todo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});



// CONFIGURACIÓN DE CACHE
builder.Services.AddDistributedMemoryCache();
builder.Services.AddMemoryCache();

// Agregar logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

// Resto de la configuración...

// CONFIGURACIÓN DE SESIONES
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// CONFIGURE THE HTTP REQUEST PIPELINE

// PRIMERO Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Pasteleria API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// LUEGO Routing
app.UseRouting();

// LUEGO CORS (¡ESTE ES EL LUGAR CORRECTO!)
app.UseCors("AllowAll");

// LUEGO Authentication & Authorization
app.UseAuthorization();

// LUEGO Sesiones
app.UseSession();

// LUEGO Mapeo de controllers
app.MapControllers();

// Endpoint de health check
app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy",
    timestamp = DateTime.UtcNow,
    message = "API de Pasteleria funcionando"
}));

// Redirigir raíz a Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapGet("/", () => Results.Redirect("/swagger"));
}

// Manejo de errores (CORREGIDO)
app.UseExceptionHandler("/error");
app.Map("/error", (HttpContext context) =>
{
    var exception = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    return Results.Problem(
        title: "Error en Pasteleria API",
        detail: exception?.Message, // ✅ CORREGIDO: detail: en lugar de detail =
        statusCode: StatusCodes.Status500InternalServerError
    );
});
app.UseCors("Todo");
app.Run();
