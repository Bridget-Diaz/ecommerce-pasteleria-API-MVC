var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "Pasteleria.Session";
});
builder.Services.AddHttpClient("PasteleriaAPI", client =>
{
    client.BaseAddress = new Uri("https://localhost:7063/");
    client.Timeout = TimeSpan.FromSeconds(30);
});
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseSession(); // <--- importante para sesiones
app.UseAuthorization();

// Página de inicio: Login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Usuario}/{action=Login}/{id?}");

app.Run();
