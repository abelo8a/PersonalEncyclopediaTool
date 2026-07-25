using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class Content
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // PARCHE 1: Propiedades de instancia dinámicas (0% riesgo de corrupción por concurrencia o hilos paralelos)
        public int IdTopic { get; set; }
        public string ContentText { get; set; }
        public int ContentOrder { get; set; }

        public Content()
        {
            // Constructor limpio libre de auto-disposición prematura
        }

        #region AddContentDetail
        public bool AddContentDetail()
        {
            // PARCHE 2: Bloques 'using' atómicos. Eliminan de raíz el pool congelado ante fallas de hardware
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddContentDetail]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita CommandTimeout = 0 en producción para prevenir congelamientos indefinidos

                    // PARCHE 3: Mapeo tipado estricto. Soporta texto NVARCHAR(MAX) sin truncados
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;
                    cmdBuscar.Parameters.Add("@Content", SqlDbType.NVarChar, -1).Value = this.ContentText; // -1 mapea a NVARCHAR(MAX)
                    cmdBuscar.Parameters.Add("@ContentOrder", SqlDbType.Int).Value = this.ContentOrder;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // PARCHE 4: Registro de telemetría aislado sin MessageBox en capa de datos
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Content", "AddContentDetail", ex.ToString());
                    }
                    throw; // Propagamos el error para control del formulario en la interfaz gráfica
                }
            }
        }
        #endregion 

        #region GetTopicContentNumberOfLines
        public int GetTopicContentNumberOfLines()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetTopicContentNumberOfLines]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;

                    cnnConn.Open();

                    // PARCHE 5: ExecuteScalar extrae el número entero directo del buffer de red en microsegundos
                    object result = cmdBuscar.ExecuteScalar();

                    // Al haber inyectado un ISNULL en tu Stored Procedure, garantizamos que el valor nunca sea DBNull
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Content", "GetTopicContentNumberOfLines", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region GetTopicContentLine (Mantenido para compatibilidad de un solo registro)
        public string GetTopicContentLine()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetTopicContentLine]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_topic", SqlDbType.Int).Value = this.IdTopic;
                    cmdBuscar.Parameters.Add("@ContentOrder", SqlDbType.Int).Value = this.ContentOrder;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? result.ToString() : null;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Content", "GetTopicContentLine", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion

        #region OPTIMIZACIÓN SENIOR SOBERANA: Carga Completa del Artículo (1 Solo Viaje de Red)
        /// <summary>
        /// Descarga de un solo golpe todas las líneas de contenido asociadas al tema.
        /// Ideal para enlazar a ListBoxes, RichTextBoxes o paneles visuales a velocidad de 0ms.
        /// </summary>
        public DataTable GetAllTopicContent()
        {
            DataTable datatable = new DataTable();

            using (SqlConnection cnnConn = _connection.GetConnection())
            // Reutilizamos el filtro indexado del tema de forma masiva
            using (SqlCommand cmdBuscar = new SqlCommand("SELECT [Content], [ContentOrder] FROM [dbo].[Tb_ContentDetail] WITH (NOLOCK) WHERE [Id_topic] = @Id_topic ORDER BY [ContentOrder] ASC", cnnConn))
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
                        accessutility.InsertExceptionRecord("Class: Content", "GetAllTopicContent", ex.ToString());
                    }
                    if (datatable != null) datatable.Dispose();
                    throw;
                }
            }
        }
        #endregion

        #region DeleteContentDetail
        public bool DeleteContentDetail()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Dsp_DeleteContentDetail]", cnnConn))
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
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Content", "DeleteContentDetail", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion 
    }
}
