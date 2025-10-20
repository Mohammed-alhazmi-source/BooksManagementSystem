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

namespace BooksManagement.Desktop.Reports
{
    public partial class frmReportsManager : Form
    {
        public frmReportsManager()
        {
            InitializeComponent();
        }

        private void btnBooksCopiesFreeSpace_Click(object sender, EventArgs e)
        {
            DataView BooksCopiesFreeSpaceView = BookCopiesManager.GetBooksCopiesFreeSpace().DefaultView;
            dgvReports.DataSource = BooksCopiesFreeSpaceView;
        }

        private void btnBooksCopiesBorrowed_Click(object sender, EventArgs e)
        {
            DataView BooksCopiesBorrowed = BookCopiesManager.GetBooksCopiesBorrowed().DefaultView;
            dgvReports.DataSource = BooksCopiesBorrowed;
        }

        private void btnBooksCopiesTheLate_Click(object sender, EventArgs e)
        {
            DataView BooksCopiesTheLate = BookCopiesManager.GetBooksCopiesTheLate().DefaultView;
            dgvReports.DataSource = BooksCopiesTheLate;
        }

        private void btnBookCopyMaxReservation_Click(object sender, EventArgs e)
        {
            DataView BookCopyMaxReservation = BookCopiesManager.GetBookCopyMaxReservation().DefaultView;
            dgvReports.DataSource = BookCopyMaxReservation;
        }
        
        private void btnBookCopyMinReservation_Click(object sender, EventArgs e)
        {
            DataView BookCopyMinReservation = BookCopiesManager.GetBookCopyMinReservation().DefaultView;
            dgvReports.DataSource = BookCopyMinReservation;
        }

        private void btnBookCopiesMax_Click(object sender, EventArgs e)
        {
            DataView BookCopiesMax = BookCopiesManager.GetBookCopiesMax().DefaultView;
            dgvReports.DataSource = BookCopiesMax;
        }

        private void btnBookCopiesMin_Click(object sender, EventArgs e)
        {
            DataView BookCopiesMin = BookCopiesManager.GetBookCopiesMin().DefaultView;
            dgvReports.DataSource = BookCopiesMin;
        }

        private void btnAuthorsTheBooksMax_Click(object sender, EventArgs e)
        {
            DataView AuthorsTheBooksMax = AuthorsManager.GetAuthorsTheBooksMax().DefaultView;
            dgvReports.DataSource = AuthorsTheBooksMax;
        }

        private void btnAuthorsTheBooksMin_Click(object sender, EventArgs e)
        {
            DataView AuthorsTheBooksMin = AuthorsManager.GetAuthorsTheBooksMin().DefaultView;
            dgvReports.DataSource = AuthorsTheBooksMin;
        }

        private void btnLoginsToSystem_Click(object sender, EventArgs e)
        {
            DataView LoginsView = LoginsManager.GetAllLogins().DefaultView;
            dgvReports.DataSource = LoginsView;
        }
    }
}