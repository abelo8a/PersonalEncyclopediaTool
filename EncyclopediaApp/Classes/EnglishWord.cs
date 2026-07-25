using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class EnglishWord
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // PARCHE 1: Propiedades dinámicas de instancia (0% riesgo de inyección o sobreescritura de variables en RAM)
        public string WordToRead { get; set; }
        public string Word { get; set; }
        public int IdLanguageToLearn { get; set; }

        public EnglishWord()
        {
            // Constructor limpio y libre de acoplamientos
        }

        #region ValidateIfWordIsFoundInDictionary
        public bool ValidateIfWordIsFoundInDictionary()
        {
            using (SqlConnection cnnConn = _connection.GetConnection()) // Conecta a DbEncyclopedia donde vive el lematizador cruzado
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[spV_ValidateIfWordIsFoundInDictionary]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)
                    cmdBuscar.Parameters.Add("@Word", SqlDbType.NVarChar, 100).Value = this.WordToRead;

                    cnnConn.Open();

                    // PARCHE 2: ExecuteScalar extrae el bit binario directo del búfer de red sin desgastar memoria con DataTables
                    object result = cmdBuscar.ExecuteScalar();
                    int isFound = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Al haber homogeneizado el Stored Procedure, si devuelve 1 significa que la palabra SÍ existe en el diccionario
                    return isFound == 1;
                }
                catch (Exception ex)
                {
                    // PARCHE 3: Corrección de telemetría. Registra la procedencia real "Class: EnglishWord" de forma desacoplada
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: EnglishWord", "ValidateIfWordIsFoundInDictionary", ex.ToString());
                    }
                    throw; // Re-lanzamos para control visual de alertas en la capa de UI de WinForms
                }
            }
        }
        #endregion

        #region AddEnglishWord
        public bool AddEnglishWord()
        {
            using (SqlConnection cnnConn = _connection.GetConnectionDict()) // PARCHE DE ENTORNO: Conecta directo a la tubería de DbDictionary
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddEnglishWord]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    // Mapeo fuertemente tipado alineado con la infraestructura física de tu Diccionario Core
                    cmdBuscar.Parameters.Add("@EnglishWord", SqlDbType.NVarChar, 255).Value = this.Word;
                    cmdBuscar.Parameters.Add("@Id_language", SqlDbType.Int).Value = this.IdLanguageToLearn;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: EnglishWord", "AddEnglishWord", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region GetLanguageToLearnId
        public int GetLanguageToLearnId()
        {
            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetLanguageToLearnId]", cnnConn))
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
                        accessutility.InsertExceptionRecord("Class: EnglishWord", "GetLanguageToLearnId", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region ValidIfEnglishWordExist
        public bool ValidIfEnglishWordExist()
        {
            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfEnglishWordExist]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@EnglishWord", SqlDbType.NVarChar, 255).Value = this.Word;
                    cmdBuscar.Parameters.Add("@Id_language", SqlDbType.Int).Value = this.IdLanguageToLearn;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Si el conteo es 0, significa que la palabra NO existe (está disponible para insertarse = true)
                    return count == 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: EnglishWord", "ValidIfEnglishWordExist", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region GetEnglishTranslation (Completado y Unificado)
        /// <summary>
        /// Recupera el listado completo de traducciones y acepciones asociadas al término de forma desconectada.
        /// </summary>
        public DataTable GetEnglishTranslation()
        {
            DataTable datatable = new DataTable();

            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetEnglishTranslation]", cnnConn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmdBuscar))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@EnglishWord", SqlDbType.NVarChar, 255).Value = this.Word;

                    cnnConn.Open();
                    adapter.Fill(datatable);
                    return datatable;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: EnglishWord", "GetEnglishTranslation", ex.ToString());
                    }
                    if (datatable != null) datatable.Dispose();
                    throw;
                }
            }
        }
        #endregion

        #region GetLanguageIdToLearnDefault
        public int GetLanguageIdToLearnDefault()
        {
            // PARCHE SÉNIOR: Encapsulamiento atómico con bloques using (0% riesgo de fugas en el pool)
            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetLanguageIdToLearnDefault]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)

                    cnnConn.Open();

                    // OPTIMIZACIÓN: Lee el entero directo del búfer de red en microsegundos
                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    // Registro limpio de auditoría sin alertas visuales que acoplen el código (sin MessageBox)
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: EnglishWord", "GetLanguageIdToLearnDefault", ex.ToString());
                    }
                    throw; // Re-lanzamos la excepción para control del formulario en la UI
                }
            }
        }
        #endregion

        #region GetEnglishWordId
        public int GetEnglishWordId()
        {
            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetEnglishWordId]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    // Mapeo fuertemente tipado alineado con la infraestructura física del diccionario
                    cmdBuscar.Parameters.Add("@EnglishWord", SqlDbType.NVarChar, 255).Value = this.Word;
                    cmdBuscar.Parameters.Add("@Id_language", SqlDbType.Int).Value = this.IdLanguageToLearn;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: EnglishWord", "GetEnglishWordId", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

    }
}
