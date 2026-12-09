using System.Data;

namespace WebServicePoliMusicV4.Entities
{
    /// <summary>Registro de la tabla TBL_SONG.</summary>
    public class Song
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }

        internal static Song FromRecord(IDataRecord r)
        {
            return new Song
            {
                Id = r.GetInt32(r.GetOrdinal("ID_SONG")),
                Name = r.GetString(r.GetOrdinal("SONG_NAME")),
                Path = r.GetString(r.GetOrdinal("SONG_PATH")),
                Plays = Data.Db.GetNullableInt(r, "PLAYS")
            };
        }
    }
}
