using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongV5.Models;

/// <summary>
/// DTO de entrada para crear/actualizar una canción.
/// Se usa un record (inmutable) para no exponer el Id: el cliente no debe poder fijarlo.
/// </summary>
public record SongRequest(
    [property: Required, MaxLength(50)] string SongName,
    [property: Required, MaxLength(255)] string SongPath,
    int? Plays);
