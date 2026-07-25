using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class Translation
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // PARCHE 1: Propiedades dinámicas de instancia (0% riesgo de inyección o corrupción de llaves en la memoria RAM)
        public int IdEnglishWord { get; set; }
        public int IdSpanishWord { get; set; }
        public int IdCategory { get; set; }

        public Translation()
        {
            // Constructor limpio y libre de auto-disposición prematura
        }

        #region ValidIfEnglishTranslationExist
        public bool ValidIfEnglishTranslationExist()
        {
            // Guarda de escape: Si alguna llave primaria viene en 0 por desalineación de la UI, no tiene caso tocar la red
            if (this.IdEnglishWord == 0 || this.IdSpanishWord == 0) return true;

            // PARCHE 2: Bloques 'using' atómicos. Se garantiza la destrucción inmediata del canal en RAM ante fallas
            using (SqlConnection cnnConn = _connection.GetConnectionDict()) // Tubería orientada a DbDictionary
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfEnglishTranslationExist]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)
                    cmdBuscar.Parameters.Add("@Id_englishword", SqlDbType.Int).Value = this.IdEnglishWord;
                    cmdBuscar.Parameters.Add("@Id_spanishword", SqlDbType.Int).Value = this.IdSpanishWord;

                    cnnConn.Open();

                    // PARCHE 3: ExecuteScalar extrae el entero directo del búfer de red en microsegundos (0% desperdicio de RAM)
                    object result = cmdBuscar.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Si el conteo es 0, significa que la traducción no existe (está disponible para insertarse = true)
                    return count == 0;
                }
                catch (Exception ex)
                {
                    // PARCHE 4: Corrección del bug de telemetría asignando la firma procedimental exacta
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Translation", "ValidIfEnglishTranslationExist", ex.ToString());
                    }
                    throw; // Propagamos la excepción para el manejo visual del formulario en la UI de WinForms
                }
            }
        }
        #endregion

        #region AddEnglishTranslation
        public bool AddEnglishTranslation()
        {
            // Cláusulas de escape defensivas perimetrales
            if (this.IdEnglishWord == 0 || this.IdSpanishWord == 0 || this.IdCategory == 0)
            {
                throw new InvalidOperationException("Error de Integridad: No se puede persistir un mapeo relacional sin asociar sus tres identidades maestras válidas.");
            }

            using (SqlConnection cnnConn = _connection.GetConnectionDict())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddEnglishTranslation]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cmdBuscar.Parameters.Add("@Id_englishword", SqlDbType.Int).Value = this.IdEnglishWord;
                    cmdBuscar.Parameters.Add("@Id_spanishword", SqlDbType.Int).Value = this.IdSpanishWord;
                    cmdBuscar.Parameters.Add("@Id_category", SqlDbType.Int).Value = this.IdCategory;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Translation", "AddEnglishTranslation", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion
    }
}
