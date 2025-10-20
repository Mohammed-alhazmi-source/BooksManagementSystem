using BooksManagement.BLL;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BooksManagement.Desktop.BookCopiesScreenManagement
{
    public partial class frmAddBookCopy : Form
    {
        BookCopiesManager bookCopy;

        // 293, 20 مكان زر الاغلاق بعد اضافة اول نسخة نرد الى هنا
        // 172, 20 موقع زر الحفظ اثناء الاضافة نرد الى مكانه بعد اضافة اول نسخة

        public frmAddBookCopy(long BookID, bool btnCloseEnabled = true)
        {
            InitializeComponent();

            txtBookID.Text = BookID.ToString();
            btnClose.Enabled = btnCloseEnabled;
        }

        private void frmAddBookCopy_Load(object sender, System.EventArgs e)
        {
            if(!btnClose.Enabled)
            {
                btnClose.Enabled = false;
                btnSave.Location = new Point(293, 20);
            }
        }

        private int BookCopiesCount()
        {
            if (startQuantityBookCopies.Value == 0 && endQuantityBookCopies.Value == 0)
                return 1;

            else if ((startQuantityBookCopies.Value > endQuantityBookCopies.Value) ||
                     (startQuantityBookCopies.Value < endQuantityBookCopies.Value))
                return Math.Abs((int)(startQuantityBookCopies.Value - endQuantityBookCopies.Value));

            else if (startQuantityBookCopies.Value == endQuantityBookCopies.Value)
                return (int)(endQuantityBookCopies.Value);

            return 1;
        }

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            bookCopy = new BookCopiesManager();
            bookCopy.BookID = Convert.ToInt64(txtBookID.Text);

            if(bookCopy.Save(BookCopiesCount()))
            {
                using (frmDialogMessage message = new frmDialogMessage("تمت اضافة النسخ بنجاح"))
                    message.ShowDialog();

                if (!btnClose.Enabled)
                    this.Close();
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("هناك مشكلة في اضافة النسخ"))
                    message.ShowDialog();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}