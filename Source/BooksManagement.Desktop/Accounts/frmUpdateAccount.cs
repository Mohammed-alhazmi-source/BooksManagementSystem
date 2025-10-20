using BooksManagement.BLL;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BooksManagement.Desktop.Accounts
{
    public partial class frmUpdateAccount : Form
    {
        AccountsManager account;
        short Permissions = 0;

        public frmUpdateAccount(long AccountID)
        {
            InitializeComponent();
            account = AccountsManager.FindByID(AccountID);
        }

        private bool IsFieldsFill()
        {
            if (!string.IsNullOrEmpty(txtUserName.Text) && !string.IsNullOrEmpty(txtPassword.Text))
                return true;

            return false;
        }

        private void ValidatingFields(object sender, CancelEventArgs e)
        {
            Guna2TextBox txt = (Guna2TextBox)sender;

            if(string.IsNullOrEmpty(txt.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txt, "Doesn't Empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txt, "");
            }
        }

        private void ReadPermissions(object sender)
        {
            Guna2CheckBox ckb = (Guna2CheckBox)sender;

            if(ckb.Checked)
            {
                if(account != null)
                {
                    Permissions += Convert.ToInt16(ckb.Tag);
                }
            }
            else
            {
                if(account != null)
                {
                    Permissions -= Convert.ToInt16(ckb.Tag);
                }
            }

        }

        private void CheckedChanged(short Permissions)
        {
            if ((Convert.ToInt16(ckbCategories.Tag) & Permissions) == Convert.ToInt16(ckbCategories.Tag))
                ckbCategories.Checked = true;

            if ((Convert.ToInt16(ckbBooks.Tag) & Permissions) == Convert.ToInt16(ckbBooks.Tag))
                ckbBooks.Checked = true;

            if ((Convert.ToInt16(ckbAuthors.Tag) & Permissions) == Convert.ToInt16(ckbAuthors.Tag))
                ckbAuthors.Checked = true;

            if ((Convert.ToInt16(ckbUsers.Tag) & Permissions) == Convert.ToInt16(ckbUsers.Tag))
                ckbUsers.Checked = true;

            if ((Convert.ToInt16(ckbBorrowing.Tag) & Permissions) == Convert.ToInt16(ckbBorrowing.Tag))
                ckbBorrowing.Checked = true;

            if ((Convert.ToInt16(ckbReservations.Tag) & Permissions) == Convert.ToInt16(ckbReservations.Tag))
                ckbReservations.Checked = true;

            if ((Convert.ToInt16(ckbFines.Tag) & Permissions) == Convert.ToInt16(ckbFines.Tag))
                ckbFines.Checked = true;

            if ((Convert.ToInt16(ckbUsersSystem.Tag) & Permissions) == Convert.ToInt16(ckbUsersSystem.Tag))
                ckbUsersSystem.Checked = true;

            if ((Convert.ToInt16(ckbReports.Tag) & Permissions) == Convert.ToInt16(ckbReports.Tag))
                ckbReports.Checked = true;

            if ((Convert.ToInt16(ckbDefaultSettings.Tag) & Permissions) == Convert.ToInt16(ckbDefaultSettings.Tag))
                ckbDefaultSettings.Checked = true;
        }

        private void LoadAccount()
        {
            if (account != null)
            {
                txtAccountID.Text = account.AccountID.ToString();
                txtUserName.Text = account.UserName;
                txtPassword.Text = AccountsManager.DecryptPassword(account.Password);
                CheckedChanged(account.Permission);
            }

            else
            {
                using (frmDialogMessage message = new frmDialogMessage("هناك مشكلة في جلب بيانات حساب المستخدم"))
                    message.ShowDialog();

                this.Close();
            }
        }

        private void ckbShowOrHidePassword_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbShowOrHidePassword.Checked)
                txtPassword.PasswordChar = '\0';

            else
                txtPassword.PasswordChar = '*';
        }

        private void frmUpdateAccount_Load(object sender, EventArgs e) => LoadAccount();

        private void ckbCategories_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbBooks_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbAuthors_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbUsers_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbBorrowing_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbReservations_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbFines_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbUsersSystem_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbReports_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void ckbDefaultSettings_CheckedChanged(object sender, EventArgs e) => ReadPermissions(sender);

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(account != null)
            {
                if(IsFieldsFill())
                {
                    account.Password = AccountsManager.EncryptPassword(txtPassword.Text);
                    account.UserName = txtUserName.Text;
                    account.Permission = Permissions;

                    if(account.Save())
                    {
                        using (frmDialogMessage message = new frmDialogMessage("تم التعديل بنجاح"))
                            message.ShowDialog();
                    }
                    else
                    {
                        using (frmDialogMessage message = new frmDialogMessage("لم تنجح عملية التعديل هناك مشكلة"))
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

        private void txtUserName_Validating(object sender, CancelEventArgs e)
        {
            ValidatingFields(sender, e);
        }

        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            ValidatingFields(sender, e);
        }
    }
}