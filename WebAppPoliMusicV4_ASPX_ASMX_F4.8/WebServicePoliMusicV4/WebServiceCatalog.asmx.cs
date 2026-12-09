using System.Collections.Generic;
using System.Data;
using System.Web.Services;
using WebServicePoliMusicV4.Data;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>
    /// Servicio web SOAP con las operaciones CRUD de la tabla TBL_CATALOG.
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebServiceCatalog : WebService
    {
        private const string SelectCatalog = "SELECT ID_CATALOG, COD_CATALOG_PARENT, COD_CATALOG, VALUE FROM TBL_CATALOG";

        [WebMethod(Description = "Devuelve todo el catálogo como DataSet (tabla TBL_CATALOG).")]
        public DataSet ReadDataSet()
        {
            return Db.ReadDataSet(SelectCatalog + " ORDER BY ID_CATALOG", "TBL_CATALOG");
        }

        [WebMethod(Description = "Devuelve todo el catálogo como lista de objetos Catalog.")]
        public List<Catalog> Read()
        {
            return Db.ReadList(SelectCatalog + " ORDER BY ID_CATALOG", Catalog.FromRecord);
        }

        [WebMethod(Description = "Devuelve un registro del catálogo por su Id (vacío si no existe).")]
        public Catalog ReadById(int idCatalog)
        {
            return Db.ReadOne(SelectCatalog + " WHERE ID_CATALOG = @ID_CATALOG", Catalog.FromRecord,
                Db.Param("@ID_CATALOG", idCatalog));
        }

        [WebMethod(Description = "Devuelve los registros hijos de un código padre (por ejemplo, los tipos de usuario).")]
        public List<Catalog> ReadByParent(string codCatalogParent)
        {
            return Db.ReadList(SelectCatalog + " WHERE COD_CATALOG_PARENT = @COD_CATALOG_PARENT ORDER BY ID_CATALOG",
                Catalog.FromRecord,
                Db.Param("@COD_CATALOG_PARENT", codCatalogParent));
        }

        [WebMethod(Description = "Crea un registro del catálogo. Devuelve las filas afectadas.")]
        public int Create(string codCatalogParent, string codCatalog, string value)
        {
            return Db.Execute(
                "INSERT INTO TBL_CATALOG (COD_CATALOG_PARENT, COD_CATALOG, VALUE) VALUES (@COD_CATALOG_PARENT, @COD_CATALOG, @VALUE)",
                Db.Param("@COD_CATALOG_PARENT", Db.EmptyAsNull(codCatalogParent)),
                Db.Param("@COD_CATALOG", Db.EmptyAsNull(codCatalog)),
                Db.Param("@VALUE", value));
        }

        [WebMethod(Description = "Actualiza un registro del catálogo. Devuelve las filas afectadas.")]
        public int Update(int idCatalog, string codCatalogParent, string codCatalog, string value)
        {
            return Db.Execute(
                "UPDATE TBL_CATALOG SET COD_CATALOG_PARENT = @COD_CATALOG_PARENT, COD_CATALOG = @COD_CATALOG, VALUE = @VALUE " +
                "WHERE ID_CATALOG = @ID_CATALOG",
                Db.Param("@ID_CATALOG", idCatalog),
                Db.Param("@COD_CATALOG_PARENT", Db.EmptyAsNull(codCatalogParent)),
                Db.Param("@COD_CATALOG", Db.EmptyAsNull(codCatalog)),
                Db.Param("@VALUE", value));
        }

        [WebMethod(Description = "Elimina un registro del catálogo. Devuelve las filas afectadas.")]
        public int Delete(int idCatalog)
        {
            return Db.Execute("DELETE FROM TBL_CATALOG WHERE ID_CATALOG = @ID_CATALOG",
                Db.Param("@ID_CATALOG", idCatalog));
        }
    }
}
