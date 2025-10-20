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

namespace BooksManagement.Desktop.Fines
{
    public partial class frmFinesManager : SampleView
    {
        DataView FinesView;
       
        public frmFinesManager()
        {            
            InitializeComponent();
        }

        private void LoadFines()
        {
            FinesView = FinesManager.GetAllFines().DefaultView;
            dgvFines.DataSource = FinesView;
        }

        private void frmFinesManager_Load(object sender, EventArgs e)
        {
            LoadFines();
        }

        private void FilteringData()
        {
            FinesView.RowFilter = @"UserName LIKE '%"+txtSearch.Text+"%' OR " +
                                   "Title LIKE '%"+txtSearch.Text+"%'";
            dgvFines.DataSource = FinesView;
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilteringData();
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            Form frm = clsMain.FormBackground();

            if(frm != null)
            {
                frm.Show();

                frmAddFine addFine = new frmAddFine();
                addFine.Owner = frm;
                addFine.ShowDialog(frm);
                addFine.PerformAutoScale();
                addFine.PerformLayout();
                frm.Dispose();
            }
            LoadFines();
        }
    }
}