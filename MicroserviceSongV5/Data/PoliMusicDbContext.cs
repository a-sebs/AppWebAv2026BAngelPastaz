using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Data;

/// <summary>
/// DbContext de Entity Framework Core: representa la sesión con la BDD BDD_PoliMusic_Song.
/// Las opciones (proveedor SQL Server + cadena de conexión) se inyectan desde Program.cs.
/// </summary>
public class PoliMusicDbContext(DbContextOptions<PoliMusicDbContext> options) : DbContext(options)
{
    // Cada DbSet corresponde a una tabla; aquí solo TBL_SONG.
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Nombre de la PK tal como existe en la BDD (la tabla ya existe; no usamos migraciones).
        modelBuilder.Entity<Song>()
            .HasKey(s => s.IdSong)
            .HasName("PK_TBL_SONG_MS");
    }
}
