using System.Data;

namespace WebServicePoliMusicV4.Entities
{
    /// <summary>Registro de la tabla TBL_ALBUM.</summary>
    public class Album
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int? ReleaseYear { get; set; }
        public string ImagePath { get; set; }

        internal static Album FromRecord(IDataRecord r)
        {
            return new Album
            {
                Id = r.GetInt32(r.GetOrdinal("ID_ALBUM")),
                Title = r.GetString(r.GetOrdinal("TITLE_ALBUM")),
                ReleaseYear = Data.Db.GetNullableInt(r, "RELEASE_YEAR"),
                ImagePath = Data.Db.GetNullableString(r, "ALBUM_IMAGE_PATH")
            };
        }
    }
}
