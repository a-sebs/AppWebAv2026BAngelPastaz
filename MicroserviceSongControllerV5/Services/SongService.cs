using MicroserviceSongControllerV5.DTOs;
using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Repositories;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Implementación del servicio: traduce DTOs a entidades y orquesta el repositorio.
/// </summary>
public class SongService(ISongRepository repository) : ISongService
{
    public Task<List<Song>> GetAllAsync() => repository.GetAllAsync();

    public Task<Song?> GetByIdAsync(int id) => repository.GetByIdAsync(id);

    public async Task<Song> CreateAsync(SongRequest request)
    {
        var song = new Song
        {
            SongName = request.SongName,
            SongPath = request.SongPath,
            Plays = request.Plays
        };
        await repository.AddAsync(song);
        await repository.SaveChangesAsync(); // Tras el INSERT, song.IdSong ya tiene el IDENTITY.
        return song;
    }

    public async Task<Song?> UpdateAsync(int id, SongRequest request)
    {
        var song = await repository.FindTrackedAsync(id);
        if (song is null) return null;

        song.SongName = request.SongName;
        song.SongPath = request.SongPath;
        song.Plays = request.Plays;
        await repository.SaveChangesAsync();
        return song;
    }

    public Task<bool> DeleteAsync(int id) => repository.DeleteAsync(id);
}
