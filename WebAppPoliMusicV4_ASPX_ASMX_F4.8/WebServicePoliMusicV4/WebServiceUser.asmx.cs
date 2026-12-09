using System.Collections.Generic;
using System.Data;
using System.Web.Services;
using WebServicePoliMusicV4.Data;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>
    /// Servicio web SOAP con las operaciones CRUD de la tabla TBL_USER.
    /// La columna PASSWORD nunca se devuelve en las consultas.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebServiceUser : WebService
    {
        private const string SelectUser = "SELECT ID_USER, USERNAME, EMAIL, BIRTHDAY, USER_PHOTO, USER_TYPE FROM TBL_USER";

        [WebMethod(Description = "Devuelve todos los usuarios como DataSet (tabla TBL_USER).")]
        public DataSet ReadDataSet()
        {
            return Db.ReadDataSet(SelectUser + " ORDER BY ID_USER", "TBL_USER");
        }

        [WebMethod(Description = "Devuelve todos los usuarios como lista de objetos User.")]
        public List<User> Read()
        {
            return Db.ReadList(SelectUser + " ORDER BY ID_USER", Entities.User.FromRecord);
        }

        [WebMethod(Description = "Devuelve un usuario por su Id (vacío si no existe).")]
        public User ReadById(int idUser)
        {
            return Db.ReadOne(SelectUser + " WHERE ID_USER = @ID_USER", Entities.User.FromRecord,
                Db.Param("@ID_USER", idUser));
        }

        [WebMethod(Description = "Crea un usuario. birthday en formato yyyy-MM-dd (opcional). Devuelve las filas afectadas.")]
        public int Create(string userName, string password, string email, string birthday, string photo, int userType)
        {
            return Db.Execute(
                "INSERT INTO TBL_USER (USERNAME, PASSWORD, EMAIL, BIRTHDAY, USER_PHOTO, USER_TYPE) " +
                "VALUES (@USERNAME, @PASSWORD, @EMAIL, @BIRTHDAY, @USER_PHOTO, @USER_TYPE)",
                Db.Param("@USERNAME", userName),
                Db.Param("@PASSWORD", password),
                Db.Param("@EMAIL", email),
                Db.Param("@BIRTHDAY", Db.DateOrNull(birthday)),
                Db.Param("@USER_PHOTO", Db.EmptyAsNull(photo)),
                Db.Param("@USER_TYPE", userType));
        }

        [WebMethod(Description = "Actualiza un usuario. Si password viene vacío se conserva la actual. Devuelve las filas afectadas.")]
        public int Update(int idUser, string userName, string password, string email, string birthday, string photo, int userType)
        {
            return Db.Execute(
                "UPDATE TBL_USER SET USERNAME = @USERNAME, " +
                "PASSWORD = COALESCE(@PASSWORD, PASSWORD), " +
                "EMAIL = @EMAIL, BIRTHDAY = @BIRTHDAY, USER_PHOTO = @USER_PHOTO, USER_TYPE = @USER_TYPE " +
                "WHERE ID_USER = @ID_USER",
                Db.Param("@ID_USER", idUser),
                Db.Param("@USERNAME", userName),
                Db.Param("@PASSWORD", Db.EmptyAsNull(password)),
                Db.Param("@EMAIL", email),
                Db.Param("@BIRTHDAY", Db.DateOrNull(birthday)),
                Db.Param("@USER_PHOTO", Db.EmptyAsNull(photo)),
                Db.Param("@USER_TYPE", userType));
        }

        [WebMethod(Description = "Elimina un usuario junto con sus playlists. Devuelve las filas afectadas.")]
        public int Delete(int idUser)
        {
            return Db.ExecuteInTransaction(idUser,
                "DELETE FROM TBL_PLAYLIST_SONG WHERE ID_PLAYLIST IN (SELECT ID_PLAYLIST FROM TBL_PLAYLIST WHERE ID_USER = @ID)",
                "DELETE FROM TBL_PLAYLIST WHERE ID_USER = @ID",
                "DELETE FROM TBL_USER WHERE ID_USER = @ID");
        }

        [WebMethod(Description = "Valida usuario y contraseña. Devuelve el usuario o vacío si las credenciales no coinciden.")]
        public User Authenticate(string userName, string password)
        {
            return Db.ReadOne(SelectUser + " WHERE USERNAME = @USERNAME AND PASSWORD = @PASSWORD", Entities.User.FromRecord,
                Db.Param("@USERNAME", userName),
                Db.Param("@PASSWORD", password));
        }

        [WebMethod(Description = "Devuelve el Id del usuario con ese nombre, o 0 si no existe.")]
        public int CheckExistUser(string userName)
        {
            object id = Db.Scalar("SELECT ID_USER FROM TBL_USER WHERE USERNAME = @USERNAME", Db.Param("@USERNAME", userName));
            return id == null ? 0 : (int)id;
        }

        [WebMethod(Description = "Devuelve el Id del usuario con ese email, o 0 si no existe.")]
        public int CheckExistEmail(string email)
        {
            object id = Db.Scalar("SELECT ID_USER FROM TBL_USER WHERE EMAIL = @EMAIL", Db.Param("@EMAIL", email));
            return id == null ? 0 : (int)id;
        }
    }
}
