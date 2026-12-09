using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WebServicePoliMusicV4.Data
{
    /// <summary>
    /// Acceso a datos ADO.NET compartido por todos los servicios web.
    /// Todas las consultas usan parámetros (sin concatenar valores en el SQL).
    /// </summary>
    public static class Db
    {
        private static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString; }
        }

        /// <summary>Crea un parámetro; null se envía como DBNull.</summary>
        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>Ejecuta un SELECT y devuelve un DataSet con una tabla llamada <paramref name="tableName"/>.</summary>
        public static DataSet ReadDataSet(string sql, string tableName, params SqlParameter[] parameters)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                {
                    sda.Fill(ds, tableName);
                }
            }
            return ds;
        }

        /// <summary>Ejecuta un SELECT y mapea cada fila con <paramref name="map"/>.</summary>
        public static List<T> ReadList<T>(string sql, Func<IDataRecord, T> map, params SqlParameter[] parameters)
        {
            List<T> list = new List<T>();
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(map(reader));
                    }
                }
            }
            return list;
        }

        /// <summary>Devuelve la primera fila mapeada, o null si no hay resultados.</summary>
        public static T ReadOne<T>(string sql, Func<IDataRecord, T> map, params SqlParameter[] parameters) where T : class
        {
            List<T> list = ReadList(sql, map, parameters);
            return list.Count > 0 ? list[0] : null;
        }

        /// <summary>Ejecuta INSERT/UPDATE/DELETE y devuelve las filas afectadas.</summary>
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Ejecuta un SELECT que devuelve un solo valor (o null).</summary>
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                object value = cmd.ExecuteScalar();
                return value == DBNull.Value ? null : value;
            }
        }

        /// <summary>
        /// Ejecuta varias sentencias que usan el mismo parámetro @ID dentro de una transacción
        /// (por ejemplo, borrar primero las filas relacionadas y luego el registro principal).
        /// Devuelve las filas afectadas por la última sentencia.
        /// </summary>
        public static int ExecuteInTransaction(int id, params string[] sentences)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (SqlTransaction tx = conn.BeginTransaction())
                {
                    int rowsAffected = 0;
                    foreach (string sql in sentences)
                    {
                        using (SqlCommand cmd = new SqlCommand(sql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@ID", id);
                            rowsAffected = cmd.ExecuteNonQuery();
                        }
                    }
                    tx.Commit();
                    return rowsAffected;
                }
            }
        }

        public static int? GetNullableInt(IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? (int?)null : r.GetInt32(i);
        }

        public static string GetNullableString(IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? null : r.GetString(i);
        }

        public static DateTime? GetNullableDateTime(IDataRecord r, string column)
        {
            int i = r.GetOrdinal(column);
            return r.IsDBNull(i) ? (DateTime?)null : r.GetDateTime(i);
        }

        /// <summary>Texto vacío se guarda como NULL.</summary>
        public static object EmptyAsNull(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        /// <summary>Un entero &lt;= 0 se guarda como NULL (para columnas opcionales).</summary>
        public static object ZeroAsNull(int value)
        {
            return value <= 0 ? (object)null : value;
        }

        /// <summary>Convierte "yyyy-MM-dd" en fecha; vacío se guarda como NULL.</summary>
        public static object DateOrNull(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }
            return DateTime.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
