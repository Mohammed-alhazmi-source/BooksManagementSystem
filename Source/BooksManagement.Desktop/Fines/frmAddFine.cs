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
    public partial class frmAddFine : Form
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

        public frmAddFine()
        {
            //LoadData();
            InitializeComponent();
        }

        private bool IsFieldsFill()
        {
            if (!string.IsNullOrEmpty(txtUserName.Text) || !string.IsNullOrEmpty(txtBookName.Text) ||
                !string.IsNullOrEmpty(cbBookCopies.Text))
                return false;

            return true;
        }

        private void FiledValidating(object sender, CancelEventArgs e)
        {
            Guna2TextBox txt = (Guna2TextBox)sender;

            if (string.IsNullOrEmpty(txt.Text))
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
            txtBorrowID.Text = "";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Dispose();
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

        private void ResetControls()
        {
            txtUserName.Clear();
            txtBookName.Clear();
            txtBorrowID.Clear();
            txtFineAmount.Clear();            
            cbBookCopies.Items.Clear();
            cbBookCopies.SelectedItem = null;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!IsFieldsFill())
            {
                if(!string.IsNullOrEmpty(txtBorrowID.Text))
                {
                    FinesManager fine = new FinesManager();
                    fine.BorrowID = Convert.ToInt64(txtBorrowID.Text);
                    fine.UserID = Convert.ToInt64(UsersManager.GetUserIDByUserName(txtUserName.Text));
                    fine.FineAmount = Convert.ToDecimal(txtFineAmount.Text);

                    if (fine.Save())
                    {
                        using (frmDialogMessage message = new frmDialogMessage("تم الدفع بنجاح"))
                            message.ShowDialog();

                        cbBookCopies.Items.Clear();
                        cbBookCopies.Text = string.Empty;
                        //ResetControls();
                        //btnSave.Enabled = false;
                    }
                    else
                    {
                        using (frmDialogMessage message = new frmDialogMessage("هناك مشكلة في اضافة بيانات الغرامة"))
                            message.ShowDialog();
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("ليس هناك اي استعارة للمستخدم هذا على نسخ الكتاب هذا ان يدفع غرامة \nاما لم يتم ارجاع النسخة او تم ارجاع النسخة ولم يتاخر في الارجاع"))
                        message.ShowDialog();
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لايمكن ترك الحقول فارغة"))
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

        private void cbBookCopies_MouseDown(object sender, MouseEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtBookName.Text))
            {
                BooksManager book = BooksManager.FindByTitle(txtBookName.Text);
                long UserID;
                List<long> bookCopies = null;

                if (book != null)
                {
                    UserID = UsersManager.GetUserIDByUserName(txtUserName.Text);
                    bookCopies = BorrowingManager.GetAllBookCopiesBorrowedForUser(UserID, book.BookID);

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

        private void AssignmentBorrowIDFor_txtBorrowID()
        {
            long UserID = UsersManager.FindByName(txtUserName.Text).UserID;
            long BookID = BooksManager.FindByTitle(txtBookName.Text).BookID;
            long BookCopyID = Convert.ToInt64(cbBookCopies.SelectedItem);
            txtBorrowID.Text = BorrowingManager.GetBorrowIDForUser(UserID, BookID, BookCopyID).ToString();
        }

        private void AssignmentFineAmountFor_txtFineAmount()
        {
            BorrowingManager borrow = BorrowingManager.FindByID(Convert.ToInt64(txtBorrowID.Text));

            if (borrow != null)
            {
                DateTime? ActualReturnDate = borrow.ActualReturnDate;

                if (ActualReturnDate != null)
                {
                    DateTime DueDate = borrow.DueDate;

                    int DaysDifferentTowDateTime = Math.Abs(ActualReturnDate.Value.DayOfYear - DueDate.DayOfYear);

                    decimal FineAmount = (SettingsManager.GetDefaultPricePreDay() * DaysDifferentTowDateTime);

                    txtFineAmount.Text = FineAmount.ToString();
                }
            }
        }

        private void cbBookCopies_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtUserName.Text) && !string.IsNullOrEmpty(txtBookName.Text) &&
                !string.IsNullOrEmpty(cbBookCopies.Text))
            {
                AssignmentBorrowIDFor_txtBorrowID();

                if (!string.IsNullOrEmpty(txtBorrowID.Text))
                {
                    AssignmentFineAmountFor_txtFineAmount();
                }
            }
        }
    }
}