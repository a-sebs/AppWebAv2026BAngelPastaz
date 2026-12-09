using System;
using System.Data;

namespace WebServicePoliMusicV4.Entities
{
    /// <summary>Registro de la tabla TBL_PLAYLIST.</summary>
    public class Playlist
    {
        public int Id { get; set; }
        public int IdUser { get; set; }
        public string Title { get; set; }
        public DateTime CreationDate { get; set; }
        public int Type { get; set; }
        public string Photo { get; set; }

        internal static Playlist FromRecord(IDataRecord r)
        {
            return new Playlist
            {
                Id = r.GetInt32(r.GetOrdinal("ID_PLAYLIST")),
                IdUser = r.GetInt32(r.GetOrdinal("ID_USER")),
                Title = r.GetString(r.GetOrdinal("TITLE")),
                CreationDate = r.GetDateTime(r.GetOrdinal("CREATION_DATE")),
                Type = r.GetInt32(r.GetOrdinal("TYPE")),
                Photo = Data.Db.GetNullableString(r, "PHOTO")
            };
        }
    }
}
