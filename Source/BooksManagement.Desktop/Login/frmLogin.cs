using BooksManagement.BLL;
using System;
using System.Windows.Forms;

namespace BooksManagement.Desktop.Login
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private bool IsFieldsFill()
        {
            if (!string.IsNullOrEmpty(txtUserName.Text) && !string.IsNullOrEmpty(txtPassword.Text))
                return true;

            return false;
        }

        private void btnClose_Click(object sender, EventArgs e) => Application.Exit();

        private void ckbShowOrHidePassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbShowOrHidePassword.Checked)
                txtPassword.PasswordChar = '\0';
            else
                txtPassword.PasswordChar = '*';
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(IsFieldsFill())
            {
                string Password = AccountsManager.EncryptPassword(txtPassword.Text);
                AccountsManager account = AccountsManager.FindByUserNameAndPassword(txtUserName.Text, Password);

                if (account != null)
                {
                    account.Password = AccountsManager.DecryptPassword(account.Password);

                    LoginsManager login = new LoginsManager();
                    login.UserName = account.UserName;
                    login.LoginDateTime = DateTime.Now;

                    if(!login.Save())
                    {
                        using (frmDialogMessage message = new frmDialogMessage("هناك مشكلة في تسجيل معلومات المستخدم"))
                            message.ShowDialog();
                    }

                    frmMain main = new frmMain(account, login.LoginID);
                    this.Hide();
                    main.ShowDialog();
                    Application.Exit();
                }

                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("اسم المستخدم او كلمة السر غير صحيحة"))
                        message.ShowDialog();
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لايمكن ترك الحقول فارغة"))
                    message.ShowDialog();
            }
        }
    }
}