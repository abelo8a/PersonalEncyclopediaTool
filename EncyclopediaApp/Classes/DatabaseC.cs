using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class DatabaseC
    {
        private readonly Connection _connection = new Connection();
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada


        // PARCHE 1: Propiedad de instancia dinámica (0% riesgo de colisión o corrupción de rutas en memoria RAM)

        public string RootPath { get; set; }

        public DatabaseC()
        {
           
            // Constructor limpio libre de auto-disposición prematura
        }

        #region ReduceLogFile
        public bool ReduceLogFile()
        {
            // PARCHE 2: Bloques 'using' atómicos. Si el servidor de datos cae, se garantiza el cierre inmediato del pool
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Msp_ReduceLogFile]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 120; // PARCHE DE INFRAESTRUCTURA: Tiempo de espera controlado (2 minutos) para evitar hilos infinitos

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // PARCHE 3: Registro de telemetría aislado sin MessageBox en la capa lógica de datos
                    Utilities accessutility = new Utilities();
                    
                    accessutility.InsertExceptionRecord("Class: DataBaseC", "ReduceLogFile", ex.ToString());
                    
                    throw; // Re-lanzamos para que la UI de WinForms administre la alerta visual
                }
            }
        }
        #endregion

        #region BackupDatabase
        public bool BackupDatabase()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[spM_BackupDatabase]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 180; // Tiempo prudente para la clonación atómica física del archivo .bak (3 minutos)

                    // PARCHE 4: Mapeo fuertemente tipado utilizando Unicode estricto contra la vulnerabilidad de rutas de Windows
                    cmdBuscar.Parameters.Add("@root", SqlDbType.NVarChar, 1000).Value = this.RootPath;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    Utilities accessutility = new Utilities();
                    
                    accessutility.InsertExceptionRecord("Class: DataBaseC", "BackupDatabase", ex.ToString());
                    
                    throw;
                }
            }
        }
        #endregion

        #region GetDatabaseSize (Telemetría de Espacio en Disco)
        public string GetDatabaseSize()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[spR_GetDatabaseSize]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();

                    // PARCHE 5: Al haber homogeneizado tu Stored Procedure a salidas fijas con alias,
                    // podemos optimizar el viaje de datos en red leyendo directamente mediante un SqlDataReader optimizado.
                    using (SqlDataReader reader = cmdBuscar.ExecuteReader(CommandBehavior.SingleRow))
                    {
                        if (reader.Read())
                        {
                            // Extraemos el tamaño de la columna de datos por su nombre de alias [DataSizeMB]
                            decimal dataSize = reader.GetDecimal(reader.GetOrdinal("DataSizeMB"));
                            decimal logSize = reader.GetDecimal(reader.GetOrdinal("LogSizeMB"));

                            // Retornamos un resumen ejecutivo listo para pintarse en las etiquetas de la UI
                            return $"{dataSize} MB (Log: {logSize} MB)";
                        }
                    }
                    return "0 MB";
                }
                catch (Exception ex)
                {
                    Utilities accessutility = new Utilities();
                    
                    accessutility.InsertExceptionRecord("Class: DataBaseC", "GetDatabaseSize", ex.ToString());
                    
                    throw;
                }
            }
        }
        #endregion
    }
}
