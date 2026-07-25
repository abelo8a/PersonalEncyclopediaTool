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
            this.Dispose();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtSpanishWord.Text = "";
            txtSpanishWord.Focus();
        }

        private void TranslationForm_Load(object sender, EventArgs e)
        {
            txtWordCategory.Text = WordTraslation.WordCategory;
            txtEnglishWord.Text = WordTraslation.EnglishWord;
        }

        protected void Save()
        {
            EnglishWord accessengword = new EnglishWord();
            Category accesscategory = new Category();
            Utilities accessutility = new Utilities();

            try
            {
                if (txtSpanishWord.Text.Trim() != "")
                {
                    EnglishWord.Word = txtEnglishWord.Text.Trim();

                    var result = MessageBox.Show("Are you sure you want to proceed by introducing this word as " + txtWordCategory + " along with the translation(s) given?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        Category.CategoryDict = txtWordCategory.Text;
                        Translation.Id_Category = accesscategory.GetCategoryId();

                        EnglishWord.Id_LanguageToLearn = accessengword.GetLanguageIdToLearnDefault();

                        if (accessengword.ValidIfEnglishWordExist())
                        {
                            if (accessengword.AddEnglishWord())
                            {
                                Translation.Id_EnglishWord = accessengword.GetEnglishWordId();
                                AddSpanishandTranslationsWords();
                                this.Close();
                            }

                        }

                        else
                        {
                            Translation.Id_EnglishWord = accessengword.GetEnglishWordId();
                            AddSpanishandTranslationsWords();
                            this.Close();
                        }

                    }
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("TranslationForm", "Save", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                accessengword = null;
                accesscategory = null;
            }
        }

        protected void AddSpanishandTranslationsWords()
        {
            SpanishWord accessspanish = new SpanishWord();
            Translation accesstranslation = new Translation();
            Utilities accessutility = new Utilities();

            string[] words = null;
            string palabras = string.Empty;

            try
            {
                palabras = txtSpanishWord.Text.Trim();
                words = palabras.Split(',');

                SpanishWord.Id_LanguageToTranslate = accessspanish.GetLanguageIdToTranslateDefault();

                foreach (string s in words)
                {
                    SpanishWord.Word = s.Trim();

                    if (accessspanish.ValidIfSpanishWordExist())
                    {
                        if (accessspanish.AddSpanishWord())
                        {
                            Translation.Id_SpanishWord = accessspanish.GetSpanishWordId();
                        }

                        else
                        {
                            MessageBox.Show("An error occurred");
                        }
                    }

                    else
                    {
                        Translation.Id_SpanishWord = accessspanish.GetSpanishWordId();
                    }


                    if (accesstranslation.ValidIfEnglishTranslationExist())
                    {
                        if (accesstranslation.AddEnglishTranslation())
                        {

                        }

                        else
                        {
                            MessageBox.Show("An error occurred");
                        }

                    }

                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("TranslationForm", "Save", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                accessspanish = null;
                accesstranslation = null;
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
