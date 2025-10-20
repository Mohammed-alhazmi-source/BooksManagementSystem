using BooksManagement.BLL;
using BooksManagement.Desktop.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BooksManagement.Desktop.BooksScreensManagement
{
    public partial class frmUpdateBook : Form
    {
        BooksManager _BookManager;
        List<string> Authors;//= new List<string>();

        AutoCompleteStringCollection AutoComplete = new AutoCompleteStringCollection();        

        public frmUpdateBook(long BookID)
        {
            InitializeComponent();

            _BookManager = BooksManager.FindByID(BookID);
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void frmUpdateBook_Load(object sender, EventArgs e)
        {
            if(_BookManager != null)
            {
                txtBookID.Text = _BookManager.BookID.ToString();
                txtTitle.Text = _BookManager.Title;
                txtISBN.Text = _BookManager.ISBN;
                PublisherBook.Value = _BookManager.Publisher;
                string categoryName = CategoriesManager.FindByID(_BookManager.CategoryID).CategoryName;
                cbCategories.Items.Add(categoryName);
                cbCategories.SelectedItem = categoryName;

                if (_BookManager.BookStatus)
                    cbBookStatus.Enabled = false;

                cbBookStatus.SelectedItem = (_BookManager.BookStatus ? "نشط" : "غير نشط");

                richtxtAddtionalDetials.Text = _BookManager.AdditionalDetails;

                if (!string.IsNullOrEmpty(_BookManager.BookImagePath))
                {
                    picImageBook.ImageLocation = _BookManager.BookImagePath;
                    picImageBook.Tag = _BookManager.BookImagePath;
                }

                Authors = AuthorsManager.GetAuthorsNames();
                AutoComplete.AddRange(Authors.ToArray());
            }

            else
            {
                using(frmDialogMessage message = new frmDialogMessage("هناك خطا في جلب البيانات"))
                {
                    message.ShowDialog();
                    this.Close();
                }
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Title = "إضافة صورة كتاب";
            openFile.Filter = "(.*png)|*.png|(*.jpg)|*.jpg";
            openFile.FilterIndex = 0;
            openFile.ShowDialog();

            if (!string.IsNullOrEmpty(openFile.FileName))
            {
                picImageBook.Image = Image.FromFile(openFile.FileName);
                picImageBook.Tag = openFile.FileName;
            }
        }

        private bool ValidateValueBookImageAndBookStatus()
        {
            if (picImageBook.Image != null)
                _BookManager.BookImagePath = picImageBook.Tag.ToString();
            else
                _BookManager.BookImagePath = "";

            if (cbBookStatus.SelectedItem.ToString() == "غير نشط" && cbBookStatus.Enabled == true)
                _BookManager.BookStatus = false;

            else if (cbBookStatus.SelectedItem.ToString() == "نشط" && cbBookStatus.Enabled == true)
                _BookManager.BookStatus = true;

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _BookManager.AdditionalDetails = richtxtAddtionalDetials.Text;

            ValidateValueBookImageAndBookStatus();

            if (_BookManager.Save())
            {

                using (frmDialogMessage message = new frmDialogMessage("تم التعديل بنجاح"))
                {
                    message.ShowDialog();
                    cbBookStatus.Enabled = false;
                }

                if (!string.IsNullOrEmpty(txtAuthorsNames.Text))
                {
                    Books_Authors_Manager book_author = new Books_Authors_Manager();
                    book_author.AuthorID = AuthorsManager.GetAuthorIDByName(txtAuthorsNames.Text);
                    book_author.BookID = _BookManager.BookID;

                    if (!book_author.Save())
                    {
                        using (frmDialogMessage message = new frmDialogMessage("التاكد من صحة بيانات المؤلف"))
                        {
                            message.ShowDialog();
                        }
                    }
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لم تنجح عملية\n التعديل هناك مشكلة"))
                {
                    message.ShowDialog();
                }
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {
            picImageBook.Image = null;
        }


        private void txtAuthorsNames_TextChanged(object sender, EventArgs e)
        {
            if (Authors != null && Authors.Count > 0)
                txtAuthorsNames.AutoCompleteCustomSource = AutoComplete;
        }
    }
}