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
    public partial class frmAddAuthor : Form
    {
        public frmAddAuthor()
        {
            InitializeComponent();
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

        private void txtAuthorName_Validating(object sender, CancelEventArgs e)
        {
            //if (string.IsNullOrEmpty(txtAuthorName.Text))
            //{
            //    e.Cancel = true;
            //    errorProvider1.SetError(txtAuthorName, "Doesn't Empty");
            //}
            //else
            //{
            //    e.Cancel = false;
            //    errorProvider1.SetError(txtAuthorName, "");
            //}
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (validate_Phone_Email())
            {
                AuthorsManager author = new AuthorsManager();
                author.AuthorName = txtAuthorName.Text;
                mtxtPhone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
                string phone = mtxtPhone.Text;
                author.Phone = phone;
                author.Email = txtEmail.Text;

                if (author.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تمت الاضافة بنجاح"))
                    {
                        message.ShowDialog();

                        txtAuthorName.Text = "";
                        mtxtPhone.Text = "";
                        txtEmail.Text = "";
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("لم يتم اضافة بيانات المؤلف"))
                    {
                        message.ShowDialog();
                    }
                }
            }

            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لايمكن ترك حقل \nالهاتف او الايميل فارغ "))
                {
                    message.ShowDialog();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmAddAuthor_Load(object sender, EventArgs e)
        {

        }
    }
}
