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


        public void CheckIfLicensedIsUpdated()
        {
            Utilities accessutility = new Utilities();

            try
            {
                if (accessutility.ValidIfLicenseIsUpdated())
                {
                    Utilities.LicenceKey = "Pr0dCtr1!";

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
        }


        public void ReduceLogFile()
        {
            DatabaseC accessdb = new DatabaseC();
            Utilities accessutility = new Utilities();

            try
            {
                accessdb.ReduceLogFile();
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "ReduceLogFile", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessdb = null;
                accessutility = null;
            }
        }

        protected void CloseSimple()
        {
            this.Dispose();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Application.Exit();
        }

        public void Access()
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
        }

        private void EncyclopediaForm_Load(object sender, EventArgs e)
        {
            txtCategory.Focus();
            Access();
            GetDataBaseInfo();
            GetExpirationDate();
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

        public void GetExpirationDate()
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
        }

       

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
            Category accesscategory = new Category();
            Utilities accessutility = new Utilities();

            try
            {
                ddlCategory.DisplayMember = "Category";
                ddlCategory.ValueMember = "Id_category";
                ddlCategory.DataSource = accesscategory.GetCategories();

                ddlCategoryTopic.DisplayMember = "Category";
                ddlCategoryTopic.ValueMember = "Id_category";
                ddlCategoryTopic.DataSource = accesscategory.GetCategories();

                lbTopicContent.DataSource = null;
                lbTopicContent.Items.Clear();
                lbSubcategoryContent.DataSource = null;
                lbSubcategoryContent.Items.Clear();


                lbCategoryContent.DataSource = null;                
                lbCategoryContent.Items.Clear();
                lbCategoryContent.DataSource = accesscategory.GetCategories();
                lbCategoryContent.DisplayMember = "Category";
                lbCategoryContent.ValueMember = "Id_category";
                

                lbTopicStudy.DataSource = null;
                lbTopicStudy.Items.Clear();
                lbSubcategoryStudy.DataSource = null;
                lbSubcategoryStudy.Items.Clear();

                lbCategoryStudy.DataSource = null;
                lbCategoryStudy.Items.Clear();
                lbCategoryStudy.DataSource = accesscategory.GetCategories();
                lbCategoryStudy.DisplayMember = "Category";
                lbCategoryStudy.ValueMember = "Id_category";
                
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "FillCategory", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                accesscategory = null;
            }
        }


        public void FillSubcategory()
        {
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();

            try
            {
                if (ddlCategory.Items.Count > 0)
                {
                    Subcategory.Id_Category = int.Parse(ddlCategoryTopic.SelectedValue.ToString());

                    ddlSubcategory.DisplayMember = "Subcategory";
                    ddlSubcategory.ValueMember = "Id_subcategory";
                    ddlSubcategory.DataSource = accesssubcategory.GetSubcategories();
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "FillCategory", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                accesssubcategory = null;
            }
        }

        private void btnSaveCategory_Click(object sender, EventArgs e)
        {
            SaveCategory();   
        }

        protected void SaveCategory()
        {
            Category accesscategory = new Category();
            Utilities accessutility = new Utilities();

            try
            {
                if (txtCategory.Text.Trim() != "")
                {
                    Category.CategoryName = txtCategory.Text.Trim();

                    if (accesscategory.ValidIfCategoryExists())
                    {
                        var result = MessageBox.Show("Are you sure you want to save this category?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (result == DialogResult.Yes)
                        {
                            if (accesscategory.AddCategory())
                            {
                                FillCategory();
                                txtCategory.Text = "";
                                txtCategory.Focus();
                                MessageBox.Show("Category correctly added");
                            }

                            else
                            {
                                MessageBox.Show("An error occurred");
                            }
                        }
                    }

                    else
                    {
                        txtCategory.Focus();
                        MessageBox.Show("This category already exists, verify it");
                    }
                }

                else
                {
                    txtCategory.Focus();
                    MessageBox.Show("Introduce a valid category");
                }

            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "Save Category", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesscategory = null;
                accessutility = null;
            }
        }

        private void btnSaveSubCategory_Click(object sender, EventArgs e)
        {
            SaveSubCategory();
        }

        protected void SaveSubCategory()
        {
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();

            try
            {
                if (ddlCategory.Items.Count > 0)
                {
                    if (txtSubcategory.Text.Trim() != "")
                    {
                        Subcategory.SubcategoryName = txtSubcategory.Text.Trim();
                        Subcategory.Id_Category = int.Parse(ddlCategory.SelectedValue.ToString());

                        if (accesssubcategory.ValidIfSubcategoryExists())
                        {
                             var result = MessageBox.Show("Are you sure you want to save this subcategory?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                             if (result == DialogResult.Yes)
                             {
                                 if (accesssubcategory.AddSubcategory())
                                 {
                                     FillSubcategory();
                                     txtSubcategory.Text = "";
                                     txtSubcategory.Focus();
                                     MessageBox.Show("Subcategory correctly added");
                                 }

                                 else
                                 {
                                     MessageBox.Show("An error occurred");
                                 }
                             }
                        }

                        else
                        {
                            txtSubcategory.Focus();
                            MessageBox.Show("This subcategory already exists, verify it");
                        }
                    }

                    else
                    {
                        txtSubcategory.Focus();
                        MessageBox.Show("Introduce a valid subcategory");
                    }


                }

                else
                {
                    txtSubcategory.Focus();
                    MessageBox.Show("You need to add at least one category in order to save subcategories");
                }
            }


            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "Save Subcategory", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesssubcategory = null;
                accessutility = null;
            }
        }

        private void btnSaveContent_Click(object sender, EventArgs e)
        {
            Content accesscontent = new Content();
            Example accessexample = new Example();
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();
            string content = string.Empty;
            string example = string.Empty;
            string rowcontent = string.Empty;
            string rowexample = string.Empty;
            int j = 0;
            int k = 0;
            int contentorder = 0;
            int exampleorder = 0;
            bool a = true, b = true, c = true;

            try
            {
                if (lbTopicContent.Items.Count > 0)
                {
                    var result = MessageBox.Show("Are you sure you want to apply this action?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        Content.Id_Topic = int.Parse(lbTopicContent.SelectedValue.ToString());
                        Example.Id_Topic = int.Parse(lbTopicContent.SelectedValue.ToString());
                        content = rtxtContentContent.Text.Trim();
                        example = rtxtExampleContent.Text.Trim();


                        if (rtxtContentContent.Text.Trim() != "")
                        {
                            if (rbAddNewInfoToCur.Checked == true)
                            {
                                contentorder = accesscontent.GetTopicContentNumberOfLines();

                                for (int i = 0; i < content.Length; i++)
                                {
                                    j = j + 1;

                                    rowcontent = rowcontent + content[i];

                                    if (j == 255 || i == content.Length - 1)
                                    {
                                        contentorder = contentorder + 1;
                                        Content.ContentT = rowcontent;
                                        Content.ContentOrder = contentorder;

                                        if (i == content.Length - 1)
                                        {
                                            Content.ContentT = Content.ContentT + System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine;
                                        }

                                        if (accesscontent.AddContentDetail())
                                        {
                                            rowcontent = string.Empty;
                                            j = 0;
                                            a = true;
                                        }

                                        else
                                        {
                                            a = false;
                                        }

                                    }
                                }
                            }


                            if (rbCleanPrevInfoToAddNew.Checked == true)
                            {
                                if (accesscontent.DeleteContentDetail())
                                {
                                    for (int i = 0; i < content.Length; i++)
                                    {
                                        j = j + 1;

                                        rowcontent = rowcontent + content[i];

                                        if (j == 255 || i == content.Length - 1)
                                        {
                                            contentorder = contentorder + 1;
                                            Content.ContentT = rowcontent;
                                            Content.ContentOrder = contentorder;

                                            if (i == content.Length - 1)
                                            {
                                                Content.ContentT = Content.ContentT + System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine;
                                            }

                                            if (accesscontent.AddContentDetail())
                                            {
                                                rowcontent = string.Empty;
                                                j = 0;
                                                a = true;
                                            }

                                            else
                                            {
                                                a = false;
                                            }

                                        }
                                    }

                                }

                                else
                                {
                                    a = false;
                                }

                            }
                        }



                        if (rtxtExampleContent.Text.Trim() != "")
                        {
                            if (rbAddNewInfoToCur.Checked == true)
                            {
                                exampleorder = accessexample.GetExampleNumberOfLines();

                                for (int i = 0; i < example.Length; i++)
                                {
                                    k = k + 1;

                                    rowexample = rowexample + example[i];

                                    if (k == 256 || i == example.Length - 1)
                                    {
                                        exampleorder = exampleorder + 1;
                                        Example.ExampleT = rowexample;
                                        Example.ExampleOrder = exampleorder;

                                        if (i == example.Length - 1)
                                        {
                                            Example.ExampleT = Example.ExampleT + System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine;
                                        }

                                        if (accessexample.AddExamples())
                                        {
                                            rowexample = string.Empty;
                                            k = 0;
                                            b = true;
                                        }

                                        else
                                        {
                                            b = false;
                                        }

                                    }
                                }
                            }

                            if (rbCleanPrevInfoToAddNew.Checked == true)
                            {
                                if (accessexample.DeleteExamples())
                                {
                                    for (int i = 0; i < example.Length; i++)
                                    {
                                        k = k + 1;

                                        rowexample = rowexample + example[i];

                                        if (k == 256 || i == example.Length - 1)
                                        {
                                            exampleorder = exampleorder + 1;
                                            Example.ExampleT = rowexample;
                                            Example.ExampleOrder = exampleorder;

                                            if (i == example.Length - 1)
                                            {
                                                Example.ExampleT = Example.ExampleT + System.Environment.NewLine + System.Environment.NewLine + System.Environment.NewLine;
                                            }

                                            if (accessexample.AddExamples())
                                            {
                                                rowexample = string.Empty;
                                                k = 0;
                                                b = true;
                                            }

                                            else
                                            {
                                                b = false;
                                            }

                                        }
                                    }

                                }

                                else
                                {
                                    b = false;
                                }

                            }
                        }


                        if (rtxtDefnitionContent.Text.Trim() != "")
                        {
                            Topic.Id_Topic = int.Parse(lbTopicContent.SelectedValue.ToString());
                            Topic.Description = rtxtDefnitionContent.Text.Trim();

                            if (accesstopic.UpdateTopicDescription())
                            {
                                c = true;
                            }

                            else
                            {
                                c = false;                                
                            }
                        }

                        if (a == true & b == true & c == true)
                        {
                            rtxtDefnitionContent.Text = "";
                            rtxtContentContent.Text = "";
                            rtxtExampleContent.Text = "";
                            MessageBox.Show("Information correctly saved");
                        }

                        else
                        {
                            MessageBox.Show("An error occurred");
                        }


                    }


                }

                else
                {
                    MessageBox.Show("Select a theme from the list to proceed");
                }
            }


            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "btnSaveContent_Click", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesscontent = null;
                accessexample = null;
                accesstopic = null;
                accessutility = null;
                content = null;
                example = null;
                rowcontent = null;
                rowexample = null;
            }
        }

        private void btnSaveTopic_Click(object sender, EventArgs e)
        {
            SaveTopic();
        }


        protected void SaveTopic()
        {
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();

            try
            {
                if (ddlSubcategory.Items.Count > 0)
                {
                    if (txtTopic.Text.Trim() != "")
                    {
                        Topic.Id_Subcategory = int.Parse(ddlSubcategory.SelectedValue.ToString());
                        Topic.TopicName = txtTopic.Text.Trim();

                        if (accesstopic.ValidIfTopicExists())
                        {
                             var result = MessageBox.Show("Are you sure you want to save this theme?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                             if (result == DialogResult.Yes)
                             {
                                 if (accesstopic.AddTopic())
                                 {
                                     txtTopic.Text = "";
                                     txtTopic.Focus();
                                     MessageBox.Show("Theme correctly added");
                                 }

                                 else
                                 {
                                     MessageBox.Show("An error occurred");
                                 }
                             }
                        }

                        else
                        {
                            txtTopic.Focus();
                            MessageBox.Show("This Theme already exists, verify it");
                        }

                    }

                    else
                    {
                        txtTopic.Focus();
                        MessageBox.Show("Introduce a valid theme");
                    }
                }

                else
                {
                    txtTopic.Focus();
                    MessageBox.Show("You need to add at least one category and subcategory to proceed saving themes");
                }


            }


            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "Save Topic", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesstopic = null;
                accessutility = null;
            }
        }

        private void ddlCategoryTopic_SelectedIndexChanged(object sender, EventArgs e)
        {
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();

            try
            {
                if (ddlCategoryTopic.Items.Count > 0)
                {
                    Subcategory.Id_Category = int.Parse(ddlCategoryTopic.SelectedValue.ToString());

                    ddlSubcategory.DisplayMember = "Subcategory";
                    ddlSubcategory.ValueMember = "Id_subcategory";
                    ddlSubcategory.DataSource = accesssubcategory.GetSubcategories();
                    ddlSubcategory.Focus();
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "ddlCategoryTopic_SelectedIndexChanged", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesssubcategory = null;
                accessutility = null;
            }
        }

        private void lbCategoryContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();

            try
            {
                lbTheme.Text = "";

                if (tabControl1.SelectedTab == tabControl1.TabPages["tabContent"])
                {                    
                    if (lbCategoryContent.Items.Count > 0)
                    {
                        Subcategory.Id_Category = int.Parse(lbCategoryContent.SelectedValue.ToString());

                        lbSubcategoryContent.DisplayMember = "Subcategory";
                        lbSubcategoryContent.ValueMember = "Id_subcategory";
                        lbSubcategoryContent.DataSource = accesssubcategory.GetSubcategories();
                    }
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "lbCategoryContent_SelectedIndexChanged", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesssubcategory = null;
                accessutility = null;
            }
        }

        private void lbCategoryStudy_SelectedIndexChanged(object sender, EventArgs e)
        {
            Subcategory accesssubcategory = new Subcategory();
            Utilities accessutility = new Utilities();

            try
            {
                CleanTextControls();

                if (tabControl1.SelectedTab == tabControl1.TabPages["tabStudy"])
                {
                    if (lbCategoryStudy.Items.Count > 0)
                    {
                        Subcategory.Id_Category = int.Parse(lbCategoryStudy.SelectedValue.ToString());

                        lbSubcategoryStudy.DisplayMember = "Subcategory";
                        lbSubcategoryStudy.ValueMember = "Id_subcategory";
                        lbSubcategoryStudy.DataSource = accesssubcategory.GetSubcategories();                        
                    }
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "lbCategoryStudy_SelectedIndexChanged", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesssubcategory = null;
                accessutility = null;
            }
        }

        private void lbSubcategoryStudy_SelectedIndexChanged(object sender, EventArgs e)
        {
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();

            try
            {
                CleanTextControls();

                if (lbSubcategoryStudy.Items.Count > 0)
                {
                    Topic.Id_Subcategory = int.Parse(lbSubcategoryStudy.SelectedValue.ToString());

                    lbTopicStudy.DisplayMember = "Topic";
                    lbTopicStudy.ValueMember = "Id_topic";
                    lbTopicStudy.DataSource = accesstopic.GetTopics();

                    if (lbTopicStudy.Items.Count > 0)
                    {
                        lbTopicStudy.SelectedIndex = 0;
                        DisplayTopic();
                    }
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "lbSubcategoryStudy_SelectedIndexChanged", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesstopic = null;
                accessutility = null;
            }
        }

        private void lbSubcategoryContent_SelectedIndexChanged(object sender, EventArgs e)
        {
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();

            try
            {
                lbTheme.Text = "";

                if (lbSubcategoryContent.Items.Count > 0)
                {
                    Topic.Id_Subcategory = int.Parse(lbSubcategoryContent.SelectedValue.ToString());

                    lbTopicContent.DisplayMember = "Topic";
                    lbTopicContent.ValueMember = "Id_topic";
                    lbTopicContent.DataSource = accesstopic.GetTopics();

                    if (lbTopicContent.Items.Count > 0)
                    {
                        lbTopicContent.SelectedIndex = 0;
                    }
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "lbSubcategoryContent_SelectedIndexChanged", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesstopic = null;
                accessutility = null;
            }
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
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();

            try
            {
                lbTopicStudy.DataSource = null;
                lbTopicStudy.Items.Clear();               
                Topic.TopicName = txtTopicSearch.Text.Trim();
                lbTopicStudy.DataSource = accesstopic.GetTopicSuggestion();
                lbTopicStudy.DisplayMember = "Topic";
                lbTopicStudy.ValueMember = "Id_topic";               
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "txtTopicSearch_KeyUp", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                accesstopic = null;
            }
        }

        private void lbTopicStudy_Click(object sender, EventArgs e)
        {
            DisplayTopic();
        }

        protected void DisplayTopic()
        {
            Content accesscontent = new Content();
            Example accessexample = new Example();
            Topic accesstopic = new Topic();
            Utilities accessutility = new Utilities();

            int numberoflinescontent;
            string content = string.Empty;
            int numberoflinesexample;
            string example = string.Empty;

            try
            {
                CleanTextControls();


                if (lbTopicStudy.Items.Count > 0)
                {

                    Content.Id_Topic = int.Parse(lbTopicStudy.SelectedValue.ToString());
                    numberoflinescontent = accesscontent.GetTopicContentNumberOfLines();
                    Example.Id_Topic = int.Parse(lbTopicStudy.SelectedValue.ToString());
                    numberoflinesexample = accessexample.GetExampleNumberOfLines();
                    lbThemeReview.Text = lbTopicStudy.Text;

                    for (int i = 0; i <= numberoflinescontent; i++)
                    {
                        Content.ContentOrder = i + 1;
                        content = content + accesscontent.GetTopicContentLine();
                    }

                    for (int i = 0; i <= numberoflinesexample; i++)
                    {
                        Example.ExampleOrder = i + 1;
                        example = example + accessexample.GetExampleLine();

                    }

                    Topic.Id_Topic = int.Parse(lbTopicStudy.SelectedValue.ToString());
                    rtxtDefinitionStudy.Text = accesstopic.GetTopicDescription();

                    rtxtContentStudy.Text = content;
                    rtxtExampleStudy.Text = example;

                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "lbTopicStudy_SelectedIndexChanged", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accesscontent = null;
                accessexample = null;
                accesstopic = null;
                accessutility = null;
                content = null;
                example = null;
            }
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
            Utilities accessutility = new Utilities();
            StyleReview accessstylereview = new StyleReview();
            var cvt = new FontConverter();

            try
            {
                if (ContentFontDialog.ShowDialog() != DialogResult.Cancel)
                {
                    StyleReview.FontFamily = ContentFontDialog.Font.FontFamily.Name;
                    StyleReview.FontStyle = ContentFontDialog.Font.Style.ToString();
                    StyleReview.FontSize = ContentFontDialog.Font.Size;
                    StyleReview.FontColor = ContentFontDialog.Color.Name;
                    StyleReview.Strikeout = ContentFontDialog.Font.Strikeout;
                    StyleReview.Italic = ContentFontDialog.Font.Italic;
                    StyleReview.Underline = ContentFontDialog.Font.Underline;
                    StyleReview.Bold = ContentFontDialog.Font.Bold;
                    StyleReview.BackgroundColor = colorDialog2.Color.Name;

                    rtxtContentStudy.Font = ContentFontDialog.Font;
                    rtxtExampleStudy.Font = ContentFontDialog.Font;
                    rtxtDefinitionStudy.Font = ContentFontDialog.Font;

                    rtxtContentStudy.ForeColor = ContentFontDialog.Color;
                    rtxtExampleStudy.ForeColor = ContentFontDialog.Color;
                    rtxtDefinitionStudy.ForeColor = ContentFontDialog.Color;

                    if (accessstylereview.UpdateReviewStyle())
                    {
                        
                    }

                    else
                    {
                        MessageBox.Show("An error occurred");
                    }
                }

            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "lbTopicStudy_SelectedIndexChanged", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                accessstylereview = null;
            }


        }
        

        

        private void btnSound_Click(object sender, EventArgs e)
        {
            ListenEnglishWord(rtxtContentStudy.SelectedText);
        }


        protected void ListenEnglishWord(string englishword)
        {
            SpeechSynthesizer synth = new SpeechSynthesizer();
            Utilities accessutility = new Utilities();
            PromptBuilder builder = new PromptBuilder();

            try
            {
                foreach (InstalledVoice voice in synth.GetInstalledVoices())
                {

                    VoiceInfo info = voice.VoiceInfo;
                    Console.WriteLine(" Voice Name: " + info.Name);
                }

                synth.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Teen);

                synth.Rate = -1;
                builder.AppendText(englishword);
                synth.SpeakAsyncCancelAll();
                synth.SpeakAsync(builder);

            }


            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "ListenEnglishWord", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                builder = null;
                synth = null;
                accessutility = null;
            }
        }

        private void btnRespaldar_Click(object sender, EventArgs e)
        {
            Utilities accessutility = new Utilities();

            try
            {
                saveFileDialog1.Title = "Save File Backup";
                saveFileDialog1.Filter = "Backup Database BAK|*.bak";
                saveFileDialog1.FilterIndex = 1;
                saveFileDialog1.FileName = "DbEncyclopedia" + "_" + accessutility.GetCurrentDate();
                saveFileDialog1.ShowDialog();
                saveFileDialog1.Dispose();
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "btnRespaldar_Click", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
            }
        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            DatabaseC accessdb = new DatabaseC();
            Utilities accessutility = new Utilities();

            try
            {
                txtroot.Text = saveFileDialog1.FileName;
                DatabaseC.Root = txtroot.Text.Trim();

                if (accessdb.BackupDatabase())
                {
                    MessageBox.Show("Database correctly saved");
                }

                else
                {
                    MessageBox.Show("An error occurred");
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "saveFileDialog1_FileOk", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                accessdb = null;
            }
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
            if (colorDialog2.ShowDialog() != DialogResult.Cancel)
            {
                rtxtContentStudy.BackColor = colorDialog2.Color;
                rtxtExampleStudy.BackColor = colorDialog2.Color;
                rtxtDefinitionStudy.BackColor = colorDialog2.Color;

                StyleReview.BackgroundColor = colorDialog2.Color.ToString();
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
            EnglishWord accessreadwords = new EnglishWord();
            Utilities accessutility = new Utilities();

            int pos=0, inilen=0, len=0;
            string[] vocabulary;
         
            vocabulary = rtxtContentStudy.Text.Trim().Split(' ', '.', ',', ':', ';', '?', '!','"','#','$','%','&','/','\\','(',')','=', '<','>','¡','´','¨', '+','*', '{', '}', '[', ']', '°', '_', '|');

            try
            {
                if (ContentFontDialogHighlight.ShowDialog() != DialogResult.Cancel)
                {               
                    foreach (string s in vocabulary)
                    {

                        len = len + inilen;

                        EnglishWord.WordToRead = s;

                        if (accessreadwords.ValidateIfWordIsFoundInDictionary())
                        {
                            rtxtContentStudy.Select(len, s.Length);

                            rtxtContentStudy.SelectionColor = ContentFontDialogHighlight.Color;
                            rtxtContentStudy.SelectionFont = ContentFontDialogHighlight.Font;
                        }

                        inilen = s.Length + 1;
                        pos = pos + 1;
                    }
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "btnCheckVocabulary_Click", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }


            finally
            {
                accessutility = null;
                accessreadwords = null;
            }
        }

        

        private void saveWordInDBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnglishWord accessreadword = new EnglishWord();
            Utilities accessutility = new Utilities();

            try
            {
                EnglishWord.Word = rtxtContentStudy.SelectedText.Trim().ToLower();
                EnglishWord.Id_LanguageToLearn = accessreadword.GetLanguageToLearnId();

                if (accessreadword.ValidIfEnglishWordExist())
                {
                    if (accessreadword.AddEnglishWord())
                    {

                    }

                    else
                    {
                        MessageBox.Show("An error occurred");
                    }
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "saveWordInDBToolStripMenuItem_Click", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessreadword = null;
                accessutility = null;
            }
        }

        private void rtxtContentStudy_MouseMove(object sender, MouseEventArgs e)
        {
            EnglishWord accessenglishword = new EnglishWord();
            Utilities accessutility = new Utilities();

            try
            {

                if (chShowTrans.Checked == true)
                {
                    if (!(sender is RichTextBox)) return;
                    var targetTextBox = sender as RichTextBox;
                    if (targetTextBox.TextLength < 1) return;

                    var currentTextIndex = targetTextBox.GetCharIndexFromPosition(e.Location);

                    var wordRegex = new Regex(@"(\w+)");
                    var words = wordRegex.Matches(targetTextBox.Text);
                    if (words.Count < 1) return;

                    var currentWord = string.Empty;
                    for (var i = words.Count - 1; i >= 0; i--)
                    {
                        if (words[i].Index <= currentTextIndex)
                        {
                            currentWord = words[i].Value;
                            break;
                        }
                    }
                    if (currentWord == string.Empty) return;
                    
                    EnglishWord.Word = currentWord.Trim();
                    string translation = string.Empty;

                    foreach (DataRow row in accessenglishword.GetEnglishTranslation().Rows)
                    {
                        translation = translation + "\"" + row["SpanishWord"].ToString() + "\"" + " ";
                    }

                    toolTip1.SetToolTip(targetTextBox, translation);
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "saveWordInDBToolStripMenuItem_Click", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessenglishword = null;
                accessutility = null;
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
            TranslationForm translationform = new TranslationForm();
            Utilities accessutility = new Utilities();

            try
            {
                WordTraslation.WordCategory = wordcategory;
                WordTraslation.EnglishWord = wordtotranslate.ToLower();

                if (WordTraslation.EnglishWord != "")
                {
                    translationform.Show();
                }
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("EncyclopediaForm", "saveWordInDBToolStripMenuItem_Click", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
                translationform = null;
            }
        }

       
               
    }
}
