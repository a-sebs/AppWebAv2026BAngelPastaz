using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Capa de lógica de negocio que consume el controlador.
/// El controlador depende de esta interfaz, no de la implementación (principio de inversión de dependencias).
/// </summary>
public interface ISongService
{
    Task<List<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task<Song> CreateAsync(SongRequest request);
    Task<Song?> UpdateAsync(int id, SongRequest request);
    Task<bool> DeleteAsync(int id);
}
