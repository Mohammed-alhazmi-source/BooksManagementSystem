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

namespace BooksManagement.Desktop.AuthorsScreensManagement
{
    public partial class frmAuthorsManager : SampleView
    {
        DataView _AuthorsView;

        public frmAuthorsManager()
        {
            InitializeComponent();
        }

        private void _LoadAuthors()
        {
            _AuthorsView = AuthorsManager.GetAllAuthors().DefaultView;
            dgvAuthors.DataSource = _AuthorsView;
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            clsMain.BlurBackground(new frmAddAuthor());
            _LoadAuthors();
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _AuthorsView.RowFilter = @"[اسم المؤلف] LIKE '%" + txtSearch.Text + "%' OR" +
                                      "[رقم الهاتف] LIKE '%" + txtSearch.Text + "%' OR" +
                                      "[البريد الالكتروني] LIKE '%" + txtSearch.Text + "%'";

            dgvAuthors.DataSource = _AuthorsView;
        }

        private void frmAuthorsManager_Load(object sender, EventArgs e)
        {
            _LoadAuthors();
        }

        private void deleteAuthor_Click(object sender, EventArgs e)
        {
            if (dgvAuthors.CurrentCell != null)
            {
                if (AuthorsManager.IsExistsAndActiveAuthor((long)dgvAuthors.CurrentRow.Cells[0].Value))
                {
                    if (MessageBox.Show("هل تريد حذف المؤلف بالفعل؟", "حذف مؤلف", MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
                    {
                        if (AuthorsManager.Delete((long)dgvAuthors.CurrentRow.Cells[0].Value))
                        {
                            using (frmDialogMessage message = new frmDialogMessage("تم الحذف بنجاح"))
                                message.ShowDialog();

                            _LoadAuthors();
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
                    using (frmDialogMessage message = new frmDialogMessage("لا يوجد مؤلف لديه\n هذا المعرف هناك مشكلة"))
                        message.ShowDialog();
                }
            }
        }

        private void updateAuthor_Click(object sender, EventArgs e)
        {
            clsMain.BlurBackground(new frmUpdateAuthor(Convert.ToInt64(dgvAuthors.CurrentRow.Cells["authorID"].Value)));
            //frmUpdateAuthor updateAuthor = new frmUpdateAuthor((long)dgvAuthors.CurrentRow.Cells[0].Value);
            //updateAuthor.ShowDialog();
            _LoadAuthors();
        }

        private void dgvAuthors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dgvAuthors.CurrentCell != null)
            {
                if (dgvAuthors.Columns[e.ColumnIndex].Name == "AuthorBooks")
                {
                    if (e.RowIndex >= 0)
                    {
                        long AuthorID = Convert.ToInt64(dgvAuthors.CurrentRow.Cells["authorID"].Value);
                        frmAuthorDetails authorDetails = new frmAuthorDetails(AuthorID);
                        authorDetails.ShowDialog();
                    }
                }
            }
        }
    }
}