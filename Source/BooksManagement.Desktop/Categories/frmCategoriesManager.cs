using System;
using BooksManagement.BLL;
using System.Windows.Forms;
using BooksManagement.Desktop.CategoriesManagement;
using System.Data;

namespace BooksManagement.Desktop
{
    public partial class frmCategoriesManager : SampleView
    {
        static DataView viewCategories;

        public frmCategoriesManager()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            viewCategories = CategoriesManager.GetAllCategories().DefaultView;

            if (viewCategories.Count > 0)
                dgvCategories.DataSource = viewCategories;
        }
        
        private void frmCategoriesManager_Load(object sender, EventArgs e)
        {
            lblHeaderText.Text = "إضافة صنف";
            LoadData();
        }

        private void Filtering()
        {
            viewCategories.RowFilter = "[اسم الصنف] LIKE '%" + txtSearch.Text + "%'";
            dgvCategories.DataSource = viewCategories;
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Filtering();
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            clsMain.BlurBackground(new frmAddCategory());
            LoadData();
        }
     
        private void DeleteCategory_Click(object sender, EventArgs e)
        {
            if(dgvCategories.CurrentCell != null)
            {
                if (CategoriesManager.IsExistsAndActiveCategory((int)dgvCategories.CurrentRow.Cells[0].Value))
                {
                    if (MessageBox.Show("هل تريد حذف الصنف بالفعل؟", "حذف صنف", MessageBoxButtons.OKCancel,
                        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
                    {
                        if (CategoriesManager.Delete((int)dgvCategories.CurrentRow.Cells[0].Value))
                        {
                            using (frmDialogMessage message = new frmDialogMessage("تم حذف الصنف بنجاح"))
                            {
                                message.ShowDialog();
                                LoadData();
                            }
                        }

                        else
                        {
                            using (frmDialogMessage message = new frmDialogMessage("فشلت عملية الحذف"))
                            {
                                message.ShowDialog();
                            }
                        }
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("ليس هناك منتج يملك هذا الرقم"))
                    {
                        message.ShowDialog();
                    }
                }
            }
        }

        private void UpdateCategory_Click(object sender, EventArgs e)
        {
            if(dgvCategories.CurrentCell != null)
            {
                clsMain.BlurBackground(new frmUpdateCategory((int)dgvCategories.CurrentRow.Cells[0].Value));
                LoadData();
            }
        }
    }
}