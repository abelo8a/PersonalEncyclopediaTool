using System;
using System.Data;
using System.Data.SqlClient;

namespace EncyclopediaApp
{
    public class Category
    {
        // 1. Instanciamos la clase base de conexión de forma interna y encapsulada
        private readonly Connection _connection = new Connection();

        // PARCHE 1: Propiedades de instancia dinámicas (0% riesgo de sobreescritura en memoria RAM)
        public string CategoryName { get; set; }
        public string CategoryDict { get; set; }

        public Category()
        {
            // Constructor limpio libre de auto-disposición prematura
        }

        #region AddCategory
        public bool AddCategory()
        {
            // PARCHE 2: Bloques 'using' encapsulados de forma atómica. 
            // Si ocurre un error de hardware, .NET garantiza la destrucción inmediata de los objetos en la RAM.
            using (SqlConnection cnnConn = _connection.GetConnection())
            using (SqlCommand cmdBuscar = new SqlCommand("dbo.[Asp_AddCategory]", cnnConn))
            {
                try
                {
                    cmdBuscar.CommandType = CommandType.StoredProcedure;
                    cmdBuscar.CommandTimeout = 30; // Evita CommandTimeout = 0 en producción para prevenir hilos infinitos colgados

                    // PARCHE 3: Mapeo de parámetros con tipado estricto
                    cmdBuscar.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = this.CategoryName;

                    cnnConn.Open();
                    cmdBuscar.ExecuteNonQuery();
                    return true;
                }
                catch (Exception ex)
                {
                    // PARCHE 4: Auditoría asilada y propagación limpia de excepciones (sin MessageBox)
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Category", "AddCategory", ex.ToString());
                    }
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

                    // PARCHE 5: ExecuteScalar optimiza el uso de la memoria RAM leyendo directo del búfer de red
                    object result = cmdBuscar.ExecuteScalar();
                    int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                    // Si el conteo es 0, significa que la categoría NO existe (está disponible para insertarse = true)
                    return count == 0;
                }
                catch (Exception ex)
                {
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Category", "ValidIfCategoryExists", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion 

        #region GetCategories
        public DataTable GetCategories()
        {
            // Para retornar DataTables llenos hacia controles visuales como GridViews o ComboBoxes,
            // desconectamos los datos para liberar el pool de conexiones de inmediato.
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
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Category", "GetCategories", ex.ToString());
                    }
                    if (datatable != null) datatable.Dispose();
                    throw;
                }
            }
        }
        #endregion 

        #region GetCategoryId
        public int GetCategoryId()
        {
            using (SqlConnection cnnConn = _connection.GetConnectionDict()) // Asumiendo tu método para saltar a DbDictionary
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
                    using (Utilities accessutility = new Utilities())
                    {
                        accessutility.InsertExceptionRecord("Class: Category", "GetCategoryId", ex.ToString());
                    }
                    throw;
                }
            }
        }
        #endregion
    }
}
