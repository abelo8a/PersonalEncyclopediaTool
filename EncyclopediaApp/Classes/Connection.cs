using System;
using System.Configuration; // Requiere agregar la referencia System.Configuration al proyecto
using System.Data.SqlClient;

namespace EncyclopediaApp.Data
{
    public class Connection
    {
        // 1. Encapsulamos la propiedad de solo lectura para extraer la cadena desde el App.config
        private readonly string _connectionString;

        public Connection()
        {
            // PARCHE DE SEGURIDAD: Extraemos la cadena de conexión de forma dinámica desde los archivos de control de Windows
            _connectionString = ConfigurationManager.ConnectionStrings["ConnectionStringDB"]?.ConnectionString
                ?? throw new InvalidOperationException("Error de Infraestructura: La cadena de conexión 'DbEncyclopediaConn' no está declarada en el App.config.");
        }

        /// <summary>
        /// Instancia y entrega un canal físico limpio hacia SQL Server listo para operar.
        /// </summary>
        public SqlConnection GetConnection()
        {
            // Leemos la cadena "ConnectionStringDB" definida en el App.config
            string connectionString = ConfigurationManager.ConnectionStrings["ConnectionStringDB"].ConnectionString;

            return new SqlConnection(connectionString);
        }

        public SqlConnection GetConnectionDict()
        {
            // Leemos la cadena "ConnectionStringDict" definida en el App.config
            string connectionStringDict = ConfigurationManager.ConnectionStrings["ConnectionStringDict"].ConnectionString;

            return new SqlConnection(connectionStringDict);
        }

    }
}
