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

namespace BooksManagement.Desktop.UsersScreensManagement
{
    public partial class frmUpdateUser : Form
    {
        UsersManager _User;

        public frmUpdateUser(long UserID)
        {
            InitializeComponent();

            _User = UsersManager.FindByID(UserID);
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
            if (string.IsNullOrEmpty(txtUserName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtUserName, "Doesn't Empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtUserName, "");
            }
        }

        private void frmUpdateUser_Load(object sender, EventArgs e)
        {
            if(_User != null)
            {
                txtUserID.Text = _User.UserID.ToString();
                txtUserName.Text = _User.UserName;
                mtxtPhone.Text = _User.Phone;
                txtEmail.Text = _User.Email;

                if (_User.UserStatus)
                    cbUserStatus.Enabled = false;

                cbUserStatus.SelectedItem = (_User.UserStatus ? "نشط" : "غير نشط");
            }
            else
            {
                using(frmDialogMessage message = new frmDialogMessage("هناك مشكلة في \nجلب بيانات المستخدم"))
                {
                    message.ShowDialog();
                    this.Close();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(Validate_Phone_Email())
            {
                _User.UserName = txtUserName.Text;
                mtxtPhone.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals;
                string phone = mtxtPhone.Text;
                _User.Phone = phone;
                _User.Email = txtEmail.Text;

                if (cbUserStatus.SelectedItem.ToString() == "نشط" && cbUserStatus.Enabled)
                    _User.UserStatus = true;

                else if (cbUserStatus.SelectedItem.ToString() == "غير نشط" && cbUserStatus.Enabled)
                    _User.UserStatus = false;

                if(_User.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تم التعديل بنجاح"))
                        message.ShowDialog();

                    cbUserStatus.Enabled = false;
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("لم يتم التعديل هناك مشكلة"))
                        message.ShowDialog();
                }
            }

            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لا يمكن ترك حقل\n الهاتف او الايميل فارغ"))
                    message.ShowDialog();
            }
        }
    }
}