using BooksManagement.BLL;
using BooksManagement.Desktop.BookCopiesScreenManagement;
using Guna.UI2.WinForms;
using System;
using System.Data;
using System.Windows.Forms;

namespace BooksManagement.Desktop.BooksScreensManagement
{
    public partial class frmBooksManager : SampleView
    {
        static DataView BooksView;

        public frmBooksManager()
        {
            InitializeComponent();
        }

        private void LoadBooks()
        {
            BooksView = BooksManager.GetAllBooks().DefaultView;
            dgvBooks.DataSource = BooksView;
        }

        private void frmBooksManager_Load(object sender, EventArgs e)
        {
            dgvBooks.AutoGenerateColumns = false;
            lblHeaderText.Text = "اضافة كتاب";
            LoadBooks();

            if (BooksView.Count == 0)
                AddBookCopies.Visible = false;
        }

        private void Filtering()
        {
            BooksView.RowFilter = @"[العنوان] LIKE '%" + txtSearch.Text + "%' OR " +
                    "[ISBN] LIKE '%" + txtSearch.Text + "%' OR " +
                    "[صنف الكتاب] LIKE '%" + txtSearch.Text + "%'";
            dgvBooks.DataSource = BooksView;
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Filtering();
        }

        private void updateBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentCell != null)
            {
                long BookID = Convert.ToInt64(dgvBooks.CurrentRow.Cells["bookID"].Value);
                clsMain.BlurBackground(new frmUpdateBook(BookID));
                //frmUpdateBook updateBook = new frmUpdateBook(Convert.ToInt64(dgvBooks.CurrentRow.Cells[0].Value));
                //updateBook.ShowDialog();
                LoadBooks();
            }
        }

        private void deleteBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentCell != null)
            {
                if (BooksManager.IsExistsAndActiveBook((long)dgvBooks.CurrentRow.Cells[0].Value))
                {
                    if (MessageBox.Show("هل تريد حذف الكتاب بالفعل؟", "حذف كتاب", MessageBoxButtons.OKCancel,
                                    MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
                    {
                        if (BooksManager.Delete((long)dgvBooks.CurrentRow.Cells[0].Value))
                        {
                            using (frmDialogMessage message = new frmDialogMessage("تم الحذف بنجاح"))
                                message.ShowDialog();

                            LoadBooks();
                        }

                        else
                        {
                            using (frmDialogMessage message = new frmDialogMessage("فشلت عملية الحذف"))
                                message.ShowDialog();
                        }
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("لا يوجد كتاب لديه هذا المعرف"))
                        message.ShowDialog();
                }
            }
        }
        public new void btnAdd_Click(object sender, EventArgs e)
        {
            clsMain.BlurBackground(new frmAddBook());
            LoadBooks();
        }

        private void dgvBooks_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBooks.Columns[e.ColumnIndex].Name == "AddBookCopies")
            {
                if (e.RowIndex >= 0)
                {
                    long bookID = (long)dgvBooks.Rows[e.RowIndex].Cells["bookID"].Value;
                    frmAddBookCopy bookCopy = new frmAddBookCopy(bookID, true);
                    bookCopy.ShowDialog();
                }
            }

            else if (dgvBooks.Columns[e.ColumnIndex].Name == "BookDetails")
            {
                if (e.RowIndex >= 0)
                {
                    long bookID = (long)dgvBooks.Rows[e.RowIndex].Cells["bookID"].Value;
                    frmBookDetails bookDetails = new frmBookDetails(bookID);
                    bookDetails.ShowDialog();
                }
            }
        }
    }
}