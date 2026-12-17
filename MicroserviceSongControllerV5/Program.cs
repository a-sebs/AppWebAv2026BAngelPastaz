using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Repositories;
using MicroserviceSongControllerV5.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- 1) Registro de servicios en el contenedor de inyección de dependencias ----------

// Habilita los controladores (clases en /Controllers que heredan de ControllerBase).
builder.Services.AddControllers();

// DbContext con SQL Server; la cadena viene de appsettings.json -> ConnectionStrings:PoliMusicDb.
builder.Services.AddDbContext<PoliMusicDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PoliMusicDb")));

// Interfaces con sus implementaciones (Scoped = una instancia por petición HTTP).
// Cadena de dependencias: SongsController -> ISongService -> ISongRepository -> PoliMusicDbContext
builder.Services.AddScoped<ISongRepository, SongRepository>();
builder.Services.AddScoped<ISongService, SongService>();

// Documento OpenAPI nativo de .NET (en /openapi/v1.json).
builder.Services.AddOpenApi();

var app = builder.Build();

// ---------- 2) Pipeline HTTP (middleware) ----------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    // Swagger UI en /swagger, leyendo el documento OpenAPI anterior.
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "MicroserviceSongControllerV5 v1");
        options.DocumentTitle = "MicroserviceSongControllerV5 - Controllers";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Mapea las rutas declaradas con atributos [Route]/[HttpGet]... en los controladores.
app.MapControllers();

app.Run();
