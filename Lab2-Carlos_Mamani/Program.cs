using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// MVC + API
builder.Services.AddControllersWithViews();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API Lab02",
        Version = "v1",
        Description = "API de ejemplo para el Laboratorio 02 (Autos/Personas/Empresas)"
    });
});

var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/swagger/v1/swagger.json", "API Lab02 v1");
        o.RoutePrefix = "swagger"; // Swagger en /swagger (no reemplaza tu Home MVC)
    });
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

// Rutas MVC (Home/Views)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Rutas API (Controllers con [ApiController])
app.MapControllers();

app.Run();