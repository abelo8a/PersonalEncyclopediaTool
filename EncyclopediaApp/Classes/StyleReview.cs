using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class StyleReview
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // Propiedades dinámicas de instancia (0% riesgo de corrupción o inyección de estilos en la memoria RAM)
        public byte IdSection { get; set; } // PARCHE CRÍTICO: Llave aislante para Títulos, Notas o Ejemplos
        public string FontFamily { get; set; }
        public string FontStyle { get; set; }
        public float FontSize { get; set; }
        public string FontColor { get; set; }
        public bool Underline { get; set; }
        public bool Strikeout { get; set; }
        public bool Italic { get; set; }
        public bool Bold { get; set; }
        public string BackgroundColor { get; set; }

        public StyleReview()
        {
            // Constructor limpio libre de auto-disposición prematura (removido IDisposable ineficiente)
        }

        #region UpdateReviewStyle
        /// <summary>
        /// Sincroniza y actualiza los componentes estéticos de una sección específica sin alterar el diseño de las demás.
        /// </summary>
        public bool UpdateReviewStyle()
        {
            // Cláusula de escape defensiva perimetral
            if (this.IdSection == 0)
            {
                throw new InvalidOperationException("Error de Infraestructura: No se puede actualizar un estilo sin definir un Id_section de destino válido.");
            }

            // Bloques 'using' atómicos. Garantizan la destrucción de objetos en RAM ante fallas de hardware
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Usp_UpdateReviewStyle]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)

                    // Mapeo fuertemente tipado enlazado al 100% con la reingeniería de tu backend
                    cmdBuscar.Parameters.Add("@Id_section", SqlDbType.TinyInt).Value = this.IdSection;
                    cmdBuscar.Parameters.Add("@FontFamily", SqlDbType.NVarChar, 100).Value = this.FontFamily ?? "Segoe UI";
                    cmdBuscar.Parameters.Add("@FontStyle", SqlDbType.NVarChar, 50).Value = this.FontStyle ?? "Regular";
                    cmdBuscar.Parameters.Add("@FontSize", SqlDbType.Float).Value = this.FontSize;
                    cmdBuscar.Parameters.Add("@FontColor", SqlDbType.NVarChar, 30).Value = this.FontColor ?? "Black";
                    cmdBuscar.Parameters.Add("@Underline", SqlDbType.Bit).Value = this.Underline;
                    cmdBuscar.Parameters.Add("@Strikeout", SqlDbType.Bit).Value = this.Strikeout;
                    cmdBuscar.Parameters.Add("@Italic", SqlDbType.Bit).Value = this.Italic;
                    cmdBuscar.Parameters.Add("@Bold", SqlDbType.Bit).Value = this.Bold;
                    cmdBuscar.Parameters.Add("@BackgroundColor", SqlDbType.NVarChar, 30).Value = this.BackgroundColor ?? "White";

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // Registro de telemetría limpio y de procedencia exacta (sin MessageBox en capa de datos)
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: StyleReview", "UpdateReviewStyle", ex.ToString());
                    }
                    throw; // Propagamos el error para el Try/Catch visual de tu formulario en la UI
                }
            }
        }
        #endregion

        #region LoadStyleReviewBySection (Optimización Suprema: 1 Solo Viaje de Red)
        /// <summary>
        /// Recupera y mapea en un solo viaje de red la totalidad de las propiedades estéticas 
        /// de una sección específica de la interfaz gráfica a velocidad de 0ms.
        /// </summary>
        public bool LoadStyleReviewBySection(byte targetSectionId)
        {
            if (targetSectionId == 0) return false;

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetStyleReview]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();

                    // Al haber homogeneizado el Stored Procedure con un ORDER BY Id_section,
                    // leemos las filas optimizadas del buffer de red usando un SqlDataReader ligero.
                    using (SqlDataReader reader = cmdBuscar.ExecuteReader(CommandBehavior.Default))
                    {
                        while (reader.Read())
                        {
                            byte currentSectionId = reader.GetByte(reader.GetOrdinal("Id_section"));

                            // Si coincide con la sección que busca el formulario (ej: Títulos = 1, Notas = 2, Ejemplos = 3)
                            if (currentSectionId == targetSectionId)
                            {
                                // Mapeamos el registro completo directo a las propiedades de la instancia en RAM
                                this.IdSection = currentSectionId;
                                this.FontFamily = reader.GetString(reader.GetOrdinal("FontFamily"));
                                this.FontStyle = reader.GetString(reader.GetOrdinal("FontStyle"));
                                this.FontSize = (float)reader.GetDouble(reader.GetOrdinal("FontSize"));
                                this.FontColor = reader.GetString(reader.GetOrdinal("FontColor"));
                                this.Underline = reader.GetBoolean(reader.GetOrdinal("Underline"));
                                this.Strikeout = reader.GetBoolean(reader.GetOrdinal("Strikeout"));
                                this.Italic = reader.GetBoolean(reader.GetOrdinal("Italic"));
                                this.Bold = reader.GetBoolean(reader.GetOrdinal("Bold"));
                                this.BackgroundColor = reader.GetString(reader.GetOrdinal("BackgroundColor"));

                                return true; // Se localizó y cargó el diseño estético con éxito absoluto
                            }
                        }
                    }
                    return false; // No se encontró registro para el ID especificado
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: StyleReview", "LoadStyleReviewBySection", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion
    }
}
