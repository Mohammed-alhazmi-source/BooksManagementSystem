using BooksManagement.BLL;
using BooksManagement.Desktop.Borrowing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BooksManagement.Desktop.Reservations
{
    public partial class frmReservationsManager : SampleView
    {
        DataView ReservationsView;

        public frmReservationsManager()
        {
            InitializeComponent();
        }
        private void LoadReservations()
        {
            ReservationsView = ReservationsManager.GetAllReservations().DefaultView;
            dgvReservations.DataSource = ReservationsView;
        }

        private void frmReservationsManager_Load(object sender, EventArgs e)
        {
            LoadReservations();
        }

        private void FilteringData()
        {
            ReservationsView.RowFilter = @"UserName LIKE '%" + txtSearch.Text + "%' OR " +
                                          "Title LIKE '%" + txtSearch.Text + "%' OR " +
                                          "ReservationStatus LIKE '%" + txtSearch.Text + "%' OR " +
                                          "RecordStatus LIKE '%" + txtSearch.Text + "%'";

            dgvReservations.DataSource = ReservationsView;
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilteringData();
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            clsMain.BlurBackground(new frmAddReservation());
            //addReservation.ShowDialog();
            LoadReservations();
        }

        private void updateReservation_Click(object sender, EventArgs e)
        {
            if(dgvReservations.CurrentCell != null)
            {
                if ((string)dgvReservations.CurrentRow.Cells["RecordStatus"].Value != "غير نشط")
                {
                    clsMain.BlurBackground(new frmUpdateReservation
                                            (
                                                (long)dgvReservations.CurrentRow.Cells["ReservationID"].Value,
                                                (string)dgvReservations.CurrentRow.Cells["UserName"].Value,
                                                (string)dgvReservations.CurrentRow.Cells["BookName"].Value,
                                                (long)dgvReservations.CurrentRow.Cells["BookCopyID"].Value,
                                                (DateTime)dgvReservations.CurrentRow.Cells["ReservationDate"].Value
                                            ));

                    //updateReservation.ShowDialog();
                    LoadReservations();
                }
            }    
        }
    }
}