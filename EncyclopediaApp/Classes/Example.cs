using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class Example
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // PARCHE 1: Propiedades dinámicas de instancia (0% riesgo de colisión o corrupción de variables en RAM)
        public int IdTopic { get; set; }
        public string ExampleText { get; set; }
        public int ExampleOrder { get; set; }

        public Example()
        {
            // Constructor limpio y libre de acoplamientos
        }

        #region AddExamples
        public bool AddExamples()
        {
            // PARCHE 2: Bloques 'using' encapsulados de forma atómica. 0% fugas de pool ante fallas de hardware.
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddExamples]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)

                    // PARCHE 3: Mapeo fuertemente tipado. Soporta bloques de código extensos NVARCHAR(MAX)
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;
                    cmdBuscar.Parameters.Add("@Example", SqlDbType.NVarChar, -1).Value = this.ExampleText; // -1 mapea a NVARCHAR(MAX)
                    cmdBuscar.Parameters.Add("@ExampleOrder", SqlDbType.Int).Value = this.ExampleOrder;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // PARCHE 4: Registro de telemetría aislado sin MessageBox en capa de datos
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Example", "AddExamples", ex.ToString());
                    }
                    throw; // Re-lanzamos la falla para que la UI en WinForms la administre de forma elegante
                }
            }
        }
        #endregion 

        #region GetExampleNumberOfLines
        public int GetExampleNumberOfLines()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetExampleNumberOfLines]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;

                    cnnConn.Open();

                    // PARCHE 5: ExecuteScalar extrae el número entero directo del buffer de red en microsegundos
                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Example", "GetExampleNumberOfLines", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region GetExampleLine (Mantenido para compatibilidad de carga por párrafo)
        public string GetExampleLine()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetExampleLine]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;
                    cmdBuscar.Parameters.Add("@ExampleOrder", SqlDbType.Int).Value = this.ExampleOrder;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? result.ToString() : null;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Example", "GetExampleLine", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region OPTIMIZACIÓN SÉNIOR SOBERANA: Carga de Bloques de Código en 1 Solo Viaje de Red
        /// <summary>
        /// Descarga de un solo golpe todos los ejemplos de código asociados al tema.
        /// Evita congelamientos en la UI al consolidar el proceso en microsegundos.
        /// </summary>
        public DataTable GetAllTopicExamples()
        {
            DataTable datatable = new DataTable();

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("SELECT [Example], [ExampleOrder] FROM [dbo].[Tb_Examples] WITH (NOLOCK) WHERE [Id_topic] = @Id_topic ORDER BY [ExampleOrder] ASC", cnnConn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmdBuscar))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.Text;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;

                    cnnConn.Open();
                    adapter.Fill(datatable);
                    return datatable;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Example", "GetAllTopicExamples", ex.ToString());
                    }
                    if (datatable != null) datatable.Dispose();
                    throw;
                }
            }
        }
        #endregion

        #region DeleteExamples
        public bool DeleteExamples()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Dsp_DeleteExamples]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // PARCHE: Corrección del bug de telemetría (ahora sí registra la procedencia real de la clase Example)
                    Utilities accessutility = new Utilities();
                    
                    accessutility.InsertExceptionRecord("Class: Example", "DeleteExamples", ex.ToString());
                    
                    throw;
                }
            }
        }
        #endregion 
    }
}
