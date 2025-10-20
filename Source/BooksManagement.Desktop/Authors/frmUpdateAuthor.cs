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
    public partial class frmUpdateAuthor : Form
    {
        AuthorsManager authorsManager;

        public frmUpdateAuthor(long AuthorID)
        {
            InitializeComponent();

            authorsManager = AuthorsManager.FindByID(AuthorID);
        }

        private bool validate_Phone_Email()
        {
            mtxtPhone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
            string phone = mtxtPhone.Text;

            if (!string.IsNullOrEmpty(phone) && string.IsNullOrEmpty(txtEmail.Text))
                return true;

            else if (string.IsNullOrEmpty(phone) && !string.IsNullOrEmpty(txtEmail.Text))
                return true;

            else if (!string.IsNullOrEmpty(phone) && !string.IsNullOrEmpty(txtEmail.Text))
                return true;

            return false;
        }

        private void frmUpdateAuthor_Load(object sender, EventArgs e)
        {
            if (authorsManager != null)
            {
                txtAuthorId.Text = authorsManager.AuthorID.ToString();
                txtAuthorName.Text = authorsManager.AuthorName;
                mtxtPhone.Text = authorsManager.Phone;
                txtEmail.Text = authorsManager.Email;

                if (authorsManager.AuthorStatus)
                    cbAuthorStatus.Enabled = false;

                cbAuthorStatus.SelectedItem = (authorsManager.AuthorStatus ? "نشط" : "غير نشط");
            }

            else
            {
                using(frmDialogMessage message = new frmDialogMessage("هناك خطا اثناء \nجلب بيانات المؤلف"))
                {
                    message.ShowDialog();
                    this.Close();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (validate_Phone_Email())
            {
                authorsManager.AuthorName = txtAuthorName.Text;
                mtxtPhone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
                string phone = mtxtPhone.Text;
                authorsManager.Phone = phone;
                authorsManager.Email = txtEmail.Text;

                if (cbAuthorStatus.SelectedItem.ToString() == "نشط" && cbAuthorStatus.Enabled)
                    authorsManager.AuthorStatus = true;

                else if (cbAuthorStatus.SelectedItem.ToString() == "غير نشط" && cbAuthorStatus.Enabled)
                    authorsManager.AuthorStatus = false;

                if (authorsManager.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تم التعديل بنجاح"))
                    {
                        message.ShowDialog();
                        cbAuthorStatus.Enabled = false;
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("فشل عملية التعديل"))
                    {
                        message.ShowDialog();
                    }
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لايمكن ترك حقل \nالهاتف او الايميل فارغ"))
                {
                    message.ShowDialog();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void txtAuthorName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtAuthorName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtAuthorName, "Doesn't Empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtAuthorName, "");
            }
        }
    }
}
