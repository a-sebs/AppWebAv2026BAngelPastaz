using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using MicroserviceSongV5.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1) Registro de servicios en el contenedor de inyección de dependencias ----------

// DbContext con el proveedor SQL Server. La cadena se lee de appsettings.json -> ConnectionStrings.
// AddDbContext lo registra como Scoped: una instancia por petición HTTP.
builder.Services.AddDbContext<PoliMusicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PoliMusicDb")));

// Repositorio: se inyecta la interfaz; la implementación puede cambiarse sin tocar los endpoints.
builder.Services.AddScoped<ISongRepository, SongRepository>();

// Documento OpenAPI nativo de .NET (disponible en /openapi/v1.json).
builder.Services.AddOpenApi();

var app = builder.Build();

// ---------- 2) Configuración del pipeline HTTP (middleware) ----------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Swagger UI consume el documento OpenAPI generado arriba. URL: /swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongV5 v1");
        options.DocumentTitle = "MicroserviceSongV5 - Minimal API";
    });
}

app.UseHttpsRedirection();

// Endpoints CRUD de canciones (ver Endpoints/SongEndpoints.cs).
app.MapSongEndpoints();

app.Run();
