using BooksManagement.BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BooksManagement.Desktop.UsersScreensManagement
{
    public partial class frmAddUser : Form
    {
        public frmAddUser()
        {
            InitializeComponent();
        }

        private bool Validate_Phone_Email()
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

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            //if(string.IsNullOrEmpty(txtUserName.Text))
            //{
            //    e.Cancel = true;
            //    errorProvider1.SetError(txtUserName, "Doesn't Empty");
            //}
            //else
            //{
            //    e.Cancel = false;
            //    errorProvider1.SetError(txtUserName, "");
            //}
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void btnSave_Click(object sender, EventArgs e)
        {       
            if (Validate_Phone_Email())
            {
                UsersManager user = new UsersManager();

                user.UserName = txtUserName.Text;
                mtxtPhone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
                string phone = mtxtPhone.Text;
                user.Phone = phone;
                user.Email = txtEmail.Text;

                if (user.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تمت الاضافة بنجاح"))
                        message.ShowDialog();

                    txtUserName.Clear();
                    txtEmail.Clear();
                    mtxtPhone.Clear();
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("فشلت عملية الاضافة"))
                        message.ShowDialog();
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لايمكن ترك حقل \nالهاتف او الايميل فارغ"))
                    message.ShowDialog();
            }
        }
    }
}