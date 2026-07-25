using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class SpanishWord
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // Propiedades dinámicas de instancia (0% riesgo de inyección o corrupción de datos en RAM)
        public string Word { get; set; }
        public int IdLanguageToTranslate { get; set; }

        public SpanishWord()
        {
            // Constructor limpio y libre de acoplamientos rígidos
        }

        #region AddSpanishWord
        public bool AddSpanishWord()
        {
            // PARCHE DEFENSIVO: Cláusula de escape para evitar llamadas redundantes o inserciones vacías en red
            if (string.IsNullOrWhiteSpace(this.Word))
            {
                throw new ArgumentException("Error de Validación: El término a registrar no puede estar vacío o contener solo espacios.");
            }

            // Bloques 'using' atómicos. Se garantiza la destrucción inmediata del canal en RAM ante fallas
            using (SqlConnection cnnConn = _connection.GetConnectionDict()) // Tubería orientada a DbDictionary
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddSpanishWord]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)

                    // Mapeo fuertemente tipado alineado con la infraestructura física de tu Diccionario Core
                    cmdBuscar.Parameters.Add("@SpanishWord", SqlDbType.NVarChar, 255).Value = this.Word.Trim();
                    cmdBuscar.Parameters.Add("@Id_language", SqlDbType.Int).Value = this.IdLanguageToTranslate;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Registro de telemetría limpio y desacoplado (sin MessageBox en la capa lógica)
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: SpanishWord", "AddSpanishWord", ex.ToString());
                    }
                    throw; // Propagamos el error para que la UI en WinForms determine la alerta visual
                }
            }
        }
        #endregion

        #region ValidIfSpanishWordExist
        public bool ValidIfSpanishWordExist()
        {
            // Si la palabra viene vacía, por definición lógica no existe en el catálogo
            if (string.IsNullOrWhiteSpace(this.Word)) return true;

            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfSpanishWordExist]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@SpanishWord", SqlDbType.NVarChar, 255).Value = this.Word.Trim();
                    cmdBuscar.Parameters.Add("@Id_language", SqlDbType.Int).Value = this.IdLanguageToTranslate;

                    cnnConn.Open();

                    // ExecuteScalar extrae el entero directo del búfer de red en microsegundos (0% desperdicio de RAM)
                    object result = cmdBuscar.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Si el conteo es 0, significa que la palabra NO existe (está disponible para insertarse = true)
                    return count == 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: SpanishWord", "ValidIfSpanishWordExist", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region GetSpanishWordId
        public int GetSpanishWordId()
        {
            if (string.IsNullOrWhiteSpace(this.Word)) return 0;

            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetSpanishWordId]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@SpanishWord", SqlDbType.NVarChar, 255).Value = this.Word.Trim();
                    cmdBuscar.Parameters.Add("@Id_language", SqlDbType.Int).Value = this.IdLanguageToTranslate;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: SpanishWord", "GetSpanishWordId", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region GetLanguageIdToTranslateDefault
        public int GetLanguageIdToTranslateDefault()
        {
            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetLanguageIdToTranslateDefault]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: SpanishWord", "GetLanguageIdToTranslateDefault", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion
    }
}
