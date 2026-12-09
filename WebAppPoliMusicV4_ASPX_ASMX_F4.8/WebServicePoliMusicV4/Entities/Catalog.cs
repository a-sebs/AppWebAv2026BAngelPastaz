using System.Data;

namespace WebServicePoliMusicV4.Entities
{
    /// <summary>Registro de la tabla TBL_CATALOG.</summary>
    public class Catalog
    {
        public int Id { get; set; }
        public string CodCatalogParent { get; set; }
        public string CodCatalog { get; set; }
        public string Value { get; set; }

        internal static Catalog FromRecord(IDataRecord r)
        {
            return new Catalog
            {
                Id = r.GetInt32(r.GetOrdinal("ID_CATALOG")),
                CodCatalogParent = Data.Db.GetNullableString(r, "COD_CATALOG_PARENT"),
                CodCatalog = Data.Db.GetNullableString(r, "COD_CATALOG"),
                Value = r.GetString(r.GetOrdinal("VALUE"))
            };
        }
    }
}
