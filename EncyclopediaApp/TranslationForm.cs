using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace EncyclopediaApp
{
    public partial class TranslationForm : Form
    {
        public TranslationForm()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtSpanishWord.Text = "";
            txtSpanishWord.Focus();
        }

        private void TranslationForm_Load(object sender, EventArgs e)
        {
            //txtWordCategory.Text = WordTraslation.WordCategory;
            //txtEnglishWord.Text = WordTraslation.EnglishWord;
        }

        protected void Save()
        {
            // 1. INSTANCIACIÓN TRADICIONAL: Evita errores de compilación por falta de IDisposable
            EnglishWord accessengword = new EnglishWord();
            Category accesscategory = new Category();
            Translation accesstranslation = new Translation();
            Utilities accessutility = new Utilities();

            string cleanSpanishWord = txtSpanishWord.Text.Trim();
            string cleanEnglishWord = txtEnglishWord.Text.Trim();
            string wordCategoryText = txtWordCategory.Text.Trim(); // Extraemos el texto una sola vez de forma eficiente

            // 2. CLÁUSULA DE GUARDA INTERFAZ: Si no hay datos básicos, salimos rápido del método
            if (string.IsNullOrEmpty(cleanSpanishWord) || string.IsNullOrEmpty(cleanEnglishWord) || string.IsNullOrEmpty(wordCategoryText))
            {
                MessageBox.Show("Please introduce the English word, the category, and its Spanish translation.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 3. CONFIRMACIÓN DE ACCIÓN (UX): 🛠️ CORRECCIÓN: Agregamos .Text a txtWordCategory para evitar error de tipo
                var result = MessageBox.Show($"Are you sure you want to proceed by introducing this word as {wordCategoryText} along with the translation(s) given?",
                                             "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result != DialogResult.Yes) return;

                // 4. MAPEO SEGURO: Asignación a variables de instancia local en lugar de clases estáticas globales
                accessengword.Word = cleanEnglishWord;
                accesscategory.CategoryDict = wordCategoryText;

                // Obtenemos e inyectamos los identificadores de metadatos correspondientes
                accesstranslation.IdCategory = accesscategory.GetCategoryId();
                accessengword.IdLanguageToLearn = accessengword.GetLanguageIdToLearnDefault();

                // 5. FLUJO DE PERSISTENCIA SIMPLIFICADO: Validamos la palabra en el diccionario remoto
                if (accessengword.ValidIfEnglishWordExist())
                {
                    if (!accessengword.AddEnglishWord())
                    {
                        MessageBox.Show("An error occurred while attempting to save the English word.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // Si falla la inserción base, detenemos el flujo para evitar inconsistencias
                    }
                }

                // 6. UNIFICACIÓN DE OPERACIÓN JERÁRQUICA: Recuperamos el ID (nuevo o existente) e insertamos traducciones
                accesstranslation.IdEnglishWord = accessengword.GetEnglishWordId();

                // Invocamos el método de inserción de términos en español que optimizamos en el paso anterior
                AddSpanishandTranslationsWords();

                // Cerramos el formulario de traducción de forma limpia
                this.Close();
            }
            catch (Exception ex)
            {
                // Registro exacto en la bitácora de excepciones de la base de datos
                accessutility.InsertExceptionRecord("TranslationForm", "Save", ex.ToString());

                MessageBox.Show($"Error: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        protected void AddSpanishandTranslationsWords()
        {
            // 1. INSTANCIACIÓN TRADICIONAL: Evita errores de compilación por falta de IDisposable
            SpanishWord accessspanish = new SpanishWord();
            Translation accesstranslation = new Translation();
            EnglishWord accessenglish = new EnglishWord(); // 🛠️ PASO 1: Instanciamos EnglishWord para recuperar su ID
            Utilities accessutility = new Utilities();

            string palabras = txtSpanishWord.Text.Trim();

            // 2. CLÁUSULA DE GUARDA INTERFAZ: Si no hay texto, salimos rápido
            if (string.IsNullOrEmpty(palabras))
            {
                MessageBox.Show("Please introduce at least one word to translate.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSpanishWord.Focus();
                return;
            }

            // 3. SEGMENTACIÓN LIMPIA: Eliminamos fragmentos vacíos si hay comas consecutivas
            string[] words = palabras.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            try
            {
                // Obtenemos el ID de idioma por defecto una sola vez fuera del bucle para ahorrar rendimiento
                accessspanish.IdLanguageToTranslate = accessspanish.GetLanguageIdToTranslateDefault();

                // 🛠️ PASO 2: Recuperamos el ID de la palabra en inglés actual directamente del motor de persistencia
                int currentEnglishWordId = accessenglish.GetEnglishWordId();

                bool allSavedSuccessfully = true;

                foreach (string s in words)
                {
                    string cleanWord = s.Trim();
                    if (string.IsNullOrEmpty(cleanWord)) continue; // Si la palabra quedó vacía tras el Trim, la ignoramos

                    // Asignamos el contexto de datos a las instancias correspondientes
                    accessspanish.Word = cleanWord;

                    // 🛠️ PASO 3: Aseguramos que cada iteración del bucle conozca a qué palabra en inglés pertenece
                    accesstranslation.IdEnglishWord = currentEnglishWordId;

                    // 4. LÓGICA DE PERSISTENCIA PARA LA PALABRA EN ESPAÑOL
                    if (accessspanish.ValidIfSpanishWordExist())
                    {
                        if (accessspanish.AddSpanishWord())
                        {
                            accesstranslation.IdSpanishWord = accessspanish.GetSpanishWordId();
                        }
                        else
                        {
                            allSavedSuccessfully = false;
                            continue; // Si falla la inserción de la palabra base, saltamos la traducción de este ítem
                        }
                    }
                    else
                    {
                        // Si la palabra ya existía, recuperamos su ID existente
                        accesstranslation.IdSpanishWord = accessspanish.GetSpanishWordId();
                    }

                    // 5. LÓGICA DE PERSISTENCIA PARA LA TRADUCCIÓN EN INGLÉS
                    if (accesstranslation.ValidIfEnglishTranslationExist())
                    {
                        if (!accesstranslation.AddEnglishTranslation())
                        {
                            allSavedSuccessfully = false;
                        }
                    }
                }

                // 6. FEEDBACK DE USUARIO (UX)
                if (allSavedSuccessfully)
                {
                    txtSpanishWord.Text = string.Empty;
                    MessageBox.Show("All words and translations were correctly saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("The process finished, but some words or translations could not be saved.", "Partial Success", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                // Registro exacto en la bitácora conservando el nombre original de tu formulario de traducción
                accessutility.InsertExceptionRecord("TranslationForm", "Save", ex.ToString());

                MessageBox.Show($"Error: {ex.Message}", "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void txtSpanishWord_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                Save();
            }
        }
    }
}
