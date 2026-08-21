using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Repositories;
using SistemaAlmacen.MVC.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios para Web API
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.Name = ".SistemaAlmacen.Sesion";
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddHttpClient<ApiClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["Api:BaseUrl"] ?? "https://localhost:7089/"));

// OpenAPI
builder.Services.AddOpenApi();

// Registro de la fábrica de conexiones
builder.Services.AddScoped<DbConnectionFactory>();
builder.Services.AddScoped<CategoriaRepository>();
builder.Services.AddScoped<SistemaAlmacen.API.Repositories.UbicacionRepository>();
builder.Services.AddScoped<BienRepository>();
builder.Services.AddScoped<MovimientoRepository>();
builder.Services.AddScoped<DetalleMovimientoRepository>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<RolRepository>();
builder.Services.AddScoped<RequerimientoRepository>();
builder.Services.AddScoped<DetalleRequerimientoRepository>();
var app = builder.Build();

// Configuración del pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

// Mapear los Controllers
app.MapControllers();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
