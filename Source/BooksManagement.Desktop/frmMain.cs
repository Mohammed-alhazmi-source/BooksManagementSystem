using BooksManagement.BLL;
using BooksManagement.Desktop.Accounts;
using BooksManagement.Desktop.AuthorsScreensManagement;
using BooksManagement.Desktop.BooksScreensManagement;
using BooksManagement.Desktop.Borrowing;
using BooksManagement.Desktop.DefaultSettings;
using BooksManagement.Desktop.Fines;
using BooksManagement.Desktop.Login;
using BooksManagement.Desktop.Reports;
using BooksManagement.Desktop.Reservations;
using BooksManagement.Desktop.UsersScreensManagement;
using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BooksManagement.Desktop
{
    public partial class frmMain : Form
    {
        private static frmMain _Instance;

        public static frmMain Instance
        {
            get
            {
                if(_Instance == null)
                    _Instance = new frmMain();

                return _Instance;
            }
        }

        Guna2Button CurrentButton;
        private AccountsManager _Account;
        private long _LoginID;
        private bool _IsLoggedOut = false;

        public frmMain(AccountsManager account = null, long LoginID = -1)
        {
            InitializeComponent();

            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
            _Account = account;
            _LoginID = LoginID;
        }

        enum enFormPermission
        {
            Categories = 1, Books = 2, Authors = 4, Users = 8, Borrowing = 16, Reservations = 32,
            Fines = 64, UsersSystem = 128, Reports = 256, DefaultSettings = 512
        };

        private bool HasPermission(short UserPermission, enFormPermission FormPermission)
        {
            if (((short)FormPermission & UserPermission) == (short)FormPermission)
                return true;

            return false;
        }

        private void AccessDenied()
        {
            using (frmDialogMessage message = new frmDialogMessage("ليس لديك صلاحية"))
                message.ShowDialog();
        }

        private void EnabledButton(object sender)
        {
            Guna2Button btn = (Guna2Button)sender;

            if (CurrentButton != null)
                DisabledButton(CurrentButton);

            CurrentButton = btn;
            btn.Checked = true;

            btn.Font = new Font("Tahoma", 15.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            btn.ForeColor = Color.White;

        }

        private void DisabledButton(object sender)
        {
            Guna2Button btn = (Guna2Button)sender;

            btn.Checked = false;
            btn.Font = new Font("Tahoma", 12.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            btn.BackColor = Color.FromArgb(52, 73, 94);
            btn.ForeColor = Color.White;
            picUserImage.Focus();
        }

        public void OpenChildForm(Form Model)
        {
            Model.TopLevel = false;
            btnGoToBackHomeScreen.Visible = true;
            Model.FormBorderStyle = FormBorderStyle.None;
            Model.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(Model);
            panelDesktop.Tag = Model;
            Model.BringToFront();
            Model.PerformLayout();
            Model.Show();
        }

        private void btnCategoriesManagement_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.Categories))
            {
                EnabledButton(sender);
                OpenChildForm(new frmCategoriesManager());
            }

            else
                AccessDenied();
        }

        private void btnBooksManagement_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.Books))
            {
                EnabledButton(sender);
                OpenChildForm(new frmBooksManager());
            }

            else
                AccessDenied();
        }

        private void btnAuthorsManagement_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.Authors))
            {
                EnabledButton(sender);
                OpenChildForm(new frmAuthorsManager());
            }

            else
                AccessDenied();
        }

        private void btnUsersManagement_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.Users))
            {
                EnabledButton(sender);
                OpenChildForm(new frmUsersManager());
            }

            else
                AccessDenied();
        }

        private void btnBorrowingManagement_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.Borrowing))
            {
                EnabledButton(sender);
                OpenChildForm(new frmBorrowingManager());
            }

            else
                AccessDenied();
        }

        private void btnReservationsManagement_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.Reservations))
            {
                EnabledButton(sender);
                OpenChildForm(new frmReservationsManager());
            }

            else
                AccessDenied();
        }

        private void btnFinesManagement_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.Fines))
            {
                EnabledButton(sender);
                OpenChildForm(new frmFinesManager());
            }

            else
                AccessDenied();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.Reports))
            {
                EnabledButton(sender);
                OpenChildForm(new frmReportsManager());
            }

            else
                AccessDenied();
        }

        private void btnUsersSystem_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.UsersSystem))
            {
                EnabledButton(sender);
                OpenChildForm(new frmAccountsManager());
            }

            else
                AccessDenied();
        }

        private void btnDefaultSettings_Click(object sender, EventArgs e)
        {
            if (HasPermission(_Account.Permission, enFormPermission.DefaultSettings))
            {
                EnabledButton(sender);
                OpenChildForm(new frmDefaultSettingsManager());
            }

            else
                AccessDenied();
        }

        private void UpdateLoginInfo()
        {
            if (_LoginID != -1)
            {
                LoginsManager login = LoginsManager.FindByID(_LoginID);

                if (login != null)
                {
                    login.LogoutDateTime = DateTime.Now;

                    if (!login.Save())
                    {
                        _IsLoggedOut = false;
                        
                        using (frmDialogMessage message = new frmDialogMessage("هناك مشكلة في تسجيل معلومات الخروج للمستخدم"))
                            message.ShowDialog();
                        
                        return;
                    }
                    _IsLoggedOut = true;
                }
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            UpdateLoginInfo();
            _Account = null;
            this.Hide();
            frmLogin logout = new frmLogin();
            logout.ShowDialog();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            lblUserName.Text = _Account.UserName;
            lblCategoriesCount.Text = CategoriesManager.GetCategoriesCount().ToString();
            lblBooksCount.Text = BooksManager.GetBooksCount().ToString();
            lblAuthorsCount.Text = AuthorsManager.GetAuthorsCount().ToString();
            lblUsersCount.Text = UsersManager.GetUsersCount().ToString();
        }

        private void btnGoToBackHomeScreen_Click(object sender, EventArgs e)
        {
            if (panelDesktop.Tag != null)
            {
                panelDesktop.Controls.Clear();

                DisabledButton(CurrentButton);

                panelDesktop.Controls.Add(panelComponent);

                lblCategoriesCount.Text = CategoriesManager.GetCategoriesCount().ToString();
                lblBooksCount.Text = BooksManager.GetBooksCount().ToString();
                lblAuthorsCount.Text = AuthorsManager.GetAuthorsCount().ToString();
                lblUsersCount.Text = UsersManager.GetUsersCount().ToString();

                btnGoToBackHomeScreen.Visible = false;
            }
        }

        ~frmMain()
        {
            if (!_IsLoggedOut)
                UpdateLoginInfo();
        }
    }
}