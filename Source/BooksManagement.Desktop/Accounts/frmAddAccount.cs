using BooksManagement.BLL;
using Guna.UI2.WinForms;
using System;
using System.Windows.Forms;

namespace BooksManagement.Desktop.Accounts
{
    public partial class frmAddAccount : Form
    {
        short Permissions = 0;

        public frmAddAccount()
        {
            InitializeComponent();
        }

        private void CheckedChanged(object sender)
        {
            Guna2CheckBox ckb = (Guna2CheckBox)sender;

            if (ckb.Checked)
                Permissions += Convert.ToInt16(ckb.Tag);
            else
                Permissions -= Convert.ToInt16(ckb.Tag);
        }

        private bool IsFieldsFill()
        {
            if (!string.IsNullOrEmpty(txtUserName.Text) && !string.IsNullOrEmpty(txtPassword.Text))
                return true;

            return false;
        }

        private void ckbCategories_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbBooks_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbAuthors_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbUsers_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbBorrowing_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbReservations_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbFines_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbUsersSystem_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbReports_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void ckbDefaultSettings_CheckedChanged(object sender, EventArgs e) => CheckedChanged(sender);

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void ResetControls()
        {
            txtUserName.Clear();
            txtPassword.Clear();
            ckbCategories.Checked = false;
            ckbBooks.Checked = false;
            ckbAuthors.Checked = false;
            ckbUsers.Checked = false;
            ckbBorrowing.Checked = false; 
            ckbReservations.Checked = false;
            ckbFines.Checked = false;
            ckbUsersSystem.Checked = false;
            ckbReports.Checked = false;
            ckbDefaultSettings.Checked = false;
            txtUserName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsFieldsFill())
            {
                AccountsManager account = new AccountsManager();
                account.UserName = txtUserName.Text;
                account.Password = AccountsManager.EncryptPassword(txtPassword.Text);
             
                if (Permissions != 0)
                    account.Permission = Permissions;
                
                //else -1 الافتراضية هي

                if(account.Save())
                {
                    using (frmDialogMessage message = new frmDialogMessage("تمت الاضافة بنجاح"))
                        message.ShowDialog();

                    ResetControls();
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("هناك مشكلة في اضافة البيانات او \nادخلت كلمة سر موجودة من قبل لمستخدم اخر"))
                        message.ShowDialog();

                    ResetControls();
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لايمكن ترك الحقول فارغة"))
                    message.ShowDialog();
            }
        }

        private void ckbShowOrHidePassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbShowOrHidePassword.Checked)
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '*';
        }
    }
}