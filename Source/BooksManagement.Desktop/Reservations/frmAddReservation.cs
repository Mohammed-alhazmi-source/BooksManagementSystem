using BooksManagement.BLL;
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

namespace BooksManagement.Desktop.Borrowing
{
    public partial class frmAddReservation : Form
    {
        List<string> usersNames;
        List<string> booksNames;
        string CurrentBook = "";

        AutoCompleteStringCollection autoCompleteUsersNames = new AutoCompleteStringCollection();
        AutoCompleteStringCollection autoCompleteBooksNames = new AutoCompleteStringCollection();

        private void LoadData()
        {
            usersNames = UsersManager.GetUsersNames();
            autoCompleteUsersNames.AddRange(usersNames.ToArray());

            booksNames = BooksManager.GetBooksNames();
            autoCompleteBooksNames.AddRange(booksNames.ToArray());
        }

        public frmAddReservation()
        {
            //LoadData();
            InitializeComponent();
        }

        private bool IsFieldsFill()
        {
            if (string.IsNullOrEmpty(txtBookName.Text) || string.IsNullOrEmpty(txtUserName.Text) ||
                cbBookCopies.Items.Count == 0)
                return false;

            return true;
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

        private void Reset()
        {
            txtUserName.Text = "";
            txtBookName.Text = "";
            cbBookCopies.Items.Clear();
            txtUserName.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
        private void frmAddBorrow_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            if (autoCompleteUsersNames != null && autoCompleteUsersNames.Count > 0)
            {
                txtUserName.AutoCompleteCustomSource = autoCompleteUsersNames;
            }
        }

        private void txtBookName_TextChanged(object sender, EventArgs e)
        {
            if (autoCompleteBooksNames != null && autoCompleteBooksNames.Count > 0)
            {
                txtBookName.AutoCompleteCustomSource = autoCompleteBooksNames;
            }
        }

        private void cbBookCopies_MouseDown(object sender, MouseEventArgs e)
        {
            if(!string.IsNullOrEmpty(txtBookName.Text))
            {
                BooksManager book = BooksManager.FindByTitle(txtBookName.Text);
                List<long> bookCopies = null;

                if (book != null)
                {
                    bookCopies = BookCopiesManager.GetAllCopiesActiveForBook(book.BookID);

                    if (bookCopies.Count != 0)
                    {
                        if (CurrentBook != txtBookName.Text && CurrentBook != "")
                            cbBookCopies.Items.Clear();

                        if (cbBookCopies.Items.Count == 0)
                        {
                            CurrentBook = txtBookName.Text;
                            foreach (long CopyID in bookCopies)
                            {
                                cbBookCopies.Items.Add(CopyID);
                            }
                            cbBookCopies.SelectedIndex = 0;
                        }
                    }

                    else
                    {
                        if (!(cbBookCopies.Items.Count == 0))
                            cbBookCopies.Items.Clear();
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(IsFieldsFill())
            {
                if(cbBookCopies.Items.Count != 0)
                {
                    long userID = UsersManager.FindByName(txtUserName.Text).UserID;
                    ReservationsManager reservation = new ReservationsManager();
                    reservation.FK_UserID = userID;
                    reservation.FK_BookCopyID = (long)cbBookCopies.SelectedItem;
                    reservation.ReservationDate = reservationDate.Value;                   

                    if(reservation.Save())
                    {
                        using (frmDialogMessage message = new frmDialogMessage("تمت الاضافة بنجاح"))
                            message.ShowDialog();                       

                        Reset();
                    }
                    else
                    {
                        using (frmDialogMessage message = new frmDialogMessage("فشل في عملية الاضافة"))
                            message.ShowDialog();

                        Reset();
                    }
                }
            }

            else
            {
                using (frmDialogMessage message = new frmDialogMessage("هناك حقول فارغة او\n لايوجد نسخة للكتاب"))
                    message.ShowDialog();
            }
        }

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            //FiledValidating(sender, e);
        }

        private void txtBookName_Validating(object sender, CancelEventArgs e)
        {
            //FiledValidating(sender, e);
        }
    }
}