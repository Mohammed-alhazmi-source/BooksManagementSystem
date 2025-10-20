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

namespace BooksManagement.Desktop.Borrowing
{
    public partial class frmUpdateBorrow : Form
    {
        private BorrowingManager borrow;
        private long BorrowID   {  get; set; }
        private string UserName { get ; set; }
        private string BookName { get; set; }
        private long BookCopyID { get; set; }
        private DateTime BorrowingDate { get; set; }
        private DateTime DueDate { get; set; }

        public frmUpdateBorrow(long BorrowID, long BookCopyID , string BookName, string UserName, 
                               DateTime BorrowingDate, DateTime DueDate)
        {
            InitializeComponent();

            this.BorrowID = BorrowID;
            this.BookCopyID = BookCopyID;
            this.BookName = BookName;
            this.UserName = UserName;
            this.BorrowingDate = BorrowingDate;
            this.DueDate = DueDate;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void frmUpdateBorrow_Load(object sender, EventArgs e)
        {
            txtBorrowID.Text = BorrowID.ToString();
            txtUserName.Text = UserName;
            txtBookName.Text = BookName;
            txtBookCopyID.Text = BookCopyID.ToString();
            borrowingDate.Value = BorrowingDate;
            dueDate.Value = DueDate;
        }

        private DateTime IsActualReturnDateGraterThanOrEqualDueDate()
        {
            return (actualReturnDate.Value >= dueDate.Value ? actualReturnDate.Value : dueDate.Value);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            borrow = BorrowingManager.FindByID(this.BorrowID);

            if(borrow != null)
            {
                borrow.ActualReturnDate = IsActualReturnDateGraterThanOrEqualDueDate();
                borrow.BorrowStatus = false;

                if(borrow.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تم التعديل بنجاح"))
                        message.ShowDialog();

                    BookCopiesManager bookCopy = BookCopiesManager.FindByID(BookCopyID);

                    if(bookCopy != null)
                    {
                        bookCopy.BookCopyStatus = false;

                        if(!bookCopy.Save())
                        {
                            using (frmDialogMessage message = new frmDialogMessage("هناك خطا في عدم \nتحديث حالة النسخة"))
                                message.ShowDialog();
                        }
                    }
                    else
                    {
                        using (frmDialogMessage message = new frmDialogMessage("هناك خطا معرف النسخة مفقود"))
                            message.ShowDialog();
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("فشل عملية التعديل"))
                        message.ShowDialog();
                }
            }
        }
    }
}