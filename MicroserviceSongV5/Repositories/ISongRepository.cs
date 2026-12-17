using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Repositories;

/// <summary>
/// Contrato del repositorio de canciones: abstrae el acceso a datos de los endpoints.
/// </summary>
public interface ISongRepository
{
    Task<List<Song>> GetAllAsync();
    Task<Song?> GetByIdAsync(int id);
    Task<Song> CreateAsync(SongRequest request);
    Task<Song?> UpdateAsync(int id, SongRequest request);
    Task<bool> DeleteAsync(int id);
}
