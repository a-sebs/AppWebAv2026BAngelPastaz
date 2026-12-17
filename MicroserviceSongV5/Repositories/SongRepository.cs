using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Repositories;

/// <summary>
/// Implementación del repositorio con EF Core. El DbContext llega por el constructor (DI).
/// </summary>
public class SongRepository(PoliMusicDbContext db) : ISongRepository
{
    // AsNoTracking: solo lectura, EF no necesita seguir los cambios de estas entidades.
    public Task<List<Song>> GetAllAsync() =>
        db.Songs.AsNoTracking().OrderBy(s => s.IdSong).ToListAsync();

    public Task<Song?> GetByIdAsync(int id) =>
        db.Songs.AsNoTracking().FirstOrDefaultAsync(s => s.IdSong == id);

    public async Task<Song> CreateAsync(SongRequest request)
    {
        var song = new Song
        {
            SongName = request.SongName,
            SongPath = request.SongPath,
            Plays = request.Plays
        };
        db.Songs.Add(song);
        // SaveChanges ejecuta el INSERT y completa IdSong con el valor IDENTITY generado.
        await db.SaveChangesAsync();
        return song;
    }

    public async Task<Song?> UpdateAsync(int id, SongRequest request)
    {
        var song = await db.Songs.FindAsync(id);
        if (song is null) return null;

        song.SongName = request.SongName;
        song.SongPath = request.SongPath;
        song.Plays = request.Plays;
        await db.SaveChangesAsync(); // EF genera el UPDATE solo con las columnas modificadas.
        return song;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        // ExecuteDeleteAsync emite un DELETE directo sin cargar la entidad; devuelve filas afectadas.
        var rows = await db.Songs.Where(s => s.IdSong == id).ExecuteDeleteAsync();
        return rows > 0;
    }
}
