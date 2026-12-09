using System.Collections.Generic;
using System.Data;
using System.Web.Services;
using WebServicePoliMusicV4.Data;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>
    /// Servicio web SOAP con las operaciones CRUD de la tabla TBL_ARTIST
    /// y la gestión de sus canciones (TBL_PLAYER).
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebServiceArtist : WebService
    {
        private const string SelectArtist = "SELECT ID_ARTIST, ARTIST_NAME, ARTIST_LASTNAME, ARTIST_IMAGE FROM TBL_ARTIST";

        [WebMethod(Description = "Devuelve todos los artistas como DataSet (tabla TBL_ARTIST).")]
        public DataSet ReadDataSet()
        {
            return Db.ReadDataSet(SelectArtist + " ORDER BY ID_ARTIST", "TBL_ARTIST");
        }

        [WebMethod(Description = "Devuelve todos los artistas como lista de objetos Artist.")]
        public List<Artist> Read()
        {
            return Db.ReadList(SelectArtist + " ORDER BY ID_ARTIST", Artist.FromRecord);
        }

        [WebMethod(Description = "Devuelve un artista por su Id (vacío si no existe).")]
        public Artist ReadById(int idArtist)
        {
            return Db.ReadOne(SelectArtist + " WHERE ID_ARTIST = @ID_ARTIST", Artist.FromRecord,
                Db.Param("@ID_ARTIST", idArtist));
        }

        [WebMethod(Description = "Crea un artista. Devuelve las filas afectadas.")]
        public int Create(string name, string lastName, string image)
        {
            return Db.Execute(
                "INSERT INTO TBL_ARTIST (ARTIST_NAME, ARTIST_LASTNAME, ARTIST_IMAGE) VALUES (@ARTIST_NAME, @ARTIST_LASTNAME, @ARTIST_IMAGE)",
                Db.Param("@ARTIST_NAME", name),
                Db.Param("@ARTIST_LASTNAME", Db.EmptyAsNull(lastName)),
                Db.Param("@ARTIST_IMAGE", Db.EmptyAsNull(image)));
        }

        [WebMethod(Description = "Actualiza un artista. Devuelve las filas afectadas.")]
        public int Update(int idArtist, string name, string lastName, string image)
        {
            return Db.Execute(
                "UPDATE TBL_ARTIST SET ARTIST_NAME = @ARTIST_NAME, ARTIST_LASTNAME = @ARTIST_LASTNAME, ARTIST_IMAGE = @ARTIST_IMAGE " +
                "WHERE ID_ARTIST = @ID_ARTIST",
                Db.Param("@ID_ARTIST", idArtist),
                Db.Param("@ARTIST_NAME", name),
                Db.Param("@ARTIST_LASTNAME", Db.EmptyAsNull(lastName)),
                Db.Param("@ARTIST_IMAGE", Db.EmptyAsNull(image)));
        }

        [WebMethod(Description = "Elimina un artista y sus relaciones con canciones. Devuelve las filas afectadas.")]
        public int Delete(int idArtist)
        {
            return Db.ExecuteInTransaction(idArtist,
                "DELETE FROM TBL_PLAYER WHERE ID_ARTIST = @ID",
                "DELETE FROM TBL_ARTIST WHERE ID_ARTIST = @ID");
        }

        [WebMethod(Description = "Devuelve las canciones interpretadas por un artista.")]
        public List<Song> ReadSongs(int idArtist)
        {
            return Db.ReadList(
                "SELECT S.ID_SONG, S.SONG_NAME, S.SONG_PATH, S.PLAYS FROM TBL_SONG S " +
                "INNER JOIN TBL_PLAYER P ON P.ID_SONG = S.ID_SONG WHERE P.ID_ARTIST = @ID_ARTIST ORDER BY S.ID_SONG",
                Song.FromRecord,
                Db.Param("@ID_ARTIST", idArtist));
        }

        [WebMethod(Description = "Asocia una canción al artista. Devuelve las filas afectadas (0 si ya estaba).")]
        public int AddSong(int idArtist, int idSong)
        {
            return Db.Execute(
                "INSERT INTO TBL_PLAYER (ID_SONG, ID_ARTIST) SELECT @ID_SONG, @ID_ARTIST " +
                "WHERE NOT EXISTS (SELECT 1 FROM TBL_PLAYER WHERE ID_ARTIST = @ID_ARTIST AND ID_SONG = @ID_SONG)",
                Db.Param("@ID_ARTIST", idArtist),
                Db.Param("@ID_SONG", idSong));
        }

        [WebMethod(Description = "Quita la asociación entre una canción y el artista. Devuelve las filas afectadas.")]
        public int RemoveSong(int idArtist, int idSong)
        {
            return Db.Execute("DELETE FROM TBL_PLAYER WHERE ID_ARTIST = @ID_ARTIST AND ID_SONG = @ID_SONG",
                Db.Param("@ID_ARTIST", idArtist),
                Db.Param("@ID_SONG", idSong));
        }
    }
}
