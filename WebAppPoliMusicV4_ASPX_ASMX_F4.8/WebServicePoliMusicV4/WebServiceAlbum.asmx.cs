using System.Collections.Generic;
using System.Data;
using System.Web.Services;
using WebServicePoliMusicV4.Data;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>
    /// Servicio web SOAP con las operaciones CRUD de la tabla TBL_ALBUM
    /// y la gestión de sus canciones (TBL_TRACKLIST).
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebServiceAlbum : WebService
    {
        private const string SelectAlbum = "SELECT ID_ALBUM, TITLE_ALBUM, RELEASE_YEAR, ALBUM_IMAGE_PATH FROM TBL_ALBUM";

        [WebMethod(Description = "Devuelve todos los álbumes como DataSet (tabla TBL_ALBUM).")]
        public DataSet ReadDataSet()
        {
            return Db.ReadDataSet(SelectAlbum + " ORDER BY ID_ALBUM", "TBL_ALBUM");
        }

        [WebMethod(Description = "Devuelve todos los álbumes como lista de objetos Album.")]
        public List<Album> Read()
        {
            return Db.ReadList(SelectAlbum + " ORDER BY ID_ALBUM", Album.FromRecord);
        }

        [WebMethod(Description = "Devuelve un álbum por su Id (vacío si no existe).")]
        public Album ReadById(int idAlbum)
        {
            return Db.ReadOne(SelectAlbum + " WHERE ID_ALBUM = @ID_ALBUM", Album.FromRecord,
                Db.Param("@ID_ALBUM", idAlbum));
        }

        [WebMethod(Description = "Crea un álbum. releaseYear = 0 se guarda como NULL. Devuelve las filas afectadas.")]
        public int Create(string title, int releaseYear, string imagePath)
        {
            return Db.Execute(
                "INSERT INTO TBL_ALBUM (TITLE_ALBUM, RELEASE_YEAR, ALBUM_IMAGE_PATH) VALUES (@TITLE_ALBUM, @RELEASE_YEAR, @ALBUM_IMAGE_PATH)",
                Db.Param("@TITLE_ALBUM", title),
                Db.Param("@RELEASE_YEAR", Db.ZeroAsNull(releaseYear)),
                Db.Param("@ALBUM_IMAGE_PATH", Db.EmptyAsNull(imagePath)));
        }

        [WebMethod(Description = "Actualiza un álbum. Devuelve las filas afectadas.")]
        public int Update(int idAlbum, string title, int releaseYear, string imagePath)
        {
            return Db.Execute(
                "UPDATE TBL_ALBUM SET TITLE_ALBUM = @TITLE_ALBUM, RELEASE_YEAR = @RELEASE_YEAR, ALBUM_IMAGE_PATH = @ALBUM_IMAGE_PATH " +
                "WHERE ID_ALBUM = @ID_ALBUM",
                Db.Param("@ID_ALBUM", idAlbum),
                Db.Param("@TITLE_ALBUM", title),
                Db.Param("@RELEASE_YEAR", Db.ZeroAsNull(releaseYear)),
                Db.Param("@ALBUM_IMAGE_PATH", Db.EmptyAsNull(imagePath)));
        }

        [WebMethod(Description = "Elimina un álbum y su tracklist. Devuelve las filas afectadas.")]
        public int Delete(int idAlbum)
        {
            return Db.ExecuteInTransaction(idAlbum,
                "DELETE FROM TBL_TRACKLIST WHERE ID_ALBUM = @ID",
                "DELETE FROM TBL_ALBUM WHERE ID_ALBUM = @ID");
        }

        [WebMethod(Description = "Devuelve las canciones de un álbum.")]
        public List<Song> ReadSongs(int idAlbum)
        {
            return Db.ReadList(
                "SELECT S.ID_SONG, S.SONG_NAME, S.SONG_PATH, S.PLAYS FROM TBL_SONG S " +
                "INNER JOIN TBL_TRACKLIST T ON T.ID_SONG = S.ID_SONG WHERE T.ID_ALBUM = @ID_ALBUM ORDER BY S.ID_SONG",
                Song.FromRecord,
                Db.Param("@ID_ALBUM", idAlbum));
        }

        [WebMethod(Description = "Agrega una canción al álbum. Devuelve las filas afectadas (0 si ya estaba).")]
        public int AddSong(int idAlbum, int idSong)
        {
            return Db.Execute(
                "INSERT INTO TBL_TRACKLIST (ID_ALBUM, ID_SONG) SELECT @ID_ALBUM, @ID_SONG " +
                "WHERE NOT EXISTS (SELECT 1 FROM TBL_TRACKLIST WHERE ID_ALBUM = @ID_ALBUM AND ID_SONG = @ID_SONG)",
                Db.Param("@ID_ALBUM", idAlbum),
                Db.Param("@ID_SONG", idSong));
        }

        [WebMethod(Description = "Quita una canción del álbum. Devuelve las filas afectadas.")]
        public int RemoveSong(int idAlbum, int idSong)
        {
            return Db.Execute("DELETE FROM TBL_TRACKLIST WHERE ID_ALBUM = @ID_ALBUM AND ID_SONG = @ID_SONG",
                Db.Param("@ID_ALBUM", idAlbum),
                Db.Param("@ID_SONG", idSong));
        }
    }
}
