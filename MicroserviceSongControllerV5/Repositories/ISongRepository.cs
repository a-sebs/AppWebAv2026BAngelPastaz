using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>
/// Capa de acceso a datos: solo sabe leer/escribir entidades Song.
/// </summary>
public interface ISongRepository
{
    Task<List<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task<Song?> FindTrackedAsync(int id);
    Task AddAsync(Song song);
    Task SaveChangesAsync();
    Task<bool> DeleteAsync(int id);
}
