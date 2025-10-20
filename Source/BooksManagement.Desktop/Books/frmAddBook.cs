using BooksManagement.BLL;
using BooksManagement.Desktop.BookCopiesScreenManagement;
using BooksManagement.Desktop.Properties;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BooksManagement.Desktop.BooksScreensManagement
{
    public partial class frmAddBook : Form
    {
        enum enModeForm { Add = 1, Update = 2};
        enModeForm ModeForm;

        DataView CategoriesNames;
        List<string> AuthorsNames;
        AutoCompleteStringCollection authorsNames = new AutoCompleteStringCollection();
        BooksManager book;
        Books_Authors_Manager Book_Author;

        public frmAddBook()
        {
            InitializeComponent();

            ModeForm = enModeForm.Add;
            AuthorsNames = AuthorsManager.GetAuthorsNames();
            authorsNames.AddRange(AuthorsNames.ToArray());
        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddBook_Load(object sender, EventArgs e)
        {
            CategoriesNames = CategoriesManager.GetAllActiveCategories().DefaultView;

            for (short i = 0; i < CategoriesNames.Count; i++)
            {
                cbCategories.Items.Add(CategoriesNames[i][1]);
            }

            if (cbCategories.Items.Count > 0)
                cbCategories.SelectedIndex = 0;
        }


        private void FiledValidating(object sender, CancelEventArgs e)
        {
            Guna2TextBox txt = (Guna2TextBox)sender;

            if(string.IsNullOrEmpty(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "Doesn't Empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }
        }

        private bool IsFiledEmpty()
        {
            if (string.IsNullOrEmpty(txtTitle.Text) || string.IsNullOrEmpty(txtISBN.Text) || 
                string.IsNullOrEmpty(txtAuthorName.Text))
                return true;

            return false;
        }

        private void EditPropertiesControls()
        {
            txtBookID.Text = (book != null ? txtBookID.Text = book.BookID.ToString() : "?");
            lblBookID.Visible = true;
            txtBookID.Visible = true;
            txtTitle.ReadOnly = true;
            txtISBN.ReadOnly = true;
            btnRemoveImage.Visible = true;
            datePublisherBook.Enabled = false;
            cbCategories.Enabled = false;
            lblTitle.Text = "تعديل بيانات الكتاب";
            lblTitle.Location = new Point(380, 33);
        }

        private void ReadBookInfo()
        {
            book.Title = txtTitle.Text;
            book.ISBN = txtISBN.Text;
            book.Publisher = datePublisherBook.Value;
            book.BookImagePath = (picImageBook.Image is null ? "" : picImageBook.Tag.ToString());
            book.AdditionalDetails = richtxtAddtionalDetials.Text;
        }
        private void UpdateBookInfo()
        {
            ReadBookInfo();
        }

        private void ReadBook_Author_Info(ref Books_Authors_Manager Book_Author, long AuthorID, long BookID)
        {
            Book_Author.AuthorID = AuthorID;
            Book_Author.BookID = BookID;
        }
        private void UpdateBook_Author_Info(ref Books_Authors_Manager Book_Author, long AuthorID, long BookID)
        {
            ReadBook_Author_Info(ref Book_Author, AuthorID, BookID);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {            
            if (!IsFiledEmpty())
            {
                long AuthorID = -1;

                if (ModeForm == enModeForm.Add)
                {
                    book = new BooksManager();
                    book.CategoryID = CategoriesManager.FindByName(cbCategories.Text).CategoryID;
                    ReadBookInfo();

                    if (book.Save())
                    {

                        using (frmDialogMessage message = new frmDialogMessage("تمت الاضافة بنجاح"))
                            message.ShowDialog();

                        AuthorID = AuthorsManager.GetAuthorIDByName(txtAuthorName.Text);

                        Book_Author = new Books_Authors_Manager();
                        ReadBook_Author_Info(ref Book_Author, AuthorID, book.BookID);

                        if(!Book_Author.Save())
                        {
                            using (frmDialogMessage message = new frmDialogMessage("هناك خطا في اضافة\n معلومات المؤلف"))
                                message.ShowDialog();
                        }

                        book.Mode = BooksManager.enMode.Update;
                        ModeForm = enModeForm.Update;

                        EditPropertiesControls();

                        clsMain.BlurBackground(new frmAddBookCopy(book.BookID, false));
                    }

                    else
                    {
                        using (frmDialogMessage message = new frmDialogMessage("لم تنجح عملية الاضافة"))
                            message.ShowDialog();
                    }
                }

                else if(ModeForm == enModeForm.Update)
                {
                    UpdateBookInfo();
                    AuthorID = AuthorsManager.GetAuthorIDByName(txtAuthorName.Text);

                    if (book.Save())
                    {
                        using (frmDialogMessage message = new frmDialogMessage("تم تعديل بيانات الكتاب بنجاح"))
                            message.ShowDialog();

                        UpdateBook_Author_Info(ref Book_Author, AuthorID, book.BookID);
                        if (!Book_Author.Save())
                        {
                            using (frmDialogMessage message = new frmDialogMessage("لايمكن تكرار نفس \nالمؤلف لهذا الكتاب"))
                                message.ShowDialog();
                        }                     
                    }

                    else
                    {
                        using (frmDialogMessage message = new frmDialogMessage("لم تنجح عملية التعديل"))
                            message.ShowDialog();
                    }
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("هناك حقول فارغة"))
                    message.ShowDialog();
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Title = "إضافة صورة كتاب";
            openFile.Filter = "All(*.*)|(*.*)|(.*png)|*.png|(*.jpg)|*.jpg|(*.jpg_large)|*.jpg_large";
            openFile.FilterIndex = 0;
            openFile.ShowDialog();

            if (!string.IsNullOrEmpty(openFile.FileName))
            {
                picImageBook.Image = Image.FromFile(openFile.FileName);
                picImageBook.Tag = openFile.FileName;
            }
        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            //FiledValidating(sender, e);
        }

        private void txtISBN_Validating(object sender, CancelEventArgs e)
        {
            //FiledValidating(sender, e);
        }

        private void txtAuthorName_TextChanged(object sender, EventArgs e)
        {
            txtAuthorName.AutoCompleteCustomSource = authorsNames;
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            picImageBook.Image = null;
        }
    }
}