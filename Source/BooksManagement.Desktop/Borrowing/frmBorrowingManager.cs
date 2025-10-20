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
    public partial class frmBorrowingManager : SampleView
    {
        DataView BorrowingView;

        public frmBorrowingManager()
        {
            InitializeComponent();
        }

        private void LoadBorrowingData()
        {
            BorrowingView = BorrowingManager.GetAllBorrowing().DefaultView;
            dgvBorrowing.DataSource = BorrowingView;
        }

        private void frmBorrowingManager_Load(object sender, EventArgs e)
        {
            LoadBorrowingData();
        }

        private void FilteringData()
        {
            BorrowingView.RowFilter = @"UserName LIKE '%" + txtSearch.Text + "%' OR " +
                           "Title LIKE '%" + txtSearch.Text + "%' OR " +
                           "BorrowStatus LIKE '%" + txtSearch.Text + "%'";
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
                frm.PerformLayout();
                frm.PerformAutoScale();
                frmAddBorrow addBorrow = new frmAddBorrow();
                addBorrow.Owner = frm;
                addBorrow.ShowDialog(frm);
                addBorrow.PerformLayout();
                addBorrow.PerformAutoScale();
                frm.Dispose();
            }
            LoadBorrowingData();
        }

        private void updateborrow_Click(object sender, EventArgs e)
        {
            if(dgvBorrowing.CurrentCell != null)
            {
                if ((string)dgvBorrowing.CurrentRow.Cells["borrowStatus"].Value != "غير نشط")
                {
                    Form frm = clsMain.FormBackground();

                    if(frm != null)
                    {
                        frm.Show();
                        frm.PerformLayout();
                        frm.PerformAutoScale();

                        frmUpdateBorrow updateBorrow = new frmUpdateBorrow
                                                      (
                                                       (long)dgvBorrowing.CurrentRow.Cells["borrowID"].Value,
                                                       (long)dgvBorrowing.CurrentRow.Cells["bookCopy"].Value,
                                                       (string)dgvBorrowing.CurrentRow.Cells["bookName"].Value,
                                                       (string)dgvBorrowing.CurrentRow.Cells["user"].Value,
                                                       (DateTime)dgvBorrowing.CurrentRow.Cells["borrowingDate"].Value,
                                                       (DateTime)dgvBorrowing.CurrentRow.Cells["dueDate"].Value
                                                      );

                        updateBorrow.Owner = frm;
                        updateBorrow.ShowDialog(frm);
                        updateBorrow.PerformAutoScale();
                        updateBorrow.PerformLayout();
                        frm.Dispose();
                    }
                    //clsMain.BlurBackground(new frmUpdateBorrow
                    //                                  (
                    //                                   (long)dgvBorrowing.CurrentRow.Cells["borrowID"].Value,
                    //                                   (long)dgvBorrowing.CurrentRow.Cells["bookCopy"].Value,
                    //                                   (string)dgvBorrowing.CurrentRow.Cells["bookName"].Value,
                    //                                   (string)dgvBorrowing.CurrentRow.Cells["user"].Value,
                    //                                   (DateTime)dgvBorrowing.CurrentRow.Cells["borrowingDate"].Value,
                    //                                   (DateTime)dgvBorrowing.CurrentRow.Cells["dueDate"].Value
                    //                                  ));

                    //updateBorrow.ShowDialog();
                    LoadBorrowingData();
                }
            }
        }
    }
}