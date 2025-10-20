using BooksManagement.BLL;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BooksManagement.Desktop.CategoriesManagement
{
    public partial class frmUpdateCategory : Form
    {
        CategoriesManager _CategoryManager;

        public frmUpdateCategory(int categoryID)
        {
            InitializeComponent();

            _CategoryManager = CategoriesManager.FindByID(categoryID);            
        }

        private void frmUpdateCategory_Load(object sender, EventArgs e)
        {
            if(_CategoryManager != null)
            {
                txtCategoryID.Text = _CategoryManager.CategoryID.ToString();
                txtCategoryName.Text = _CategoryManager.CategoryName;

                if (_CategoryManager.CategoryStatus == true)
                    cbCategoryStatus.Enabled = false;

                cbCategoryStatus.SelectedItem = (_CategoryManager.CategoryStatus ? "نشط" : "غير نشط");
            }

            else
            {
                using(frmDialogMessage message = new frmDialogMessage("هناك خطا في\n جلب بيانات الصنف"))
                {
                    message.ShowDialog();
                    this.Close();
                }
            }
        }

        private void txtCategoryName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtCategoryName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtCategoryName, "The Filed Doesn't Empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtCategoryName, "");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_CategoryManager != null)
            {
                _CategoryManager.CategoryName = txtCategoryName.Text;

                if (cbCategoryStatus.SelectedItem.ToString() == "نشط" && cbCategoryStatus.Enabled)
                    _CategoryManager.CategoryStatus = true;

                else if (cbCategoryStatus.SelectedItem.ToString() == "غير نشط" && cbCategoryStatus.Enabled)
                    _CategoryManager.CategoryStatus = false;

                if (_CategoryManager.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تم التعديل بنجاح"))
                    {
                        message.ShowDialog();
                        cbCategoryStatus.Enabled = false;
                    }
                }

                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("لم يتم التعديل لان هناك \nصنف اخر بنفس الاسم"))
                    {
                        message.ShowDialog();
                    }
                }
            }
        }
    }
}