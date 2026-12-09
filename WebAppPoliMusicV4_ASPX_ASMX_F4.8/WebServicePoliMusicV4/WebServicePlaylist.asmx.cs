using System.Collections.Generic;
using System.Data;
using System.Web.Services;
using WebServicePoliMusicV4.Data;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>
    /// Servicio web SOAP con las operaciones CRUD de la tabla TBL_PLAYLIST
    /// y la gestión de sus canciones (TBL_PLAYLIST_SONG).
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebServicePlaylist : WebService
    {
        private const string SelectPlaylist = "SELECT ID_PLAYLIST, ID_USER, TITLE, CREATION_DATE, TYPE, PHOTO FROM TBL_PLAYLIST";

        [WebMethod(Description = "Devuelve todas las playlists como DataSet (tabla TBL_PLAYLIST).")]
        public DataSet ReadDataSet()
        {
            return Db.ReadDataSet(SelectPlaylist + " ORDER BY ID_PLAYLIST", "TBL_PLAYLIST");
        }

        [WebMethod(Description = "Devuelve todas las playlists como lista de objetos Playlist.")]
        public List<Playlist> Read()
        {
            return Db.ReadList(SelectPlaylist + " ORDER BY ID_PLAYLIST", Playlist.FromRecord);
        }

        [WebMethod(Description = "Devuelve una playlist por su Id (vacío si no existe).")]
        public Playlist ReadById(int idPlaylist)
        {
            return Db.ReadOne(SelectPlaylist + " WHERE ID_PLAYLIST = @ID_PLAYLIST", Playlist.FromRecord,
                Db.Param("@ID_PLAYLIST", idPlaylist));
        }

        [WebMethod(Description = "Devuelve las playlists de un usuario.")]
        public List<Playlist> ReadByUser(int idUser)
        {
            return Db.ReadList(SelectPlaylist + " WHERE ID_USER = @ID_USER ORDER BY ID_PLAYLIST", Playlist.FromRecord,
                Db.Param("@ID_USER", idUser));
        }

        [WebMethod(Description = "Crea una playlist con la fecha actual. Devuelve las filas afectadas.")]
        public int Create(int idUser, string title, int type, string photo)
        {
            return Db.Execute(
                "INSERT INTO TBL_PLAYLIST (ID_USER, TITLE, CREATION_DATE, TYPE, PHOTO) VALUES (@ID_USER, @TITLE, GETDATE(), @TYPE, @PHOTO)",
                Db.Param("@ID_USER", idUser),
                Db.Param("@TITLE", title),
                Db.Param("@TYPE", type),
                Db.Param("@PHOTO", Db.EmptyAsNull(photo)));
        }

        [WebMethod(Description = "Actualiza título, tipo y foto de una playlist. Devuelve las filas afectadas.")]
        public int Update(int idPlaylist, string title, int type, string photo)
        {
            return Db.Execute(
                "UPDATE TBL_PLAYLIST SET TITLE = @TITLE, TYPE = @TYPE, PHOTO = @PHOTO WHERE ID_PLAYLIST = @ID_PLAYLIST",
                Db.Param("@ID_PLAYLIST", idPlaylist),
                Db.Param("@TITLE", title),
                Db.Param("@TYPE", type),
                Db.Param("@PHOTO", Db.EmptyAsNull(photo)));
        }

        [WebMethod(Description = "Elimina una playlist y sus canciones asociadas. Devuelve las filas afectadas.")]
        public int Delete(int idPlaylist)
        {
            return Db.ExecuteInTransaction(idPlaylist,
                "DELETE FROM TBL_PLAYLIST_SONG WHERE ID_PLAYLIST = @ID",
                "DELETE FROM TBL_PLAYLIST WHERE ID_PLAYLIST = @ID");
        }

        [WebMethod(Description = "Devuelve las canciones de una playlist.")]
        public List<Song> ReadSongs(int idPlaylist)
        {
            return Db.ReadList(
                "SELECT S.ID_SONG, S.SONG_NAME, S.SONG_PATH, S.PLAYS FROM TBL_SONG S " +
                "INNER JOIN TBL_PLAYLIST_SONG PS ON PS.ID_SONG = S.ID_SONG WHERE PS.ID_PLAYLIST = @ID_PLAYLIST ORDER BY S.ID_SONG",
                Song.FromRecord,
                Db.Param("@ID_PLAYLIST", idPlaylist));
        }

        [WebMethod(Description = "Agrega una canción a la playlist. Devuelve las filas afectadas (0 si ya estaba).")]
        public int AddSong(int idPlaylist, int idSong)
        {
            return Db.Execute(
                "INSERT INTO TBL_PLAYLIST_SONG (ID_PLAYLIST, ID_SONG) SELECT @ID_PLAYLIST, @ID_SONG " +
                "WHERE NOT EXISTS (SELECT 1 FROM TBL_PLAYLIST_SONG WHERE ID_PLAYLIST = @ID_PLAYLIST AND ID_SONG = @ID_SONG)",
                Db.Param("@ID_PLAYLIST", idPlaylist),
                Db.Param("@ID_SONG", idSong));
        }

        [WebMethod(Description = "Quita una canción de la playlist. Devuelve las filas afectadas.")]
        public int RemoveSong(int idPlaylist, int idSong)
        {
            return Db.Execute("DELETE FROM TBL_PLAYLIST_SONG WHERE ID_PLAYLIST = @ID_PLAYLIST AND ID_SONG = @ID_SONG",
                Db.Param("@ID_PLAYLIST", idPlaylist),
                Db.Param("@ID_SONG", idSong));
        }
    }
}
