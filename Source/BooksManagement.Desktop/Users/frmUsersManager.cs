using BooksManagement.BLL;
using System;
using System.Data;
using System.Windows.Forms;

namespace BooksManagement.Desktop.UsersScreensManagement
{
    public partial class frmUsersManager : SampleView
    {
        DataView _UsersView;

        public frmUsersManager()
        {
            InitializeComponent();
        }

        private void LoadUsers()
        {
            _UsersView = UsersManager.GetAllUsers().DefaultView;
            dgvUsers.DataSource = _UsersView;
        }


        public override void btnAdd_Click(object sender, EventArgs e)
        {
            clsMain.BlurBackground(new frmAddUser());
            LoadUsers();
        }

        private void FilteringData()
        {
            _UsersView.RowFilter = @"[اسم المستخدم] LIKE '%" + txtSearch.Text + "%' OR" +
                                    "[رقم الهاتف] LIKE '%" + txtSearch.Text + "%' OR" +
                                    "[البريد الإلكتروني] LIKE '%" + txtSearch.Text + "%' OR" +
                                    "[الحالة] LIKE '%" + txtSearch.Text + "%'";
            
            dgvUsers.DataSource = _UsersView;
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilteringData();
        }

        private void frmUsersManager_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void updateUser_Click(object sender, EventArgs e)
        {
            if(dgvUsers.CurrentCell != null)
            {
                clsMain.BlurBackground(new frmUpdateUser((long)dgvUsers.CurrentRow.Cells[0].Value));
                LoadUsers();
            }
        }

        private void deleteUser_Click(object sender, EventArgs e)
        {
            if(dgvUsers.CurrentCell != null)
            {
                long UserID = (long)dgvUsers.CurrentRow.Cells[0].Value;
                if (UsersManager.IsActiveAndExists(UserID))
                {
                    if (MessageBox.Show("هل تريد حذف المستخدم بالفعل؟", "حذف مستخدم", MessageBoxButtons.OKCancel,
                                        MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.OK)
                    {
                        if (UsersManager.Delete(UserID))
                        {
                            using (frmDialogMessage message = new frmDialogMessage("تم الحذف بنجاح"))
                                message.ShowDialog();
                            
                            LoadUsers();
                        }
                        else
                        {
                            using (frmDialogMessage message = new frmDialogMessage("لم يتم الحذف هناك مشكلة"))
                                message.ShowDialog();
                        }
                    }
                }
                else
                {
                    using (frmDialogMessage message = new frmDialogMessage("لايوجد مستخدم برقم \nالمعرف هذا هناك مشكلة"))
                        message.ShowDialog();
                }
            }
        }
    }
}