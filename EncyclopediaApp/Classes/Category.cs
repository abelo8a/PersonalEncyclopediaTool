using EncyclopediaApp.Data;
using System;
using System.Data;
using System.Data.SqlClient;


namespace EncyclopediaApp
{
    public class Category
    {
        // 🛠️ CORRECCIÓN 2: Uso explícito de tu clase real 'DatabaseC' para enlazar tu pipeline SSH
        private readonly Connection _connection = new Connection();

        // Propiedades de instancia dinámicas (0% riesgo de sobreescritura en memoria RAM)
        public string CategoryName { get; set; }
        public string CategoryDict { get; set; }

        public Category()
        {
            // Constructor limpio libre de auto-disposición prematura
        }

        #region AddCategory
        public bool AddCategory()
        {
            // Bloques 'using' encapsulados de forma atómica para el control de conexiones a SQL Server
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddCategory]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Previene hilos infinitos colgados en el servidor

                    // Mapeo de parámetros con tipado estricto
                    cmdBuscar.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = this.CategoryName;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // CORRECCIÓN 3: Instanciación limpia sin bloque 'using' para evitar el error de IDisposable
                    Utilities accessutility = new Utilities();
                    accessutility.InsertExceptionRecord("Class: Category", "AddCategory", ex.ToString());

                    throw; // Re-lanzamos la falla para que la ventana de la UI en WinForms decida cómo mostrar el error
                }
            }
        }
        #endregion 

        #region ValidIfCategoryExists
        public bool ValidIfCategoryExists()
        {
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Vsp_ValidIfCategoryExists]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = this.CategoryName;

                    cnnConn.Open();

                    // ExecuteScalar optimiza el uso de la memoria RAM leyendo directo del búfer de red
                    object result = cmdBuscar.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Si el conteo es 0, significa que la categoría NO existe (está disponible para insertarse = true)
                    return count == 0;
                }
                catch (Exception ex)
                {
                    // CORRECCIÓN 4: Consistencia sin 'using' para la bitácora de excepciones
                    Utilities accessutility = new Utilities();
                    accessutility.InsertExceptionRecord("Class: Category", "ValidIfCategoryExists", ex.ToString());

                    throw;
                }
            }
        }
        #endregion 

        #region GetCategories
        public DataTable GetCategories()
        {
            // Desconectamos los datos para liberar el pool de conexiones de inmediato
            DataTable datatable = new DataTable();

            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetCategories]", cnnConn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmdBuscar))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;

                    cnnConn.Open();
                    adapter.Fill(datatable);

                    return datatable;
                }
                catch (Exception ex)
                {
                    Utilities accessutility = new Utilities();
                    accessutility.InsertExceptionRecord("Class: Category", "GetCategories", ex.ToString());

                    if (datatable != null) datatable.Dispose();
                    throw;
                }
            }
        }
        #endregion 

        #region GetCategoryId
        public int GetCategoryId()
        {
            // CORRECCIÓN 5: Redirección unificada al método GetConnection() original validado con SSH
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Gsp_GetCategoryId]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30;
                    cmdBuscar.Parameters.Add("@Category", SqlDbType.NVarChar, 255).Value = this.CategoryDict;

                    cnnConn.Open();

                    object result = cmdBuscar.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
                catch (Exception ex)
                {
                    // CORRECCIÓN 6: Removido el bloque 'using' de Utilities para mantener la homogeneidad del compilador
                    Utilities accessutility = new Utilities();
                    accessutility.InsertExceptionRecord("Class: Category", "GetCategoryId", ex.ToString());

                    throw;
                }
            }
        }
        #endregion
    }
}
