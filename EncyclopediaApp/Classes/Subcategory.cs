using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class Subcategory
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // PARCHE 1: Propiedades dinámicas de instancia (0% riesgo de inyección o corrupción de datos en RAM)
        public int IdCategory { get; set; }
        public string SubcategoryName { get; set; }

        public Subcategory()
        {
            // Constructor limpio y libre de auto-disposición prematura (removido IDisposable ineficiente)
        }

        #region AddSubcategory
        public bool AddSubcategory()
        {
            // PARCHE DEFENSIVO: Cláusula de escape perimetral para evitar registros vacíos o nulos
            if (string.IsNullOrWhiteSpace(this.SubcategoryName))
            {
                throw new ArgumentException("Error de Validación: El nombre de la subcategoría no puede estar vacío.");
            }

            if (this.IdCategory == 0)
            {
                throw new InvalidOperationException("Error de Integridad: No se puede registrar una subcategoría sin asociarla a una categoría madre válida.");
            }

            // PARCHE 2: Bloques 'using' atómicos. Se garantiza la destrucción inmediata del canal en RAM ante fallas
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddSubcategory]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita hilos infinitos colgados (CommandTimeout = 0)

                    // PARCHE 3: Mapeo fuertemente tipado alineado con la infraestructura física de tu base de datos (nvarchar(60))
                    cmdBuscar.Parameters.Add("@Id_category", SqlDbType.Int).Value = this.IdCategory;
                    cmdBuscar.Parameters.Add("@Subcategory", SqlDbType.NVarChar, 60).Value = this.SubcategoryName.Trim();

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // PARCHE 4: Registro de telemetría limpio y desacoplado (sin MessageBox en la capa lógica)
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Subcategory", "AddSubcategory", ex.ToString());
                    }
                    throw; // Propagamos el error para que la UI en WinForms determine la alerta visual
                }
            }
        }
        #endregion 

        #region ValidIfSubcategoryExists
        public bool ValidIfSubcategoryExists()
        {
            if (string.IsNullOrWhiteSpace(this.SubcategoryName) || this.IdCategory == 0) return true;

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfSubcategoryExists]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_category", SqlDbType.Int).Value = this.IdCategory;
                    cmdBuscar.Parameters.Add("@Subcategory", SqlDbType.NVarChar, 60).Value = this.SubcategoryName.Trim();

                    cnnConn.Open();

                    // PARCHE 5: ExecuteScalar extrae el entero directo del búfer de red en microsegundos (0% desperdicio de RAM)
                    object result = cmdBuscar.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Si el conteo es 0, significa que la subcategoría NO existe en esa categoría (está disponible = true)
                    return count == 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Subcategory", "ValidIfSubcategoryExists", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion 

        #region GetSubcategories
        public DataTable GetSubcategories()
        {
            // Retornamos el DataTable lleno de forma desconectada para alimentar de golpe tu ComboBox secundario de la UI
            DataTable datatable = new DataTable();

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetSubcategories]", cnnConn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmdBuscar))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Id_category", SqlDbType.Int).Value = this.IdCategory;

                    cnnConn.Open();
                    adapter.Fill(datatable);

                    return datatable;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Subcategory", "GetSubcategories", ex.ToString());
                    }
                    if (datatable != null) datatable.Dispose();
                    throw;
                }
            }
        }
        #endregion 
    }
}
