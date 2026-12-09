using System;
using System.Data;

namespace WebServicePoliMusicV4.Entities
{
    /// <summary>Registro de la tabla TBL_USER (la contraseña nunca se expone).</summary>
    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public DateTime? Birthday { get; set; }
        public string Photo { get; set; }
        public int UserType { get; set; }

        internal static User FromRecord(IDataRecord r)
        {
            return new User
            {
                Id = r.GetInt32(r.GetOrdinal("ID_USER")),
                UserName = r.GetString(r.GetOrdinal("USERNAME")),
                Email = r.GetString(r.GetOrdinal("EMAIL")),
                Birthday = Data.Db.GetNullableDateTime(r, "BIRTHDAY"),
                Photo = Data.Db.GetNullableString(r, "USER_PHOTO"),
                UserType = r.GetInt32(r.GetOrdinal("USER_TYPE"))
            };
        }
    }
}
