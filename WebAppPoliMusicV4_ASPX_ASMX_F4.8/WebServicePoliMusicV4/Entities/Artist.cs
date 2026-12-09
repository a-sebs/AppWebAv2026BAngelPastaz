using System.Data;

namespace WebServicePoliMusicV4.Entities
{
    /// <summary>Registro de la tabla TBL_ARTIST.</summary>
    public class Artist
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Image { get; set; }

        internal static Artist FromRecord(IDataRecord r)
        {
            return new Artist
            {
                Id = r.GetInt32(r.GetOrdinal("ID_ARTIST")),
                Name = r.GetString(r.GetOrdinal("ARTIST_NAME")),
                LastName = Data.Db.GetNullableString(r, "ARTIST_LASTNAME"),
                Image = Data.Db.GetNullableString(r, "ARTIST_IMAGE")
            };
        }
    }
}
