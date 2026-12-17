using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>
/// Implementación con EF Core. El DbContext se recibe por constructor (inyección de dependencias).
/// </summary>
public class SongRepository(PoliMusicDbContext db) : ISongRepository
{
    // AsNoTracking para consultas de solo lectura (más eficiente).
    public Task<List<Song>> GetAllAsync() =>
        db.Songs.AsNoTracking().OrderBy(s => s.IdSong).ToListAsync();

    public Task<Song?> GetByIdAsync(int id) =>
        db.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.IdSong == id);

    // Con seguimiento: EF detecta los cambios y los persiste en SaveChangesAsync.
    public async Task<Song?> FindTrackedAsync(int id) =>
        await db.Songs.FindAsync(id);

    public async Task AddAsync(Song song) =>
        await db.Songs.AddAsync(song);

    public Task SaveChangesAsync() => db.SaveChangesAsync();

    public async Task<bool> DeleteAsync(int id) =>
        await db.Songs.Where(s => s.IdSong == id).ExecuteDeleteAsync() > 0;
}
