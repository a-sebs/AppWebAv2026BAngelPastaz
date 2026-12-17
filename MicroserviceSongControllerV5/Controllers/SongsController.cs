using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador REST para TBL_SONG. Ruta base: /api/songs
/// [ApiController] habilita validación automática del modelo (400) y binding desde el body.
/// </summary>
[ApiController]
[Route("api/songs")]
[Produces("application/json")]
public class SongsController(ISongService songService) : ControllerBase
{
    // ISongService llega por el constructor gracias a AddScoped<ISongService, SongService>() en Program.cs.

    /// <summary>READ: lista todas las canciones.</summary>
    [HttpGet]
    [ProducesResponseType<List<Song>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Song>>> GetAll() =>
        Ok(await songService.GetAllAsync());

    /// <summary>READ: obtiene una canción por id.</summary>
    [HttpGet("{id:int}", Name = nameof(GetById))]
    [ProducesResponseType<Song>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id)
    {
        var song = await songService.GetByIdAsync(id);
        return song is null ? NotFound() : Ok(song);
    }

    /// <summary>CREATE: inserta una canción y devuelve 201 con la ubicación del recurso.</summary>
    [HttpPost]
    [ProducesResponseType<Song>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create(SongRequest request)
    {
        var song = await songService.CreateAsync(request);
        return CreatedAtRoute(nameof(GetById), new { id = song.IdSong }, song);
    }

    /// <summary>UPDATE: actualiza los datos de una canción existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<Song>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> Update(int id, SongRequest request)
    {
        var song = await songService.UpdateAsync(id, request);
        return song is null ? NotFound() : Ok(song);
    }

    /// <summary>DELETE: elimina una canción por id.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id) =>
        await songService.DeleteAsync(id) ? NoContent() : NotFound();
}
