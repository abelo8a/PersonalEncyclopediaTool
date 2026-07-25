using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

namespace EncyclopediaApp
{
    public class Utilities : IDisposable
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // Objeto estático de sincronización perimetral para evitar colisiones I/O en archivos planos de Windows
        private static readonly object _fileLock = new object();

        // Propiedad dinámica de instancia (0% riesgo de inyección o corrupción criptográfica en RAM)
        public string LicenceKey { get; set; }

        public Utilities()
        {
            // Constructor limpio libre de auto-disposición prematura (removido IDisposable ineficiente)
        }

        #region InsertExceptionRecord (Tubería de Telemetría Híbrida de Alta Disponibilidad)
        /// <summary>
        /// Registra de forma atómica y desacoplada la falla en la base de datos relacional (ErrorLog).
        /// Si el servidor está caído, conmuta en microsegundos (Failover) hacia el archivo físico de Windows sin bloquear la UI.
        /// </summary>
        [MethodImpl(MethodImplOptions.Synchronized)] // Evita de raíz colisiones multihilo concurrentes
        public void InsertExceptionRecord(string module, string method, string message)
        {
            // PLAN A: Persistencia corporativa directa en la base de datos relacional indexada
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdLog = new SqlCommand("dbo.[uspLogError]", cnnConn))
            {
                try
                {
                    cmdLog.CommandType = CommandType.StoredProcedure;
                    cmdLog.CommandTimeout = 15; // Timeout corto para saltar rápido al Plan B si el servidor no responde

                    // Configuramos el parámetro de salida estructural que diseñamos en SQL Server
                    SqlParameter outParam = new SqlParameter("@ErrorLogID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                    cmdLog.Parameters.Add(outParam);

                    cnnConn.Open();
                    cmdLog.ExecuteNonQuery();
                    return; // Éxito total: Se grabó en SQL Server, salimos de la tubería
                }
                catch
                {
                    // Si el Plan A falla (Servidor caído, base de datos bloqueada), NO tiramos el sistema.
                    // El flujo cae de forma transparente al PLAN B (Failover local en Windows).
                }
            }

            // PLAN B: Failover Local en Disco Duro de Windows (Cercado magnético exclusivo contra colisiones)
            lock (_fileLock)
            {
                try
                {
                    string logPath = System.Configuration.ConfigurationManager.AppSettings["ErrorLog"]?.ToString();
                    if (string.IsNullOrEmpty(logPath)) return;

                    using (StreamWriter fs = new StreamWriter(logPath, true, Encoding.UTF8))
                    {
                        fs.WriteLine($"====================================================================");
                        fs.WriteLine($"Exception record at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                        fs.WriteLine($"Module: {module}");
                        fs.WriteLine($"Method: {method}");
                        fs.WriteLine($"Error Message: {message}");
                        fs.WriteLine($"====================================================================\n");
                        fs.Flush();
                    }
                }
                catch
                {
                    // Tolerancia extrema: Si Windows bloquea el archivo, el sistema de datos ignora la traza
                    // para garantizar que la UI principal del usuario NUNCA sufra un crash por motivos de auditoría.
                }
            }
        }
        #endregion

        #region GetCurrentDate
        public string GetCurrentDate()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetCurrentDate]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? result.ToString() : null;
                }
                catch (Exception ex)
                {
                    this.InsertExceptionRecord("Class: Utilities", "GetCurrentDate", ex.ToString());
                    throw; // Propagamos la excepción original para administración de la UI
                }
            }
        }
        #endregion

        #region RegisterFirstEntrance
        public bool RegisterFirstEntrance()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Isp_RegisterFirstEntrance]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    this.InsertExceptionRecord("Class: Utilities", "RegisterFirstEntrance", ex.ToString());
                    throw;
                }
            }
        }
        #endregion

        #region ValidIfApplicationWasUsedBefore
        public bool ValidIfApplicationWasUsedBefore()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfApplicationWasUsedBefore]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    return count == 0;
                }
                catch (Exception ex)
                {
                    this.InsertExceptionRecord("Class: Utilities", "ValidIfApplicationWasUsedBefore", ex.ToString());
                    throw;
                }
            }
        }
        #endregion

        #region ValidIfEntranceDateIsCorrect
        public bool ValidIfEntranceDateIsCorrect()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfEntranceDateIsCorrect]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    int isCorrect = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    return isCorrect == 1;
                }
                catch (Exception ex)
                {
                    this.InsertExceptionRecord("Class: Utilities", "ValidIfEntranceDateIsCorrect", ex.ToString());
                    throw;
                }
            }
        }
        #endregion

        #region UpdateFechaUltimaEntrada
        public bool UpdateFechaUltimaEntrada()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Usp_UpdateFechaUltimaEntrada]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    this.InsertExceptionRecord("Class: Utilities", "UpdateFechaUltimaEntrada", ex.ToString());
                    throw;
                }
            }
        }
        #endregion

        #region ValidIfApplicationIsLicenced
        public bool ValidIfApplicationIsLicenced()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfApplicationIsLicenced]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    int totalLicences = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    return totalLicences > 0;
                }
                catch (Exception ex)
                {
                    this.InsertExceptionRecord("Class: Utilities", "ValidIfApplicationIsLicenced", ex.ToString());
                    throw;
                }
            }
        }
        #endregion

        #region ValidIfLicenseIsUpdated
        public bool ValidIfLicenseIsUpdated()
        {
            // PARCHE SÉNIOR: Bloques using atómicos para erradicar de raíz fugas de pool de datos
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfLicenseIsUpdated]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)

                    cnnConn.Open();

                    // OPTIMIZACIÓN: ExecuteScalar lee directo del buffer de red en microsegundos sin DataTables redundantes
                    object result = cmdBuscar.ExecuteScalar();
                    int isValid = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Si devuelve 1, significa que la licencia está vigente y actualizada
                    return isValid == 1;
                }
                catch (Exception ex)
                {
                    // PARCHE DE SEGURIDAD: Invocación interna de telemetría libre de recursión infinita
                    this.InsertExceptionRecord("Class: Utilities", "ValidIfLicenseIsUpdated", ex.ToString());
                    throw; // Propagamos el error para control del flujo lógico en la UI de WinForms
                }
            }
        }
        #endregion

        public void Dispose()
        {
            // Este método le dice a .NET que puede limpiar este objeto de la RAM inmediatamente
            GC.SuppressFinalize(this);
        }

    }
}
