using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entidad que representa una fila de la tabla TBL_SONG.
/// Los atributos [Table] y [Column] mapean los nombres en C# a los nombres reales de la BDD.
/// </summary>
[Table("TBL_SONG")]
public class Song
{
    // Clave primaria IDENTITY(1,1): la genera SQL Server al insertar.
    [Key]
    [Column("ID_SONG")]
    public int IdSong { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("SONG_NAME", TypeName = "varchar(50)")]
    public string SongName { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    [Column("SONG_PATH", TypeName = "varchar(255)")]
    public string SongPath { get; set; } = string.Empty;

    // Columna que admite NULL, por eso es int? (nullable).
    [Column("PLAYS")]
    public int? Plays { get; set; }
}
