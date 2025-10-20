using BooksManagement.BLL;
using System.Windows.Forms;

namespace BooksManagement.Desktop
{
    public partial class frmAddCategory : Form
    {
        public frmAddCategory()
        {
            InitializeComponent();
        }

        private bool _IsFieldEmpty() => (string.IsNullOrEmpty(txtCategoryName.Text));

        private void btnClose_Click(object sender, System.EventArgs e) => this.Close();

        private void btnSave_Click(object sender, System.EventArgs e)
        {
            if (!_IsFieldEmpty())
            {
                CategoriesManager category = new CategoriesManager();
                category.CategoryName = txtCategoryName.Text;

                if (category.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تمت الاضافة بنجاح"))
                    {
                        message.ShowDialog();
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("فشلت عملية الاضافة"))
                    {
                        message.ShowDialog();
                    }
                }
            }

            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لايمكن ترك الحقل فارغ"))
                {
                    message.ShowDialog();
                }
            }

            txtCategoryName.Text = "";
        }
    }
}