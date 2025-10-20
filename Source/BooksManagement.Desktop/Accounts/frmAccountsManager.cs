using BooksManagement.BLL;
using System;
using System.Data;

namespace BooksManagement.Desktop.Accounts
{
    public partial class frmAccountsManager : SampleView
    {
        DataView AccountsView;
        public frmAccountsManager()
        {
            InitializeComponent();
        }

        private void LoadAccounts()
        {
            AccountsView = AccountsManager.GetAllAccounts().DefaultView;
            dgvAccounts.DataSource = AccountsView;
        }

        private void frmAccountsManager_Load(object sender, EventArgs e)
        {
            LoadAccounts();
        }

        private void FilteringData()
        {
            AccountsView.RowFilter = @"UserName LIKE '%" + txtSearch.Text + "%' OR " +
                                      "Password LIKE '%" + txtSearch.Text + "%'";
            dgvAccounts.DataSource = AccountsView;
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilteringData();
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            clsMain.BlurBackground(new frmAddAccount());
            LoadAccounts();
        }

        private void updateAccount_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.RowCount > 0)
            {
                long AccountID = Convert.ToInt64(dgvAccounts.CurrentRow.Cells["AccountID"].Value);
                clsMain.BlurBackground(new frmUpdateAccount(AccountID));
                LoadAccounts();
            }
        }

        private void deleteAccount_Click(object sender, EventArgs e)
        {
            if(dgvAccounts.CurrentCell != null)
            {
                long AccountID = Convert.ToInt64(dgvAccounts.CurrentRow.Cells["AccountID"].Value);

                if(AccountsManager.IsExists(AccountID))
                {
                    if(AccountsManager.Delete(AccountID))
                    {
                        using (frmDialogMessage message = new frmDialogMessage("تم الحذف بنجاح"))
                            message.ShowDialog();
                        
                        LoadAccounts();
                    }
                    else
                    {
                        using (frmDialogMessage message = new frmDialogMessage("لم تنجح عملية الحذف هناك مشكلة"))
                            message.ShowDialog();
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("معرف الحساب هذا ليس موجود هناك مشكلة"))
                        message.ShowDialog();
                }
            }
        }
    }
}