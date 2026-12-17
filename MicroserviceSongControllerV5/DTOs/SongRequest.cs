using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.DTOs;

/// <summary>
/// DTO de entrada para crear/actualizar una canción (no expone el Id).
/// Con [ApiController], las DataAnnotations se validan solas y devuelven 400 si fallan.
/// </summary>
public class SongRequest
{
    [Required, MaxLength(50)]
    public string SongName { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string SongPath { get; set; } = string.Empty;

    public int? Plays { get; set; }
}
