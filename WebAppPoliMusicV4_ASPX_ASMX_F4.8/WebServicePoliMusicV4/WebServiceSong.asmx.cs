using System.Collections.Generic;
using System.Data;
using System.Web.Services;
using WebServicePoliMusicV4.Data;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>
    /// Servicio web SOAP con las operaciones CRUD de la tabla TBL_SONG.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebServiceSong : WebService
    {
        private const string SelectSong = "SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM TBL_SONG";

        [WebMethod(Description = "Devuelve todas las canciones como DataSet (tabla TBL_SONG).")]
        public DataSet ReadDataSet()
        {
            return Db.ReadDataSet(SelectSong + " ORDER BY ID_SONG", "TBL_SONG");
        }

        [WebMethod(Description = "Devuelve todas las canciones como lista de objetos Song.")]
        public List<Song> Read()
        {
            return Db.ReadList(SelectSong + " ORDER BY ID_SONG", Song.FromRecord);
        }

        [WebMethod(Description = "Devuelve una canción por su Id (vacío si no existe).")]
        public Song ReadById(int idSong)
        {
            return Db.ReadOne(SelectSong + " WHERE ID_SONG = @ID_SONG", Song.FromRecord,
                Db.Param("@ID_SONG", idSong));
        }

        [WebMethod(Description = "Crea una canción. Devuelve las filas afectadas.")]
        public int Create(string name, string path)
        {
            return Db.Execute("INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH, PLAYS) VALUES (@SONG_NAME, @SONG_PATH, 0)",
                Db.Param("@SONG_NAME", name),
                Db.Param("@SONG_PATH", path));
        }

        [WebMethod(Description = "Actualiza nombre y ruta de una canción. Devuelve las filas afectadas.")]
        public int Update(int idSong, string name, string path)
        {
            return Db.Execute("UPDATE TBL_SONG SET SONG_NAME = @SONG_NAME, SONG_PATH = @SONG_PATH WHERE ID_SONG = @ID_SONG",
                Db.Param("@ID_SONG", idSong),
                Db.Param("@SONG_NAME", name),
                Db.Param("@SONG_PATH", path));
        }

        [WebMethod(Description = "Elimina una canción y sus relaciones (álbumes, artistas, playlists). Devuelve las filas afectadas.")]
        public int Delete(int idSong)
        {
            return Db.ExecuteInTransaction(idSong,
                "DELETE FROM TBL_TRACKLIST WHERE ID_SONG = @ID",
                "DELETE FROM TBL_PLAYER WHERE ID_SONG = @ID",
                "DELETE FROM TBL_PLAYLIST_SONG WHERE ID_SONG = @ID",
                "DELETE FROM TBL_SONG WHERE ID_SONG = @ID");
        }

        [WebMethod(Description = "Suma una reproducción a la canción. Devuelve las filas afectadas.")]
        public int IncreasePlays(int idSong)
        {
            return Db.Execute("UPDATE TBL_SONG SET PLAYS = COALESCE(PLAYS, 0) + 1 WHERE ID_SONG = @ID_SONG",
                Db.Param("@ID_SONG", idSong));
        }
    }
}
