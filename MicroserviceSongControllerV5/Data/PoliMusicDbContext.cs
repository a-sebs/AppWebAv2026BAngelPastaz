using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// DbContext de Entity Framework Core: representa la sesión con la BDD BDD_PoliMusic_Song.
/// Las opciones (proveedor SQL Server + cadena de conexión) se inyectan desde Program.cs.
/// </summary>
public class PoliMusicDbContext(DbContextOptions<PoliMusicDbContext> options) : DbContext(options)
{
    public DbSet<Song> Songs => Set<Song>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // La tabla ya existe (script SQL), no se usan migraciones; solo se respeta el nombre de la PK.
        modelBuilder.Entity<Song>()
            .HasKey(s => s.IdSong)
            .HasName("PK_TBL_SONG_MS");
    }
}
