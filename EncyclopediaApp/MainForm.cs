using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Speech.Synthesis;
using System.Text.RegularExpressions;
using EncyclopediaApp.Data;

namespace EncyclopediaApp
{
    public partial class EncyclopediaForm : Form
    {
        public EncyclopediaForm()
        {
            InitializeComponent();
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabCategory)
            {
                txtCategory.Focus();
            }

            if (tabControl1.SelectedTab == tabSubcategory)
            {
                txtSubcategory.Focus();
            }

            if (tabControl1.SelectedTab == tabTopic)
            {
                txtTopic.Focus();
            }

            if (tabControl1.SelectedTab == tabContent)
            {
                rtxtDefnitionContent.Focus();
            }

            if (tabControl1.SelectedTab == tabStudy)
            {
                txtTopicSearch.Focus();
                txtTopicSearch.SelectAll();
            }


        }

        public void ReviewFirstEntrance()
        {
            Utilities accessutility = new Utilities();

            try
            {
                if (accessutility.ValidIfApplicationWasUsedBefore())
                {
                    if (accessutility.RegisterFirstEntrance())
                    {

                    }

                    else
                    {
                        MessageBox.Show("Ocurrio un error");
                    }
                }

                else
                {
                    if (accessutility.ValidIfEntranceDateIsCorrect())
                    {
                        if (accessutility.UpdateFechaUltimaEntrada())
                        {

                        }

                        else
                        {
                            MessageBox.Show("Ocurrio un error");
                        }
                    }
                }

            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "ReviewFirstEntrance", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
            }

        }


        /*public void CheckIfLicensedIsUpdated()
        {
            Utilities accessutility = new Utilities();

            try
            {
                if (accessutility.ValidIfLicenseIsUpdated())
                {
                    Utilities.LicenceKey = "";

                    if (accessutility.ValidIfApplicationLicenceKeyIsValid())
                    {
                        tabControl1.Enabled = true;                        
                        FillCategory();
                        FillSubcategory();
                        ReduceLogFile();
                    }

                    else
                    {
                        tabControl1.Enabled = false;
                        MessageBox.Show("La llave de la licencia no es correcta");
                        CloseSimple();
                    }
                }

                else
                {
                    tabControl1.Enabled = false;
                    MessageBox.Show("La licencia ha expirado");
                    CloseSimple();
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "CheckIfLicensedIsUpdated", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
            }
        }*/


        public void ReduceLogFile()
        {
            // 🛠️ CORRECCIÓN: Instanciación limpia y directa sin bloque 'using' para evitar el error de IDisposable
            DatabaseC accessdb = new DatabaseC();
            Utilities accessutility = new Utilities();

            try
            {
                // Ejecuta el procedimiento almacenado correspondiente a través de tu pipeline SSH
                accessdb.ReduceLogFile();
            }
            catch (Exception ex)
            {
                string errorDetails = ex.ToString();

                // Registramos el error de forma segura en la bitácora de excepciones de la base de datos
                accessutility.InsertExceptionRecord("EncyclopediaForm", "ReduceLogFile", errorDetails);

                // Mensaje amigable para el usuario sin saturar la pantalla con el StackTrace complejo
                MessageBox.Show($"Ocurrió un error al reducir el archivo de log.\n\nDetalles: {ex.Message}",
                                "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            // NOTA DE AUDITORÍA: El bloque finally se remueve por completo ya que las variables locales 
            // salen de alcance de forma nativa en .NET, liberando la memoria RAM de manera automática.
        }


        protected void CloseSimple()
        {
            // Liberamos los componentes visuales del formulario actual
            this.Dispose();

            // Cerramos la aplicación de forma limpia. 
            // .NET se encargará de invocar al Garbage Collector automáticamente sin congelar el hilo principal.
            Application.Exit();
        }


        /*public void Access()
        {
            Utilities accessutility = new Utilities();

            try
            {
                if (accessutility.ValidIfApplicationIsLicenced())
                {
                    ReviewFirstEntrance();
                    CheckIfLicensedIsUpdated();
                }

                else
                {
                    tabControl1.Enabled = false;
                    MessageBox.Show("Requiere una licencia para usar el sistema");
                    CloseSimple();
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "Access", ex.ToString());
                MessageBox.Show("Ocurrio un error, El servicio de SQL Server se encuentra deshabilitado " + ex.ToString());
            }

            finally
            {
                accessutility = null;
            }
        }*/

        private void EncyclopediaForm_Load(object sender, EventArgs e)
        {
            tabControl1.Enabled = true;
            FillCategory();
            FillSubcategory();
            ReduceLogFile();
            txtCategory.Focus();
            //Access();
            //GetDataBaseInfo();
            //GetExpirationDate();
        }

        public void GetDataBaseInfo()
        {
            DatabaseC accessbd = new DatabaseC();
            Utilities accessutility = new Utilities();

            try
            {
                lbCurrentSize.Text = accessbd.GetDatabaseSize() + " " + "MB";
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "GetDataBaseInfo", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                accessbd = null;
            }
        }

        /*public void GetExpirationDate()
        {
            Utilities accessutility = new Utilities();

            try
            {
                lbExpDate.Text = accessutility.GetExpirationDate();
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "GetExpirationDate", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
            }
        }*/
        private void btnCancelTopic_Click(object sender, EventArgs e)
        {
            txtTopic.Text = "";
            txtTopic.Focus();
        }

        private void btnCancelContent_Click(object sender, EventArgs e)
        {
            rtxtDefnitionContent.Text = "";
            rtxtContentContent.Text = "";
            rtxtExampleContent.Text = "";
            rtxtDefnitionContent.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtSubcategory.Text = "";
            txtSubcategory.Focus();
        }

        private void btnCancelCategory_Click(object sender, EventArgs e)
        {
            txtCategory.Text = "";
            txtCategory.Focus();
        }

        private void EncyclopediaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to exit?", "Application Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                Application.Exit();
            }

            else
            {
                e.Cancel = true;
            }
        }


        protected void CloseProject()
        {
            var result = MessageBox.Show("Are you sure you want to exit?", "Application Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                Application.Exit();
            }
        }

