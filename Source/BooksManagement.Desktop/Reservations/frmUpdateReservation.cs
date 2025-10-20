using BooksManagement.BLL;
using System;
using System.Windows.Forms;

namespace BooksManagement.Desktop.Borrowing
{
    public partial class frmUpdateReservation : Form
    {
        private long ReservationID;
        private string BookName;
        private string UserName;
        private long BookCopyID;
        private DateTime ReservationDate;

        public frmUpdateReservation(long ReservationID, string BookName, string UserName, 
                                    long BookCopyID, DateTime ReservationDate)
        {
            InitializeComponent();
            this.ReservationID = ReservationID;
            this.BookName = BookName;
            this.UserName = UserName;
            this.BookCopyID = BookCopyID;
            this.ReservationDate = ReservationDate;
        }
       
        private void LoadData()
        {
            txtReservationID.Text = this.ReservationID.ToString();
            txtUserName.Text = this.UserName;
            txtBookName.Text = this.BookName;
            txtBookCopyID.Text = this.BookCopyID.ToString();
            reservationDate.Value = this.ReservationDate;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
        private void frmAddBorrow_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ReservationsManager reservation = ReservationsManager.FindByID(this.ReservationID);
            if (reservation != null)
            {
                reservation.ReservationStatus = true;
                reservation.RecordStatus = false;

                if (reservation.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تم التعديل بنجاح"))
                        message.ShowDialog();
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("فشل في عملية التعديل"))
                        message.ShowDialog();
                }
            }        
        }    
    }
}