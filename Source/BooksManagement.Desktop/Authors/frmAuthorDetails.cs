using BooksManagement.BLL;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BooksManagement.Desktop.AuthorsScreensManagement
{
    public partial class frmAuthorDetails : Form
    {
        AuthorsManager author;

        public frmAuthorDetails(long AuthorID)
        {
            InitializeComponent();
            author = AuthorsManager.FindByID(AuthorID);
        }

        private void frmAuthorDetails_Load(object sender, EventArgs e)
        {
            if(author != null)
            {
                txtAuthorId.Text = author.AuthorID.ToString();
                txtAuthorName.Text = author.AuthorName;
                txtPhone.Text = author.Phone;
                txtEmail.Text = author.Email;
                txtAuthorStatus.Text = (author.AuthorStatus ? "نشط" : "غير نشط");

                List<string> BooksNamesForAuthor = AuthorsManager.GetBooksNamesForAuthor(txtAuthorName.Text);

                if(BooksNamesForAuthor.Count > 0 )
                {
                    string BooksNames = string.Empty;
                    foreach (string BookName in BooksNamesForAuthor)
                    {
                        BooksNames += BookName + ",";
                    }
                    BooksNames = BooksNames.Trim(',');
                    rtxtBooksNames.Text = BooksNames;
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("هناك خطا في جلب بيانات المؤلف"))
                    message.ShowDialog();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}