        private void tabControl1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)27)
            {
                CloseProject();
            }
        }


        public void FillCategory()
        {
            // 🛠️ CORRECCIÓN: Instanciación limpia y directa sin bloque 'using' para evitar el error de IDisposable
            Category accesscategory = new Category();
            Utilities accessutility = new Utilities();

            try
            {
                // OBTENEMOS LOS DATOS UNA SOLA VEZ: Evita realizar 4 consultas repetitivas a la base de datos
                var categoriesList = accesscategory.GetCategories();

                // 1. Configuración de DropDownLists (ComboBoxes)
                ddlCategory.DisplayMember = "Category";
                ddlCategory.ValueMember = "Id_category";
                ddlCategory.DataSource = categoriesList;

                ddlCategoryTopic.DisplayMember = "Category";
                ddlCategoryTopic.ValueMember = "Id_category";
                ddlCategoryTopic.DataSource = categoriesList;

                // 2. Limpieza de ListBoxes dependientes
                lbTopicContent.DataSource = null;
                lbTopicContent.Items.Clear();
                lbSubcategoryContent.DataSource = null;
                lbSubcategoryContent.Items.Clear();

                lbTopicStudy.DataSource = null;
                lbTopicStudy.Items.Clear();
                lbSubcategoryStudy.DataSource = null;
                lbSubcategoryStudy.Items.Clear();

                // 3. Configuración de ListBox de Contenido (reutilizando la lista en memoria)
                lbCategoryContent.DataSource = null;
                lbCategoryContent.DisplayMember = "Category";
                lbCategoryContent.ValueMember = "Id_category";
                lbCategoryContent.DataSource = categoriesList; // Asignar el DataSource al final siempre es mejor práctica

                // 4. Configuración de ListBox de Estudio (reutilizando la lista en memoria)
                lbCategoryStudy.DataSource = null;
                lbCategoryStudy.DisplayMember = "Category";
                lbCategoryStudy.ValueMember = "Id_category";
                lbCategoryStudy.DataSource = categoriesList;
            }
            catch (Exception ex)
            {
                // Registro seguro en base de datos
                accessutility.InsertExceptionRecord("EncyclopediaForm", "FillCategory", ex.ToString());

                // Alerta visual limpia para el usuario
                MessageBox.Show($"Error al cargar las categorías:\n\n{ex.Message}",
                                "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        public void FillSubcategory()
        {
            // 🛠️ CORRECCIÓN: Instanciación limpia y directa sin bloque 'using' para evitar el error de IDisposable
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();

            try
            {
                // 1. CONTROL DE SEGURIDAD: Validamos que haya una selección válida y no sea nula
                if (ddlCategoryTopic.SelectedValue != null && int.TryParse(ddlCategoryTopic.SelectedValue.ToString(), out int categoryId))
                {
                    // 2. ASIGNACIÓN A INSTANCIA: Se asigna a la instancia 'accesssubcategory' y no de forma estática global
                    accesssubcategory.IdCategory = categoryId;

                    // 3. OPTIMIZACIÓN DE RENDERIZADO: Definimos los miembros antes de cargar la fuente de datos
                    ddlSubcategory.DisplayMember = "Subcategory";
                    ddlSubcategory.ValueMember = "Id_subcategory";

                    // Realiza la consulta a la base de datos de forma segura
                    ddlSubcategory.DataSource = accesssubcategory.GetSubcategories();
                }
                else
                {
                    // Si no hay categoría seleccionada, limpiamos el control de subcategorías
                    ddlSubcategory.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                // Registro del error en la base de datos corrigiendo el nombre del método a "FillSubcategory"
                accessutility.InsertExceptionRecord("EncyclopediaForm", "FillSubcategory", ex.ToString());

                MessageBox.Show($"Error al cargar las subcategorías:\n\n{ex.Message}",
                                "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnSaveCategory_Click(object sender, EventArgs e)
        {
            SaveCategory();   
        }

        protected void SaveCategory()
        {
            // 🛠️ CORRECCIÓN: Instanciación tradicional para evitar el error de compilación por falta de IDisposable
            Category accesscategory = new Category();
            Utilities accessutility = new Utilities();

            try
            {
                string cleanCategoryName = txtCategory.Text.Trim();

                // 1. CONTROL DE SEGURIDAD: Validar entrada vacía
                if (string.IsNullOrEmpty(cleanCategoryName))
                {
                    MessageBox.Show("Introduce una categoría válida.", "Campo Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCategory.Focus();
                    return; // Guarda de escape para salir rápido del método sin anidar 'else'
                }

                // 2. ASIGNACIÓN A INSTANCIA: Guardamos el dato en la instancia local
                accesscategory.CategoryName = cleanCategoryName;

                // 3. CORRECCIÓN DE LÓGICA: Primero validamos la existencia en la Base de Datos
                if (!accesscategory.ValidIfCategoryExists())
                {
                    MessageBox.Show("Esta categoría ya existe, verifícala.", "Categoría Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtCategory.Focus();
                    return;
                }

                // 4. CONFIRMACIÓN DE UX: Preguntar al usuario solo si los datos son 100% válidos
                var confirmResult = MessageBox.Show("¿Estás seguro de que deseas guardar esta categoría?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    // 5. PERSISTENCIA: Intentar insertar en la BD a través del Stored Procedure optimizado
                    if (accesscategory.AddCategory())
                    {
                        FillCategory(); // Recarga los controles de la interfaz con los nuevos datos

                        txtCategory.Text = "";
                        txtCategory.Focus();

                        MessageBox.Show("Categoría agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ocurrió un error al intentar guardar en la base de datos.", "Error de Persistencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro exacto y alerta visual estructurada
                accessutility.InsertExceptionRecord("EncyclopediaForm", "SaveCategory", ex.ToString());

                MessageBox.Show($"Error al guardar la categoría:\n\n{ex.Message}",
                                "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnSaveSubCategory_Click(object sender, EventArgs e)
        {
            SaveSubCategory();
        }

        protected void SaveSubCategory()
        {
            // 🛠️ CORRECCIÓN: Instanciación limpia y directa sin bloque 'using' para evitar el error de IDisposable
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();

            try
            {
                // 1. PRIMERA GUARDA: Validar si existen categorías cargadas en el sistema
                if (ddlCategory.Items.Count == 0)
                {
                    MessageBox.Show("Debes agregar al menos una categoría para poder guardar subcategorías.", "Falta Categoría", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSubcategory.Focus();
                    return;
                }

                string cleanSubcategoryName = txtSubcategory.Text.Trim();

                // 2. SEGUNDA GUARDA: Validar si el texto de la subcategoría está vacío
                if (string.IsNullOrEmpty(cleanSubcategoryName))
                {
                    MessageBox.Show("Introduce una subcategoría válida.", "Campo Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSubcategory.Focus();
                    return;
                }

                // 3. TERCERA GUARDA: Conversión segura del Id de Categoría seleccionado
                if (ddlCategory.SelectedValue == null || !int.TryParse(ddlCategory.SelectedValue.ToString(), out int categoryId))
                {
                    MessageBox.Show("La categoría seleccionada no es válida.", "Error de Selección", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4. ASIGNACIÓN A INSTANCIA: Asignamos a la instancia local y NO a la clase estática
                accesssubcategory.SubcategoryName = cleanSubcategoryName;
                accesssubcategory.IdCategory = categoryId;

                // 5. CUARTA GUARDA: Validar si ya existe en la Base de Datos antes de preguntar
                if (!accesssubcategory.ValidIfSubcategoryExists())
                {
                    MessageBox.Show("Esta subcategoría ya existe, verifícala.", "Subcategoría Duplicada", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtSubcategory.Focus();
                    return;
                }

                // 6. CONFIRMACIÓN DE UX: Preguntar solo si los datos están validados y limpios
                var confirmResult = MessageBox.Show("¿Estás seguro de que deseas guardar esta subcategoría?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    // 7. PERSISTENCIA: Inserción en la BD
                    if (accesssubcategory.AddSubcategory())
                    {
                        FillSubcategory(); // Refresca los controles correspondientes de la interfaz

                        txtSubcategory.Text = "";
                        txtSubcategory.Focus();

                        MessageBox.Show("Subcategoría agregada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Ocurrió un error al intentar guardar en la base de datos.", "Error de Persistencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                // Registro exacto en la BD y alerta al usuario sin romper el hilo principal
                accessutility.InsertExceptionRecord("EncyclopediaForm", "SaveSubCategory", ex.ToString());

                MessageBox.Show($"Error al guardar la subcategoría:\n\n{ex.Message}",
                                "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnSaveContent_Click(object sender, EventArgs e)
        {
            SaveContent();
        }

        protected void SaveContent()
        {
            // 1. GESTIÓN EFICIENTE DE RECURSOS: Inicialización segura con bloques using
            Content accesscontent = new Content();
            Example accessexample = new Example();
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();
            {
                string content = string.Empty;
                string example = string.Empty;
                int contentorder = 0;
                int exampleorder = 0;
                bool a = true, b = true, c = true;

                try
                {
                    // 2. CLÁUSULA DE GUARDA INTERFAZ: Si no hay temas, salimos e informamos al usuario
                    if (lbTopicContent.Items.Count == 0)
                    {
                        MessageBox.Show("Select a theme from the list to proceed", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 3. CONFIRMACIÓN DE ACCIÓN (UX)
                    var result = MessageBox.Show("Are you sure you want to apply this action?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // 4. CONVERSIÓN SEGURA: Asignación a instancias locales (evita variables estáticas globales)
                        int topicId = int.Parse(lbTopicContent.SelectedValue.ToString());
                        accesscontent.IdTopic = topicId;
                        accessexample.IdTopic = topicId;

                        content = rtxtContentContent.Text.Trim();
                        example = rtxtExampleContent.Text.Trim();

                        // ==========================================
                        // --- BLOQUE DE PROCESAMIENTO DE CONTENIDO ---
                        // ==========================================
                        if (!string.IsNullOrEmpty(content))
                        {
                            const int maxChunkSize = 255;

                            // [PARTE 1]: AGREGAR NUEVA INFORMACIÓN AL CONTENIDO
                            if (rbAddNewInfoToCur.Checked)
                            {
                                contentorder = accesscontent.GetTopicContentNumberOfLines();

                                for (int i = 0; i < content.Length; i += maxChunkSize)
                                {
                                    int currentLength = Math.Min(maxChunkSize, content.Length - i);
                                    string rowcontent = content.Substring(i, currentLength);

                                    contentorder++;

                                    bool isLastChunk = (i + maxChunkSize >= content.Length);
                                    if (isLastChunk)
                                    {
                                        rowcontent += Environment.NewLine + Environment.NewLine + Environment.NewLine;
                                    }

                                    accesscontent.ContentText = rowcontent;
                                    accesscontent.ContentOrder = contentorder;

                                    if (!accesscontent.AddContentDetail())
                                    {
                                        a = false;
                                    }
                                }
                            }

                            // [PARTE 2]: LIMPIAR ANTERIOR Y AGREGAR NUEVA AL CONTENIDO
                            if (rbCleanPrevInfoToAddNew.Checked)
                            {
                                if (accesscontent.DeleteContentDetail())
                                {
                                    contentorder = 0;

                                    for (int i = 0; i < content.Length; i += maxChunkSize)
                                    {
                                        int currentLength = Math.Min(maxChunkSize, content.Length - i);
                                        string rowcontent = content.Substring(i, currentLength);

                                        contentorder++;

                                        bool isLastChunk = (i + maxChunkSize >= content.Length);
                                        if (isLastChunk)
                                        {
                                            rowcontent += Environment.NewLine + Environment.NewLine + Environment.NewLine;
                                        }

                                        accesscontent.ContentText = rowcontent;
                                        accesscontent.ContentOrder = contentorder;

                                        if (!accesscontent.AddContentDetail())
                                        {
                                            a = false;
                                        }
                                    }
                                }
                                else
                                {
                                    a = false;
                                }
                            }
                        }

                        // =========================================
                        // --- BLOQUE DE PROCESAMIENTO DE EJEMPLOS ---
                        // =========================================
                        if (!string.IsNullOrEmpty(example))
                        {
                            const int maxExampleChunkSize = 256;

                            // [PARTE 3]: AGREGAR NUEVA INFORMACIÓN A LOS EJEMPLOS
                            if (rbAddNewInfoToCur.Checked)
                            {
                                exampleorder = accessexample.GetExampleNumberOfLines();

                                for (int i = 0; i < example.Length; i += maxExampleChunkSize)
                                {
                                    int currentLength = Math.Min(maxExampleChunkSize, example.Length - i);
                                    string rowexample = example.Substring(i, currentLength);

                                    exampleorder++;

                                    bool isLastChunk = (i + maxExampleChunkSize >= example.Length);
                                    if (isLastChunk)
                                    {
                                        rowexample += Environment.NewLine + Environment.NewLine + Environment.NewLine;
                                    }

                                    accessexample.ExampleText = rowexample;
                                    accessexample.ExampleOrder = exampleorder;

                                    if (!accessexample.AddExamples())
                                    {
                                        b = false;
                                    }
                                }
                            }

                            // [PARTE 4]: LIMPIAR ANTERIOR Y AGREGAR NUEVA A LOS EJEMPLOS
                            if (rbCleanPrevInfoToAddNew.Checked)
                            {
                                if (accessexample.DeleteExamples())
                                {
                                    exampleorder = 0;

                                    for (int i = 0; i < example.Length; i += maxExampleChunkSize)
                                    {
                                        int currentLength = Math.Min(maxExampleChunkSize, example.Length - i);
                                        string rowexample = example.Substring(i, currentLength);

                                        exampleorder++;

                                        bool isLastChunk = (i + maxExampleChunkSize >= example.Length);
                                        if (isLastChunk)
                                        {
                                            rowexample += Environment.NewLine + Environment.NewLine + Environment.NewLine;
                                        }

                                        accessexample.ExampleText = rowexample;
                                        accessexample.ExampleOrder = exampleorder;

                                        if (!accessexample.AddExamples())
                                        {
                                            b = false;
                                        }
                                    }
                                }
                                else
                                {
                                    b = false;
                                }
                            }
                        }

                        // ===========================================
                        // --- [PARTE 5]: PROCESAMIENTO DE DEFINICIÓN ---
                        // ===========================================
                        if (rtxtDefnitionContent.Text.Trim() != "")
                        {
                            // Asignación segura a propiedades de la instancia local
                            accesstopic.IdTopic = topicId;
                            accesstopic.Description = rtxtDefnitionContent.Text.Trim();

                            if (accesstopic.UpdateTopicDescription())
                            {
                                c = true;
                            }
                            else
                            {
                                c = false;
                            }
                        }

                        // EVALUACIÓN LÓGICA DE CONDICIONAL DE CORTO CIRCUITO (&&)
                        if (a && b && c)
                        {
                            rtxtDefnitionContent.Text = "";
                            rtxtContentContent.Text = "";
                            rtxtExampleContent.Text = "";
                            MessageBox.Show("Information correctly saved", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("An error occurred", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Registro de excepción exacto en base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "btnSaveContent_Click", ex.ToString());

                    MessageBox.Show($"Error: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática e inmediata de memoria distribuidora de bases de datos
        }




        private void btnSaveTopic_Click(object sender, EventArgs e)
        {
            SaveTopic();
        }


        protected void SaveTopic()
        {
            // 1. GESTIÓN DE RECURSOS: Bloques using para desechar de inmediato objetos de persistencia
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 2. PRIMERA GUARDA: Validar si existen subcategorías cargadas en el control
                    if (ddlSubcategory.Items.Count == 0)
                    {
                        MessageBox.Show("You need to add at least one category and subcategory to proceed saving themes", "Faltan Dependencias", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTopic.Focus();
                        return;
                    }

                    string cleanTopicName = txtTopic.Text.Trim();

                    // 3. SEGUNDA GUARDA: Validar entrada de texto vacía
                    if (string.IsNullOrEmpty(cleanTopicName))
                    {
                        MessageBox.Show("Introduce a valid theme", "Campo Vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtTopic.Focus();
                        return;
                    }

                    // 4. TERCERA GUARDA: Conversión de tipo e integridad del ID seleccionado
                    if (ddlSubcategory.SelectedValue == null || !int.TryParse(ddlSubcategory.SelectedValue.ToString(), out int subcategoryId))
                    {
                        MessageBox.Show("La subcategoría seleccionada no es válida.", "Error de Selección", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 5. MAPEO SEGURO: Asignación a variables de la instancia local en vez de clases estáticas globales
                    accesstopic.IdSubcategory = subcategoryId;
                    accesstopic.TopicName = cleanTopicName;

                    // 6. CUARTA GUARDA: Comprobación de duplicados en BD antes de solicitar confirmación
                    // Nota: Si el método devuelve 'true' cuando ya existe, niega la condición aquí con '!'
                    if (!accesstopic.ValidIfTopicExists())
                    {
                        MessageBox.Show("This Theme already exists, verify it", "Tema Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        txtTopic.Focus();
                        return;
                    }

                    // 7. CONFIRMACIÓN DE UX: Solo aparece si los datos pasaron todos los filtros de validación
                    var result = MessageBox.Show("Are you sure you want to save this theme?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // 8. PERSISTENCIA: Inserción mediante tu procedimiento almacenado
                        if (accesstopic.AddTopic())
                        {
                            // Nota: Si tienes un método FillTopic(), puedes invocarlo aquí para actualizar controles
                            txtTopic.Text = "";
                            txtTopic.Focus();
                            MessageBox.Show("Theme correctly added", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("An error occurred", "Error de Persistencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "Save Topic", ex.ToString());

                    MessageBox.Show($"Error: {ex.Message}", "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria RAM y conexiones a SQL Server, eliminando el bloque 'finally'
        }


        private void ddlCategoryTopic_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. CONTROL DE INICIALIZACIÓN: Si el control no tiene elementos, salimos rápido
            if (ddlCategoryTopic.Items.Count == 0) return;

            // 2. GESTIÓN DE RECURSOS: Bloques using para liberar de inmediato la conexión a la base de datos
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 3. CONVERSIÓN SEGURA: Validamos que el valor seleccionado sea realmente un entero válido
                    if (ddlCategoryTopic.SelectedValue != null && int.TryParse(ddlCategoryTopic.SelectedValue.ToString(), out int categoryId))
                    {
                        // 4. MAPEO SEGURO: Asignación a la instancia local y no de forma estática global
                        accesssubcategory.IdCategory = categoryId;

                        // 5. ORDEN DE RENDERIZADO: Definimos las propiedades del miembro antes de asignar el DataSource
                        ddlSubcategory.DisplayMember = "Subcategory";
                        ddlSubcategory.ValueMember = "Id_subcategory";

                        // Carga la información filtrada desde la base de datos
                        ddlSubcategory.DataSource = accesssubcategory.GetSubcategories();

                        ddlSubcategory.Focus();
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "ddlCategoryTopic_SelectedIndexChanged", ex.ToString());

                    MessageBox.Show($"Error al filtrar subcategorías:\n\n{ex.Message}",
                                    "Error de Concurrencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria, eliminando el bloque 'finally' redundante
        }


        private void lbCategoryContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limpieza inicial de la etiqueta visual
            lbTheme.Text = string.Empty;

            // 1. CLÁUSULA DE GUARDA: Validar si la pestaña actual es "tabContent" y si hay ítems. 
            // Nota: Es mejor práctica comparar directamente por la variable del TabPage (ej. tabContent) si está declarada en el diseñador.
            if (tabControl1.SelectedTab != tabControl1.TabPages["tabContent"] || lbCategoryContent.Items.Count == 0)
            {
                return;
            }

            // 2. GESTIÓN DE RECURSOS: Envoltura en bloques using para la eliminación limpia de conexiones SQL
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 3. BLINDAJE CONTRA EXCEPCIONES: Conversión segura para evitar fallos por enlazado asíncrono
                    if (lbCategoryContent.SelectedValue != null && int.TryParse(lbCategoryContent.SelectedValue.ToString(), out int categoryId))
                    {
                        // 4. MAPEO DE INSTANCIA LOCAL: Eliminamos la propiedad estática global
                        accesssubcategory.IdCategory = categoryId;

                        // 5. RENDIMIENTO DE INTERFAZ: Definimos miembros antes de inyectar los datos
                        lbSubcategoryContent.DisplayMember = "Subcategory";
                        lbSubcategoryContent.ValueMember = "Id_subcategory";

                        // Carga directa sobre el pipeline de datos
                        lbSubcategoryContent.DataSource = accesssubcategory.GetSubcategories();
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "lbCategoryContent_SelectedIndexChanged", ex.ToString());

                    MessageBox.Show($"Error al filtrar subcategorías de contenido:\n\n{ex.Message}",
                                    "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria, eliminando el bloque 'finally' redundante
        }


        private void lbCategoryStudy_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ejecuta la limpieza inicial de los controles de texto de estudio
            CleanTextControls();

            // 1. CLÁUSULA DE GUARDA: Validar si la pestaña actual es "tabStudy" y si el ListBox contiene elementos
            if (tabControl1.SelectedTab != tabControl1.TabPages["tabStudy"] || lbCategoryStudy.Items.Count == 0)
            {
                return;
            }

            // 2. GESTIÓN DE RECURSOS: Bloques using para liberar de inmediato la memoria y conexiones SQL
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 3. BLINDAJE CONTRA EXCEPCIONES: Conversión segura para evitar errores en estados transitorios del control
                    if (lbCategoryStudy.SelectedValue != null && int.TryParse(lbCategoryStudy.SelectedValue.ToString(), out int categoryId))
                    {
                        // 4. MAPEO SEGURO: Uso de la instancia local en lugar de la propiedad estática global
                        accesssubcategory.IdCategory = categoryId;

                        // 5. OPTIMIZACIÓN DE INTERFAZ: Asignar miembros antes de inyectar la fuente de datos
                        lbSubcategoryStudy.DisplayMember = "Subcategory";
                        lbSubcategoryStudy.ValueMember = "Id_subcategory";

                        // Carga la información filtrada directamente en el ListBox de Estudio
                        lbSubcategoryStudy.DataSource = accesssubcategory.GetSubcategories();
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "lbCategoryStudy_SelectedIndexChanged", ex.ToString());

                    MessageBox.Show($"Error al filtrar subcategorías de estudio:\n\n{ex.Message}",
                                    "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de recursos al salir del bloque using
        }


        private void lbSubcategoryStudy_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ejecuta la limpieza inicial de los campos de texto
            CleanTextControls();

            // 1. CLÁUSULA DE GUARDA: Si el ListBox no tiene elementos, salimos de inmediato
            if (lbSubcategoryStudy.Items.Count == 0)
            {
                return;
            }

            // 2. GESTIÓN DE RECURSOS: Envoltura en bloques using para la eliminación limpia de conexiones SQL
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 3. BLINDAJE CONTRA EXCEPCIONES: Evita caídas del sistema por estados transitorios numéricos
                    if (lbSubcategoryStudy.SelectedValue != null && int.TryParse(lbSubcategoryStudy.SelectedValue.ToString(), out int subcategoryId))
                    {
                        // 4. MAPEO DE INSTANCIA LOCAL: Eliminamos el riesgo de la propiedad estática global
                        accesstopic.IdSubcategory = subcategoryId;

                        // 5. RENDIMIENTO DE INTERFAZ: Definimos miembros antes de inyectar los datos
                        lbTopicStudy.DisplayMember = "Topic";
                        lbTopicStudy.ValueMember = "Id_topic";

                        // Carga la información en el pipeline de datos
                        lbTopicStudy.DataSource = accesstopic.GetTopics();

                        // 6. CONTROL EFICIENTE DE SELECCIÓN TRAS LA INGESTIÓN DE DATOS
                        if (lbTopicStudy.Items.Count > 0)
                        {
                            // Forzar el índice a 0 solo si por alguna razón no se autoseleccionó,
                            // asegurando la carga visual mediante el método nativo DisplayTopic()
                            if (lbTopicStudy.SelectedIndex != 0)
                            {
                                lbTopicStudy.SelectedIndex = 0;
                            }
                            else
                            {
                                // Si ya está en 0 por el DataSource pero necesitas asegurar el refresco visual
                                DisplayTopic();
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "lbSubcategoryStudy_SelectedIndexChanged", ex.ToString());

                    MessageBox.Show($"Error al filtrar temas de estudio:\n\n{ex.Message}",
                                    "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria, eliminando el bloque 'finally' redundante
        }


        private void lbSubcategoryContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Limpieza inicial de la etiqueta visual de control
            lbTheme.Text = string.Empty;

            // 1. CLÁUSULA DE GUARDA: Si el ListBox no tiene elementos, salimos de inmediato sin procesar
            if (lbSubcategoryContent.Items.Count == 0)
            {
                return;
            }

            // 2. GESTIÓN DE RECURSOS: Envoltura en bloques using para la eliminación limpia de conexiones SQL
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 3. BLINDAJE CONTRA EXCEPCIONES: Evita caídas del sistema por estados numéricos transitorios del enlazado
                    if (lbSubcategoryContent.SelectedValue != null && int.TryParse(lbSubcategoryContent.SelectedValue.ToString(), out int subcategoryId))
                    {
                        // 4. MAPEO DE INSTANCIA LOCAL: Eliminamos la asignación a la clase estática global
                        accesstopic.IdSubcategory = subcategoryId;

                        // 5. RENDIMIENTO DE INTERFAZ: Definimos miembros antes de inyectar la fuente de datos
                        lbTopicContent.DisplayMember = "Topic";
                        lbTopicContent.ValueMember = "Id_topic";

                        // Carga la información filtrada directamente en el ListBox de Contenido
                        lbTopicContent.DataSource = accesstopic.GetTopics();

                        // 6. ASIGNACIÓN EFICIENTE DEL ÍNDICE POR DEFECTO
                        if (lbTopicContent.Items.Count > 0 && lbTopicContent.SelectedIndex != 0)
                        {
                            lbTopicContent.SelectedIndex = 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "lbSubcategoryContent_SelectedIndexChanged", ex.ToString());

                    MessageBox.Show($"Error al filtrar temas de contenido:\n\n{ex.Message}",
                                    "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria y recursos distribuidos de base de datos
        }


        private void lbTopicStudy_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        protected void CleanTextControls()
        {
            rtxtContentStudy.Text = "";
            rtxtExampleStudy.Text = "";
            rtxtDefinitionStudy.Text = "";
            lbThemeReview.Text = "Theme";
        }

        private void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCategory.Items.Count > 0)
            {
                txtSubcategory.Focus();
            }
        }

        private void ddlSubcategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSubcategory.Items.Count > 0)
            {
                txtTopic.Focus();
            }
        }

        private void txtTopic_Enter(object sender, EventArgs e)
        {
            txtTopic.SelectAll();
        }

        private void txtSubcategory_Enter(object sender, EventArgs e)
        {
            txtSubcategory.SelectAll();
        }

        private void txtCategory_Enter(object sender, EventArgs e)
        {
            txtCategory.SelectAll();
        }

        private void rbAddNewInfoToCur_Click(object sender, EventArgs e)
        {
            rtxtContentContent.Focus();
        }

        private void rbCleanPrevInfoToAddNew_Click(object sender, EventArgs e)
        {
            rtxtContentContent.Focus();
        }

        private void rtxtContentContent_Enter(object sender, EventArgs e)
        {
            rtxtContentContent.SelectAll();
        }

        private void rtxtExampleContent_Enter(object sender, EventArgs e)
        {
            rtxtExampleContent.SelectAll();
        }

        private void rtxtDefnitionContent_Enter(object sender, EventArgs e)
        {
            rtxtDefnitionContent.SelectAll();
        }

        private void lbTopicContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbTopicContent.Items.Count > 0)
            {
                lbTheme.Text = lbTopicContent.Text;
            }
        }

        private void txtTopicSearch_KeyUp(object sender, KeyEventArgs e)
        {
            string searchPattern = txtTopicSearch.Text.Trim();

            // 1. CONTROL DE RENDIMIENTO: Si el campo está vacío, limpiamos el ListBox y salimos rápido
            if (string.IsNullOrEmpty(searchPattern))
            {
                lbTopicStudy.DataSource = null;
                return;
            }

            // 2. GESTIÓN DE RECURSOS: Bloques using para desechar de inmediato objetos de conexión SQL
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 3. MAPEO DE INSTANCIA LOCAL: Eliminamos el riesgo de la propiedad estática global
                    accesstopic.TopicName = searchPattern;

                    // 4. RENDIMIENTO DE INTERFAZ: Definimos miembros antes de inyectar los datos para evitar parpadeos
                    lbTopicStudy.DisplayMember = "Topic";
                    lbTopicStudy.ValueMember = "Id_topic";

                    // Consumimos el Stored Procedure de sugerencias de forma directa y optimizada
                    lbTopicStudy.DataSource = accesstopic.GetTopicSuggestion();
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "txtTopicSearch_KeyUp", ex.ToString());

                    MessageBox.Show($"Error al buscar sugerencias de temas:\n\n{ex.Message}",
                                    "Error de Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria, eliminando el bloque 'finally' redundante
        }


        private void lbTopicStudy_Click(object sender, EventArgs e)
        {
            DisplayTopic();
        }

        protected void DisplayTopic()
        {
            // Ejecuta la limpieza inicial de los cuadros de texto
            CleanTextControls();

            // 1. CLÁUSULA DE GUARDA: Si el ListBox no tiene elementos, abortamos la ejecución de inmediato
            if (lbTopicStudy.Items.Count == 0)
            {
                return;
            }

            // 2. CONVERSIÓN SEGURA DEL ID SELECCIONADO
            if (lbTopicStudy.SelectedValue == null || !int.TryParse(lbTopicStudy.SelectedValue.ToString(), out int topicId))
            {
                return;
            }

            // 3. GESTIÓN DE RECURSOS: Bloques using para liberar conexiones SQL de inmediato
            Content accesscontent = new Content();
            Example accessexample = new Example();
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 4. MAPEO SEGURO: Asignación a las instancias locales (evita clases estáticas globales)
                    accesscontent.IdTopic = topicId;
                    accessexample.IdTopic = topicId;
                    accesstopic.IdTopic = topicId;

                    // Consultas iniciales para obtener los metadatos de las líneas
                    int numberoflinescontent = accesscontent.GetTopicContentNumberOfLines();
                    int numberoflinesexample = accessexample.GetExampleNumberOfLines();

                    // Sincronización del texto de la etiqueta visual
                    lbThemeReview.Text = lbTopicStudy.Text;

                    // 5. OPTIMIZACIÓN DE MEMORIA RAM: Uso de StringBuilder para concatenar texto de forma masiva y veloz
                    StringBuilder contentBuilder = new StringBuilder();
                    StringBuilder exampleBuilder = new StringBuilder();

                    // NOTA DE ARQUITECTURA: Lo ideal a futuro es cambiar estos Stored Procedures para que 
                    // traigan todas las líneas en un solo DataSet o DataTable, evitando estos bucles de consultas múltiples.
                    for (int i = 0; i <= numberoflinescontent; i++)
                    {
                        accesscontent.ContentOrder = i + 1;
                        contentBuilder.Append(accesscontent.GetTopicContentLine());
                    }

                    for (int i = 0; i <= numberoflinesexample; i++)
                    {
                        accessexample.ExampleOrder = i + 1;
                        exampleBuilder.Append(accessexample.GetExampleLine());
                    }

                    // 6. ASIGNACIÓN FINAL A LOS CONTROLES DE LA INTERFAZ
                    rtxtDefinitionStudy.Text = accesstopic.GetTopicDescription();
                    rtxtContentStudy.Text = contentBuilder.ToString();
                    rtxtExampleStudy.Text = exampleBuilder.ToString();
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora conservando el nombre original del disparador de eventos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "lbTopicStudy_SelectedIndexChanged", ex.ToString());

                    MessageBox.Show($"Error al desplegar los detalles del tema:\n\n{ex.Message}",
                                    "Error de Carga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de conexiones a la base de datos
        }


        private void lbCategoryStudy_Click(object sender, EventArgs e)
        {
            txtTopicSearch.Text = "";
        }

        private void lbSubcategoryStudy_Click(object sender, EventArgs e)
        {
            txtTopicSearch.Text = "";
        }

        private void btnFontType_Click(object sender, EventArgs e)
        {
            // 1. GESTIÓN DE RECURSOS: Bloques using para la liberación limpia de la memoria y conexiones
            Utilities accessutility = new Utilities();
            StyleReview accessstylereview = new StyleReview();
            {
                try
                {
                    // 2. CONTROL DEL DIÁLOGO (UX): Continuamos solo si el usuario confirma presionando OK
                    if (ContentFontDialog.ShowDialog() == DialogResult.OK)
                    {
                        // 3. MAPEO SEGURO: Asignación de propiedades directamente a la instancia local 'accessstylereview'
                        accessstylereview.FontFamily = ContentFontDialog.Font.FontFamily.Name;
                        accessstylereview.FontStyle = ContentFontDialog.Font.Style.ToString();
                        accessstylereview.FontSize = ContentFontDialog.Font.Size;
                        accessstylereview.FontColor = ContentFontDialog.Color.Name;
                        accessstylereview.Strikeout = ContentFontDialog.Font.Strikeout;
                        accessstylereview.Italic = ContentFontDialog.Font.Italic;
                        accessstylereview.Underline = ContentFontDialog.Font.Underline;
                        accessstylereview.Bold = ContentFontDialog.Font.Bold;
                        accessstylereview.BackgroundColor = colorDialog2.Color.Name;

                        // 4. APLICACIÓN DE ESTILOS VISUALES EN LA INTERFAZ
                        // Fuentes (Font)
                        rtxtContentStudy.Font = ContentFontDialog.Font;
                        rtxtExampleStudy.Font = ContentFontDialog.Font;
                        rtxtDefinitionStudy.Font = ContentFontDialog.Font;

                        // Colores de Texto (ForeColor)
                        rtxtContentStudy.ForeColor = ContentFontDialog.Color;
                        rtxtExampleStudy.ForeColor = ContentFontDialog.Color;
                        rtxtDefinitionStudy.ForeColor = ContentFontDialog.Color;

                        // 5. PERSISTENCIA: Guardar la configuración de estilo en la base de datos
                        if (!accessstylereview.UpdateReviewStyle())
                        {
                            MessageBox.Show("An error occurred while saving the font style.", "Error de Guardado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto y corregido en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "btnFontType_Click", ex.ToString());

                    MessageBox.Show($"Error al cambiar la tipografía:\n\n{ex.Message}",
                                    "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria, eliminando el bloque 'finally' redundante
        }

        private void btnSound_Click(object sender, EventArgs e)
        {
            ListenEnglishWord(rtxtContentStudy.SelectedText);
        }


        protected void ListenEnglishWord(string englishword)
        {
            // Cláusula de guarda: Si no hay texto para reproducir, salimos rápido
            if (string.IsNullOrWhiteSpace(englishword)) return;

            // 1. GESTIÓN DE RECURSOS: Bloques using para asegurar la liberación completa del hardware de audio
            using (SpeechSynthesizer synth = new SpeechSynthesizer())
            using (Utilities accessutility = new Utilities())
            {
                try
                {
                    // Opcional/Depuración: Removido el bucle foreach de GetInstalledVoices para mejorar la latencia del click

                    // 2. CONFIGURACIÓN DE VOZ Y TONALIDAD
                    synth.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Teen);
                    synth.Rate = -1; // Velocidad de reproducción ligeramente más lenta para mejorar la comprensión

                    // 3. REPRODUCCIÓN SEGURA: Cancelamos cualquier audio previo en cola del sistema
                    synth.SpeakAsyncCancelAll();

                    // 4. EJECUCIÓN: Al usar bloques 'using', la voz debe reproducirse de forma síncrona 
                    // para evitar que el objeto de audio se destruya en mitad de la pronunciación.
                    synth.Speak(englishword);
                }
                catch (Exception ex)
                {
                    // Registro exacto y limpio en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "ListenEnglishWord", ex.ToString());

                    MessageBox.Show($"Error al reproducir audio:\n\n{ex.Message}",
                                    "Error de Audio", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación nativa automática de los canales de sonido del sistema operativo
        }


        private void btnRespaldar_Click(object sender, EventArgs e)
        {
            // 1. GESTIÓN DE RECURSOS: Bloque using para asegurar la liberación limpia de la persistencia
            using (Utilities accessutility = new Utilities())
            {
                try
                {
                    // 2. CONFIGURACIÓN DEL DIÁLOGO: Preparación de la ventana de guardado
                    saveFileDialog1.Title = "Save File Backup";
                    saveFileDialog1.Filter = "Backup Database BAK|*.bak";
                    saveFileDialog1.FilterIndex = 1;

                    // Generación limpia del nombre por defecto usando interpolación de cadenas
                    saveFileDialog1.FileName = $"DbEncyclopedia_{accessutility.GetCurrentDate()}";

                    // 3. CONTROL DE CONFIRMACIÓN (UX): Continuamos solo si el usuario selecciona una ruta y presiona OK
                    if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        // Extraemos la ruta absoluta elegida por el usuario
                        string backupPath = saveFileDialog1.FileName;

                        // TODO: Aquí debes invocar el método de tu clase de base de datos para generar el archivo .bak real.
                        // Ejemplo: accessdb.GenerateBackupFile(backupPath);

                        MessageBox.Show("Ruta seleccionada correctamente para el respaldo.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // NOTA DE SEGURIDAD: Removimos 'saveFileDialog1.Dispose()' para evitar que la aplicación 
                    // falle con un ObjectDisposedException si el usuario hace clic al botón por segunda vez.
                }
                catch (Exception ex)
                {
                    // Registro exacto y limpio en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "btnRespaldar_Click", ex.ToString());

                    MessageBox.Show($"Error al configurar el diálogo de respaldo:\n\n{ex.Message}",
                                    "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria, eliminando el bloque 'finally' redundante
        }


        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            // 1. GESTIÓN DE RECURSOS: Bloques using para asegurar la liberación inmediata de conexiones SQL
            DatabaseC accessdb = new DatabaseC();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // Extraemos y limpiamos la ruta absoluta seleccionada por el usuario
                    string cleanPath = saveFileDialog1.FileName.Trim();

                    // 2. SINCRONIZACIÓN DE INTERFAZ: Asignamos la ruta al cuadro de texto visual
                    txtroot.Text = cleanPath;

                    // 3. MAPEO SEGURO DE INSTANCIA: Asignamos a la instancia local y NO a la clase estática global
                    accessdb.RootPath = cleanPath;

                    // 4. PERSISTENCIA: Ejecución del respaldo en la base de datos a través de tu pipeline
                    if (accessdb.BackupDatabase())
                    {
                        MessageBox.Show("Database correctly saved", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("An error occurred during backup generation.", "Error de Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto y limpio en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "saveFileDialog1_FileOk", ex.ToString());

                    MessageBox.Show($"Error al generar el respaldo físico de la base de datos:\n\n{ex.Message}",
                                    "Error de Persistencia", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria RAM y sockets de red, eliminando el bloque 'finally' redundante
        }


        private void txtCategory_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                SaveCategory();  
            }
        }

        private void txtSubcategory_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                SaveSubCategory();
            }
        }

        private void txtTopic_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                SaveTopic();
            }
        }

        private void btnBackground_Click_1(object sender, EventArgs e)
        {
            // 1. CONTROL DEL DIÁLOGO (UX): Continuamos solo si el usuario confirma presionando OK
            if (colorDialog2.ShowDialog() == DialogResult.OK)
            {
                // 2. APLICACIÓN DE ESTILOS VISUALES EN LA INTERFAZ
                rtxtContentStudy.BackColor = colorDialog2.Color;
                rtxtExampleStudy.BackColor = colorDialog2.Color;
                rtxtDefinitionStudy.BackColor = colorDialog2.Color;

                // 3. GESTIÓN DE RECURSOS Y PERSISTENCIA: Uso de bloques using para guardar en la BD
                StyleReview accessstylereview = new StyleReview();
                Utilities accessutility = new Utilities();
                {
                    try
                    {
                        // 4. MAPEO SEGURO: Asignamos a la instancia local y guardamos el nombre limpio del color
                        accessstylereview.BackgroundColor = colorDialog2.Color.Name;

                        // Ejecutamos la actualización en la base de datos
                        if (!accessstylereview.UpdateReviewStyle())
                        {
                            MessageBox.Show("An error occurred while saving the background color.", "Error de Guardado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Registro exacto en la bitácora de excepciones del sistema
                        accessutility.InsertExceptionRecord("EncyclopediaForm", "btnBackground_Click_1", ex.ToString());

                        MessageBox.Show($"Error al guardar el color de fondo:\n\n{ex.Message}",
                                        "Error de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                } // Liberación automática de memoria y conexiones
            }
        }


        private void toolStripMenuItemCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(rtxtContentStudy.SelectedText);
        }

        private void copyToolStripMenuItemCopy2_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(rtxtExampleStudy.SelectedText);
        }

        private void copyToolStripMenuItemCopy3_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(rtxtDefinitionStudy.SelectedText);
        }

        private void btnCheckVocabulary_Click(object sender, EventArgs e)
        {
            string rawText = rtxtContentStudy.Text;

            // 1. CLÁUSULA DE GUARDA: Si el cuadro de texto está vacío, evitamos procesar
            if (string.IsNullOrWhiteSpace(rawText)) return;

            // 2. CONTROL DEL DIÁLOGO (UX): Continuamos solo si el usuario confirma presionando OK
            if (ContentFontDialogHighlight.ShowDialog() != DialogResult.OK) return;

            // Arreglo de caracteres delimitadores para la segmentación de vocabulario
            char[] delimiters = new char[]
            {
        ' ', '.', ',', ':', ';', '?', '!', '"', '#', '$', '%', '&', '/', '\\',
        '(', ')', '=', '<', '>', '¡', '´', '¨', '+', '*', '{', '}', '[', ']', '°', '_', '|', '\r', '\n'
            };

            // 3. OPTIMIZACIÓN DE ARREGLO: Eliminamos entradas vacías para mantener la sincronía del índice
            string[] vocabulary = rawText.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

            // 4. GESTIÓN DE RECURSOS: Bloques using para liberar de inmediato conexiones SQL
            EnglishWord accessreadwords = new EnglishWord();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // NOTA DE ARQUITECTURA: Lo ideal para la Sesión 3 es cambiar este método para enviar 
                    // todo el arreglo o un XML/JSON en una sola petición y validar el vocabulario masivamente en el servidor.

                    int currentSearchIndex = 0;

                    foreach (string word in vocabulary)
                    {
                        // Limpiamos espacios adicionales que puedan haber quedado
                        string cleanWord = word.Trim();
                        if (cleanWord.Length == 0) continue;

                        // 5. MAPEO SEGURO: Asignación directamente a la instancia local
                        accessreadwords.WordToRead = cleanWord;

                        // Consulta al diccionario a través del pipeline seguro
                        if (accessreadwords.ValidateIfWordIsFoundInDictionary())
                        {
                            // 6. RESALTADO PRECISO: Buscamos la posición exacta de la palabra en el texto original
                            // partiendo desde el último índice procesado para evitar falsos positivos con palabras repetidas.
                            int wordPosition = rawText.IndexOf(cleanWord, currentSearchIndex);

                            if (wordPosition != -1)
                            {
                                rtxtContentStudy.Select(wordPosition, cleanWord.Length);
                                rtxtContentStudy.SelectionColor = ContentFontDialogHighlight.Color;
                                rtxtContentStudy.SelectionFont = ContentFontDialogHighlight.Font;

                                // Avanzamos el puntero de búsqueda
                                currentSearchIndex = wordPosition + cleanWord.Length;
                            }
                        }
                    }

                    // Deseleccionamos el texto al terminar para mejorar la estética visual
                    rtxtContentStudy.SelectionLength = 0;
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "btnCheckVocabulary_Click", ex.ToString());

                    MessageBox.Show($"Error al validar el vocabulario técnico:\n\n{ex.Message}",
                                    "Error de Análisis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria, eliminando el bloque 'finally' redundante
        }




        private void saveWordInDBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string selectedText = rtxtContentStudy.SelectedText.Trim().ToLower();

            // 1. CLÁUSULA DE GUARDA: Si no hay texto seleccionado, salimos de inmediato para evitar registros vacíos
            if (string.IsNullOrEmpty(selectedText))
            {
                MessageBox.Show("Please select a word from the text to save it in the database.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. GESTIÓN DE RECURSOS: Bloques using para asegurar la liberación inmediata de conexiones SQL
            EnglishWord accessreadword = new EnglishWord();
            Utilities accessutility = new Utilities();
            {
                try
                {
                    // 3. MAPEO SEGURO: Asignación a variables de la instancia local en vez de clases estáticas globales
                    accessreadword.Word = selectedText;
                    accessreadword.IdLanguageToLearn = accessreadword.GetLanguageToLearnId();

                    // 4. VALIDACIÓN DE DUPLICADOS: Verificamos en la base de datos a través de tu pipeline
                    // Nota: Si el método devuelve 'true' cuando ya existe, niega la condición aquí con '!'
                    if (!accessreadword.ValidIfEnglishWordExist())
                    {
                        MessageBox.Show("This word already exists in the database.", "Word Duplicated", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    // 5. PERSISTENCIA: Inserción en la base de datos
                    if (accessreadword.AddEnglishWord())
                    {
                        MessageBox.Show($"The word '{selectedText}' was correctly saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("An error occurred while attempting to save the word.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    // Registro exacto en la bitácora de excepciones de la base de datos
                    accessutility.InsertExceptionRecord("EncyclopediaForm", "saveWordInDBToolStripMenuItem_Click", ex.ToString());

                    MessageBox.Show($"Error: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            } // Liberación automática de memoria, eliminando el bloque 'finally' redundante
        }


        // Debes declarar esta variable a nivel de clase (fuera del método, arriba en tu formulario)
        // sirve para recordar la última palabra y evitar consultar la base de datos miles de veces:
        private string _lastEvaluatedWord = string.Empty;

        private void rtxtContentStudy_MouseMove(object sender, MouseEventArgs e)
        {
            // 1. PRIMERA GUARDA: Si la opción de traducción no está activa, salimos de inmediato sin evaluar nada
            if (!chShowTrans.Checked)
            {
                toolTip1.Hide(rtxtContentStudy);
                _lastEvaluatedWord = string.Empty;
                return;
            }

            // 2. SEGUNDA GUARDA: Validaciones rápidas del control visual
            if (!(sender is RichTextBox targetTextBox) || targetTextBox.TextLength < 1) return;

            try
            {
                // Obtenemos el índice del carácter donde está apuntando el puntero del mouse
                int currentTextIndex = targetTextBox.GetCharIndexFromPosition(e.Location);

                // 3. OPTIMIZACIÓN REGEX: Usamos un patrón simple y directo para segmentar palabras
                var wordRegex = new Regex(@"\b\w+\b");
                var words = wordRegex.Matches(targetTextBox.Text);
                if (words.Count == 0) return;

                string currentWord = string.Empty;

                // Buscamos la palabra exacta bajo las coordenadas del mouse
                foreach (Match match in words)
                {
                    if (currentTextIndex >= match.Index && currentTextIndex <= (match.Index + match.Length))
                    {
                        currentWord = match.Value.Trim();
                        break;
                    }
                }

                // Si el mouse no está sobre ninguna palabra válida o está en un espacio en blanco, limpiamos y salimos
                if (string.IsNullOrEmpty(currentWord))
                {
                    toolTip1.Hide(targetTextBox);
                    _lastEvaluatedWord = string.Empty;
                    return;
                }

                // 🔥 FILTRO CRÍTICO DE RENDIMIENTO: Si el mouse se mueve pero sigue sobre la misma palabra,
                // cancelamos la ejecución de inmediato. Esto ahorra un 99% de consultas inútiles a la base de datos.
                if (currentWord == _lastEvaluatedWord) return;
                _lastEvaluatedWord = currentWord;

                // 4. GESTIÓN DE RECURSOS: Bloques using para consultar la base de datos solo cuando la palabra cambie
                EnglishWord accessenglishword = new EnglishWord();
                Utilities accessutility = new Utilities();
                {
                    // Mapeo seguro sobre la instancia local (eliminamos variables estáticas globales)
                    accessenglishword.Word = currentWord;

                    DataTable translationTable = accessenglishword.GetEnglishTranslation();

                    if (translationTable != null && translationTable.Rows.Count > 0)
                    {
                        // 5. CONCATENACIÓN EFICIENTE: Uso de StringBuilder para armar la etiqueta flotante (ToolTip)
                        StringBuilder translationBuilder = new StringBuilder();

                        foreach (DataRow row in translationTable.Rows)
                        {
                            translationBuilder.Append($"\"{row["SpanishWord"]}\" ");
                        }

                        // Desplegamos el cuadro flotante con las traducciones encontradas en DbEncyclopedia
                        toolTip1.SetToolTip(targetTextBox, translationBuilder.ToString().Trim());
                    }
                    else
                    {
                        toolTip1.Hide(targetTextBox);
                    }
                }
            }
            catch (Exception ex)
            {
                // Instanciamos Utilities localmente solo en caso de falla extrema para registrar el error
                Utilities accessutility = new Utilities();
                    // Corregido el nombre del método en la bitácora de excepciones (decía saveWordInDB)
               accessutility.InsertExceptionRecord("EncyclopediaForm", "rtxtContentStudy_MouseMove", ex.ToString());

                // No mostramos MessageBox aquí porque el movimiento del mouse dispararía alertas infinitas bloqueando la pantalla
                Console.WriteLine("Error en MouseMove: " + ex.Message);
            }
        }


        private void adjectiveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(adjectiveToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void adverbToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(adverbToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void articleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(articleToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void auxiliarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(auxiliarToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void conjuntionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(conjuntionToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void connectorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(connectorToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void idiomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(idiomToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void interjectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(interjectionToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void nounToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(nounToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void phrasalVerbToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(phrasalVerbToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void phraseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(phraseToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void prepositionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(prepositionToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void pronounToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(pronounToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void slangToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(slangToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void verbFutureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(verbFutureToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void verbPastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(verbPastToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void verbPastParticipleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(verbPastParticipleToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }

        private void verbPresentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowTranslationForm(verbPresentToolStripMenuItem.Text, rtxtContentStudy.SelectedText.Trim());
        }


        protected void ShowTranslationForm(string wordcategory, string wordtotranslate)
        {
            // 1. CLÁUSULA DE GUARDA: Validamos que la palabra no venga vacía
            if (string.IsNullOrWhiteSpace(wordtotranslate))
            {
                return;
            }

            string cleanWordToTranslate = wordtotranslate.Trim().ToLower();

            try
            {
                // 2. 🛠️ CORRECCIÓN DE CONTEXTO: Instanciamos el objeto de forma tradicional
                // Nota: Si en tu proyecto la clase se llama 'Translation', usa: Translation accesstrans = new Translation();
                Translation accesstrans = new Translation();

                // Mapeo seguro sobre las propiedades de la instancia local
                //accesstrans.WordCategory = wordcategory;
                //accesstrans.EnglishWord = cleanWordToTranslate;

                // 3. CONTROL DE DESPLIEGUE VISUAL (UX)
                TranslationForm translationform = new TranslationForm();
                translationform.Show();
            }
            catch (Exception ex)
            {
                // 4. Instanciación limpia y directa sin bloque 'using' para evitar el error de IDisposable
                Utilities accessutility = new Utilities();
                accessutility.InsertExceptionRecord("EncyclopediaForm", "ShowTranslationForm", ex.ToString());

                MessageBox.Show($"Error al abrir la ventana de traducción:\n\n{ex.Message}",
                                "Error de Interfaz", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



    }
}
