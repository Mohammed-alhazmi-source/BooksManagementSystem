using BooksManagement.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BooksManagement.Desktop.BooksScreensManagement
{
    public partial class frmBookDetails : Form
    {
        BooksManager book;

        public frmBookDetails(long BookID)
        {
            book = BooksManager.FindByID(BookID);
            InitializeComponent();
        }

        private void frmBookDetails_Load(object sender, EventArgs e)
        {
            if(book != null)
            {
                txtBookID.Text = book.BookID.ToString();
                txtTitle.Text = book.Title;
                txtISBN.Text = book.ISBN;
                txtBookCategory.Text = CategoriesManager.FindByID(book.CategoryID).CategoryName;
                txtdatePublisherBook.Text = book.Publisher.ToString("dd/MM/yyyy:hh:mm:ss");
                richtxtAddtionalDetials.Text = book.AdditionalDetails;
                picImageBook.ImageLocation = (!string.IsNullOrEmpty(book.BookImagePath) ? book.BookImagePath : "");

                List<string> bookAuthorsNames = BooksManager.GetBookAuthorsNames(txtTitle.Text);

                if(bookAuthorsNames.Count > 0)
                {
                    string AuthorsNames = "";
                    foreach (string AuthorName in bookAuthorsNames)
                    {
                        AuthorsNames += AuthorName + ",";
                    }
                    AuthorsNames = AuthorsNames.Trim(',');
                    rtxtAuthorsNames.Text = AuthorsNames;
                }
                else
                {
                    rtxtAuthorsNames.Text = "لايوجد لهذا الكتاب اي مؤلف";
                }
            }

            else
            {
                using (frmDialogMessage message = new frmDialogMessage("هناك مشكلة في جلب بيانات الكتاب"))
                    message.ShowDialog();

                this.Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}