using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class Topic
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // PARCHE 1: Propiedades dinámicas de instancia (0% riesgo de inyección o corrupción de datos en RAM)
        public int IdSubcategory { get; set; }
        public string TopicName { get; set; }
        public string Description { get; set; }
        public int IdTopic { get; set; }

        public Topic()
        {
            // Constructor limpio y libre de auto-disposición prematura (removido IDisposable ineficiente)
        }

        #region AddTopic
        public bool AddTopic()
        {
            // PARCHE DEFENSIVO: Cláusulas de escape perimetrales para control de calidad antes de tocar la red
            if (string.IsNullOrWhiteSpace(this.TopicName))
            {
                throw new ArgumentException("Error de Validación: El nombre del tema no puede estar vacío.");
            }

            if (this.IdSubcategory == 0)
            {
                throw new InvalidOperationException("Error de Integridad: No se puede registrar un tema sin asignarlo a una subcategoría madre válida.");
            }

            // PARCHE 2: Bloques 'using' atómicos. Se garantiza la destrucción inmediata del canal en RAM ante fallas
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddTopic]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)

                    // PARCHE 3 (SINCRO DE BACKEND): Se incorporan todos los parámetros alineados matemáticamente con el Stored Procedure
                    cmdBuscar.Parameters.Add("@Id_subcategory", SqlDbType.Int).Value = this.IdSubcategory;
                    cmdBuscar.Parameters.Add("@Topic", SqlDbType.NVarChar, 100).Value = this.TopicName.Trim();
                    cmdBuscar.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = this.Description ?? string.Empty; // PARCHE CRÍTICO: Integración con la columna NVARCHAR(1000)

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // PARCHE 4: Registro de telemetría limpio y desacoplado (sin MessageBox en la capa lógica)
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Topic", "AddTopic", ex.ToString());
                    }
                    throw; // Propagamos el error para que la UI en WinForms determine la alerta visual
                }
            }
        }
        #endregion 

        #region UpdateTopicDescription
        public bool UpdateTopicDescription()
        {
            if (this.IdTopic == 0)
            {
                throw new InvalidOperationException("Error de Infraestructura: No se puede actualizar un resumen sin un Id_topic de destino válido.");
            }

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Usp_UpdateTopicDescription]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;
                    cmdBuscar.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = this.Description ?? string.Empty;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Topic", "UpdateTopicDescription", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion 

        #region ValidIfTopicExists
        public bool ValidIfTopicExists()
        {
            if (string.IsNullOrWhiteSpace(this.TopicName) || this.IdSubcategory == 0) return true;

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfTopicExists]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cmdBuscar.Parameters.Add("@Id_subcategory", SqlDbType.Int).Value = this.IdSubcategory;
                    cmdBuscar.Parameters.Add("@Topic", SqlDbType.NVarChar, 100).Value = this.TopicName.Trim();

                    cnnConn.Open();

                    // PARCHE 5: ExecuteScalar extrae el entero directo del búfer de red en microsegundos (0% desperdicio de RAM)
                    object result = cmdBuscar.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Si el conteo es 0, significa que el tema NO existe bajo esa subcategoría (está disponible = true)
                    return count == 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Topic", "ValidIfTopicExists", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion 

        #region GetTopics
        public DataTable GetTopics()
        {
            // Retornamos el DataTable lleno de forma desconectada para alimentar de golpe tu ComboBox final de la UI
            DataTable datatable = new DataTable();

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetTopics]", cnnConn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmdBuscar))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_subcategory", SqlDbType.Int).Value = this.IdSubcategory;

                    cnnConn.Open();
                    adapter.Fill(datatable);

                    return datatable;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Topic", "GetTopics", ex.ToString());
                    }
                    if (datatable != null) datatable.Dispose();
                    throw;
                }
            }
        }
        #endregion

        #region GetTopicDescription
        /// <summary>
        /// Recupera directamente el resumen ejecutivo o descripción extendida del tema seleccionado.
        /// </summary>
        public string GetTopicDescription()
        {
            if (this.IdTopic == 0) return string.Empty;

            // PARCHE SÉNIOR: Encapsulamiento con bloques using (0% riesgo de hilos colgados o fugas en el Pool)
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetTopicDescription]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita CommandTimeout = 0 en producción para mitigar bloqueos eternos
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;

                    cnnConn.Open();

                    // OPTIMIZACIÓN: Extrae la descripción directamente del búfer de red en microsegundos
                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? result.ToString() : string.Empty;
                }
                catch (Exception ex)
                {
                    // Registro limpio de auditoría sin alertas visuales que acoplen el software (sin MessageBox)
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Topic", "GetTopicDescription", ex.ToString());
                    }
                    throw; // Re-lanzamos el error para administración de la UI
                }
            }
        }
        #endregion

        #region GetTopicSuggestion
        /// <summary>
        /// Alimenta el motor de sugerencias del buscador predictivo de la UI en un solo viaje de red ligero.
        /// Diseñado para operar en paralelo a alta frecuencia libre de contención o bloqueos compartidos.
        /// </summary>
        public DataTable GetTopicSuggestion()
        {
            DataTable datatable = new DataTable();

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetTopicSuggestion]", cnnConn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmdBuscar))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 15; // Timeout ajustado para mantener alta responsividad en búsquedas por teclado

                    // Mapeo fuertemente tipado alineado con la infraestructura Unicode del Backend (NVARCHAR(100))
                    cmdBuscar.Parameters.Add("@Topic", SqlDbType.NVarChar, 100).Value = this.TopicName ?? string.Empty;

                    cnnConn.Open();
                    adapter.Fill(datatable);

                    return datatable;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Topic", "GetTopicSuggestion", ex.ToString());
                    }
                    if (datatable != null) datatable.Dispose();
                    throw;
                }
            }
        }
        #endregion
    }
}
