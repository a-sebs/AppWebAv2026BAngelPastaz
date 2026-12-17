using System.ComponentModel.DataAnnotations;
using MicroserviceSongV5.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using MicroserviceSongV5.Repositories;

namespace MicroserviceSongV5.Endpoints;

/// <summary>
/// Endpoints CRUD de canciones con estilo Minimal API.
/// Se agrupan bajo /api/songs con MapGroup para no repetir el prefijo.
/// </summary>
public static class SongEndpoints
{
    public static RouteGroupBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/songs").WithTags("Songs");

        // READ: todas las canciones. ISongRepository se inyecta como parámetro del handler.
        group.MapGet("/", async (ISongRepository repo) =>
                TypedResults.Ok(await repo.GetAllAsync()))
            .WithName("GetSongs");

        // Los tipos Results<...> documentan en OpenAPI/Swagger todos los códigos posibles de cada endpoint.

        // READ: una canción por id. 200 si existe, 404 si no.
        group.MapGet("/{id:int}", async Task<Results<Ok<Song>, NotFound>> (int id, ISongRepository repo) =>
                await repo.GetByIdAsync(id) is { } song
                    ? TypedResults.Ok(song)
                    : TypedResults.NotFound())
            .WithName("GetSongById");

        // CREATE: inserta y responde 201 con la cabecera Location apuntando al nuevo recurso.
        group.MapPost("/", async Task<Results<CreatedAtRoute<Song>, ValidationProblem>> (SongRequest request, ISongRepository repo) =>
            {
                if (Validate(request) is { } errors) return TypedResults.ValidationProblem(errors);
                var song = await repo.CreateAsync(request);
                return TypedResults.CreatedAtRoute(song, "GetSongById", new { id = song.IdSong });
            })
            .WithName("CreateSong");

        // UPDATE: reemplaza los datos de la canción; 404 si no existe.
        group.MapPut("/{id:int}", async Task<Results<Ok<Song>, NotFound, ValidationProblem>> (int id, SongRequest request, ISongRepository repo) =>
            {
                if (Validate(request) is { } errors) return TypedResults.ValidationProblem(errors);
                return await repo.UpdateAsync(id, request) is { } song
                    ? TypedResults.Ok(song)
                    : TypedResults.NotFound();
            })
            .WithName("UpdateSong");

        // DELETE: 204 si se eliminó, 404 si no existía.
        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, ISongRepository repo) =>
                await repo.DeleteAsync(id) ? TypedResults.NoContent() : TypedResults.NotFound())
            .WithName("DeleteSong");

        return group;
    }

    /// <summary>
    /// Minimal API no valida DataAnnotations automáticamente: lo hacemos manualmente
    /// para devolver 400 en lugar de un error de BDD (p. ej. nombre de más de 50 caracteres).
    /// </summary>
    private static Dictionary<string, string[]>? Validate(SongRequest request)
    {
        var results = new List<ValidationResult>();
        if (Validator.TryValidateObject(request, new ValidationContext(request), results, true))
            return null;

        return results
            .SelectMany(r => r.MemberNames.DefaultIfEmpty(string.Empty), (r, m) => (m, r.ErrorMessage ?? "Invalid"))
            .GroupBy(x => x.m)
            .ToDictionary(g => g.Key, g => g.Select(x => x.Item2).ToArray());
    }
}
