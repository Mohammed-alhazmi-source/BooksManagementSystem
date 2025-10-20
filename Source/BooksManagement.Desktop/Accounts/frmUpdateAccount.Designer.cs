namespace BooksManagement.Desktop.Accounts
{
    partial class frmUpdateAccount
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmUpdateAccount));
            this.ckbReports = new Guna.UI2.WinForms.Guna2CheckBox();
            this.ckbFines = new Guna.UI2.WinForms.Guna2CheckBox();
            this.ckbReservations = new Guna.UI2.WinForms.Guna2CheckBox();
            this.ckbBorrowing = new Guna.UI2.WinForms.Guna2CheckBox();
            this.ckbUsers = new Guna.UI2.WinForms.Guna2CheckBox();
            this.ckbAuthors = new Guna.UI2.WinForms.Guna2CheckBox();
            this.ckbBooks = new Guna.UI2.WinForms.Guna2CheckBox();
            this.ckbCategories = new Guna.UI2.WinForms.Guna2CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.ckbUsersSystem = new Guna.UI2.WinForms.Guna2CheckBox();
            this.txtUserName = new Guna.UI2.WinForms.Guna2TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ckbShowOrHidePassword = new Guna.UI2.WinForms.Guna2CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAccountID = new Guna.UI2.WinForms.Guna2TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.picImage = new Guna.UI2.WinForms.Guna2PictureBox();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.ckbDefaultSettings = new Guna.UI2.WinForms.Guna2CheckBox();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // ckbReports
            // 
            this.ckbReports.AutoSize = true;
            this.ckbReports.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbReports.CheckedState.BorderRadius = 0;
            this.ckbReports.CheckedState.BorderThickness = 0;
            this.ckbReports.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbReports.Location = new System.Drawing.Point(114, 182);
            this.ckbReports.Name = "ckbReports";
            this.ckbReports.Size = new System.Drawing.Size(62, 23);
            this.ckbReports.TabIndex = 12;
            this.ckbReports.Tag = "256";
            this.ckbReports.Text = "تقارير";
            this.ckbReports.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbReports.UncheckedState.BorderRadius = 0;
            this.ckbReports.UncheckedState.BorderThickness = 0;
            this.ckbReports.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbReports.CheckedChanged += new System.EventHandler(this.ckbReports_CheckedChanged);
            // 
            // ckbFines
            // 
            this.ckbFines.AutoSize = true;
            this.ckbFines.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbFines.CheckedState.BorderRadius = 0;
            this.ckbFines.CheckedState.BorderThickness = 0;
            this.ckbFines.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbFines.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbFines.Location = new System.Drawing.Point(94, 106);
            this.ckbFines.Name = "ckbFines";
            this.ckbFines.Size = new System.Drawing.Size(82, 23);
            this.ckbFines.TabIndex = 10;
            this.ckbFines.Tag = "64";
            this.ckbFines.Text = "الغرامات";
            this.ckbFines.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbFines.UncheckedState.BorderRadius = 0;
            this.ckbFines.UncheckedState.BorderThickness = 0;
            this.ckbFines.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbFines.CheckedChanged += new System.EventHandler(this.ckbFines_CheckedChanged);
            // 
            // ckbReservations
            // 
            this.ckbReservations.AutoSize = true;
            this.ckbReservations.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbReservations.CheckedState.BorderRadius = 0;
            this.ckbReservations.CheckedState.BorderThickness = 0;
            this.ckbReservations.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbReservations.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbReservations.Location = new System.Drawing.Point(87, 68);
            this.ckbReservations.Name = "ckbReservations";
            this.ckbReservations.Size = new System.Drawing.Size(89, 23);
            this.ckbReservations.TabIndex = 9;
            this.ckbReservations.Tag = "32";
            this.ckbReservations.Text = "الحجوزات";
            this.ckbReservations.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbReservations.UncheckedState.BorderRadius = 0;
            this.ckbReservations.UncheckedState.BorderThickness = 0;
            this.ckbReservations.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbReservations.CheckedChanged += new System.EventHandler(this.ckbReservations_CheckedChanged);
            // 
            // ckbBorrowing
            // 
            this.ckbBorrowing.AutoSize = true;
            this.ckbBorrowing.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbBorrowing.CheckedState.BorderRadius = 0;
            this.ckbBorrowing.CheckedState.BorderThickness = 0;
            this.ckbBorrowing.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbBorrowing.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbBorrowing.Location = new System.Drawing.Point(223, 220);
            this.ckbBorrowing.Name = "ckbBorrowing";
            this.ckbBorrowing.Size = new System.Drawing.Size(100, 23);
            this.ckbBorrowing.TabIndex = 8;
            this.ckbBorrowing.Tag = "16";
            this.ckbBorrowing.Text = "الاستعارات";
            this.ckbBorrowing.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbBorrowing.UncheckedState.BorderRadius = 0;
            this.ckbBorrowing.UncheckedState.BorderThickness = 0;
            this.ckbBorrowing.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbBorrowing.CheckedChanged += new System.EventHandler(this.ckbBorrowing_CheckedChanged);
            // 
            // ckbUsers
            // 
            this.ckbUsers.AutoSize = true;
            this.ckbUsers.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbUsers.CheckedState.BorderRadius = 0;
            this.ckbUsers.CheckedState.BorderThickness = 0;
            this.ckbUsers.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbUsers.Location = new System.Drawing.Point(207, 182);
            this.ckbUsers.Name = "ckbUsers";
            this.ckbUsers.Size = new System.Drawing.Size(116, 23);
            this.ckbUsers.TabIndex = 7;
            this.ckbUsers.Tag = "8";
            this.ckbUsers.Text = "المستخدمين";
            this.ckbUsers.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbUsers.UncheckedState.BorderRadius = 0;
            this.ckbUsers.UncheckedState.BorderThickness = 0;
            this.ckbUsers.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbUsers.CheckedChanged += new System.EventHandler(this.ckbUsers_CheckedChanged);
            // 
            // ckbAuthors
            // 
            this.ckbAuthors.AutoSize = true;
            this.ckbAuthors.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbAuthors.CheckedState.BorderRadius = 0;
            this.ckbAuthors.CheckedState.BorderThickness = 0;
            this.ckbAuthors.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbAuthors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbAuthors.Location = new System.Drawing.Point(238, 144);
            this.ckbAuthors.Name = "ckbAuthors";
            this.ckbAuthors.Size = new System.Drawing.Size(85, 23);
            this.ckbAuthors.TabIndex = 6;
            this.ckbAuthors.Tag = "4";
            this.ckbAuthors.Text = "المؤلفين";
            this.ckbAuthors.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbAuthors.UncheckedState.BorderRadius = 0;
            this.ckbAuthors.UncheckedState.BorderThickness = 0;
            this.ckbAuthors.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbAuthors.CheckedChanged += new System.EventHandler(this.ckbAuthors_CheckedChanged);
            // 
            // ckbBooks
            // 
            this.ckbBooks.AutoSize = true;
            this.ckbBooks.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbBooks.CheckedState.BorderRadius = 0;
            this.ckbBooks.CheckedState.BorderThickness = 0;
            this.ckbBooks.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbBooks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbBooks.Location = new System.Drawing.Point(256, 106);
            this.ckbBooks.Name = "ckbBooks";
            this.ckbBooks.Size = new System.Drawing.Size(67, 23);
            this.ckbBooks.TabIndex = 5;
            this.ckbBooks.Tag = "2";
            this.ckbBooks.Text = "الكتب";
            this.ckbBooks.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbBooks.UncheckedState.BorderRadius = 0;
            this.ckbBooks.UncheckedState.BorderThickness = 0;
            this.ckbBooks.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbBooks.CheckedChanged += new System.EventHandler(this.ckbBooks_CheckedChanged);
            // 
            // ckbCategories
            // 
            this.ckbCategories.AutoSize = true;
            this.ckbCategories.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbCategories.CheckedState.BorderRadius = 0;
            this.ckbCategories.CheckedState.BorderThickness = 0;
            this.ckbCategories.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbCategories.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbCategories.Location = new System.Drawing.Point(244, 68);
            this.ckbCategories.Name = "ckbCategories";
            this.ckbCategories.Size = new System.Drawing.Size(79, 23);
            this.ckbCategories.TabIndex = 4;
            this.ckbCategories.Tag = "1";
            this.ckbCategories.Text = "الأصناف";
            this.ckbCategories.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbCategories.UncheckedState.BorderRadius = 0;
            this.ckbCategories.UncheckedState.BorderThickness = 0;
            this.ckbCategories.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbCategories.CheckedChanged += new System.EventHandler(this.ckbCategories_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.ckbDefaultSettings);
            this.groupBox2.Controls.Add(this.ckbReports);
            this.groupBox2.Controls.Add(this.ckbUsersSystem);
            this.groupBox2.Controls.Add(this.ckbFines);
            this.groupBox2.Controls.Add(this.ckbReservations);
            this.groupBox2.Controls.Add(this.ckbBorrowing);
            this.groupBox2.Controls.Add(this.ckbUsers);
            this.groupBox2.Controls.Add(this.ckbAuthors);
            this.groupBox2.Controls.Add(this.ckbBooks);
            this.groupBox2.Controls.Add(this.ckbCategories);
            this.groupBox2.Font = new System.Drawing.Font("Tahoma", 12F);
            this.groupBox2.Location = new System.Drawing.Point(12, 113);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(348, 310);
            this.groupBox2.TabIndex = 49;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "صلاحيات المستخدم على الواجهات";
            // 
            // ckbUsersSystem
            // 
            this.ckbUsersSystem.AutoSize = true;
            this.ckbUsersSystem.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbUsersSystem.CheckedState.BorderRadius = 0;
            this.ckbUsersSystem.CheckedState.BorderThickness = 0;
            this.ckbUsersSystem.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbUsersSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbUsersSystem.Location = new System.Drawing.Point(26, 144);
            this.ckbUsersSystem.Name = "ckbUsersSystem";
            this.ckbUsersSystem.Size = new System.Drawing.Size(150, 23);
            this.ckbUsersSystem.TabIndex = 11;
            this.ckbUsersSystem.Tag = "128";
            this.ckbUsersSystem.Text = "مستخدمين النظام";
            this.ckbUsersSystem.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbUsersSystem.UncheckedState.BorderRadius = 0;
            this.ckbUsersSystem.UncheckedState.BorderThickness = 0;
            this.ckbUsersSystem.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbUsersSystem.CheckedChanged += new System.EventHandler(this.ckbUsersSystem_CheckedChanged);
            // 
            // txtUserName
            // 
            this.txtUserName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUserName.DefaultText = "";
            this.txtUserName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtUserName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtUserName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtUserName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUserName.ForeColor = System.Drawing.Color.Black;
            this.txtUserName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtUserName.Location = new System.Drawing.Point(41, 147);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.PasswordChar = '\0';
            this.txtUserName.PlaceholderText = "";
            this.txtUserName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtUserName.SelectedText = "";
            this.txtUserName.Size = new System.Drawing.Size(241, 36);
            this.txtUserName.TabIndex = 1;
            this.txtUserName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtUserName.Validating += new System.ComponentModel.CancelEventHandler(this.txtUserName_Validating);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ckbShowOrHidePassword);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtAccountID);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtPassword);
            this.groupBox1.Controls.Add(this.txtUserName);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.groupBox1.Location = new System.Drawing.Point(366, 113);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(322, 310);
            this.groupBox1.TabIndex = 48;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "حساب المستخدم";
            // 
            // ckbShowOrHidePassword
            // 
            this.ckbShowOrHidePassword.AutoSize = true;
            this.ckbShowOrHidePassword.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbShowOrHidePassword.CheckedState.BorderRadius = 0;
            this.ckbShowOrHidePassword.CheckedState.BorderThickness = 0;
            this.ckbShowOrHidePassword.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbShowOrHidePassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbShowOrHidePassword.Location = new System.Drawing.Point(20, 229);
            this.ckbShowOrHidePassword.Name = "ckbShowOrHidePassword";
            this.ckbShowOrHidePassword.Size = new System.Drawing.Size(15, 14);
            this.ckbShowOrHidePassword.TabIndex = 25;
            this.ckbShowOrHidePassword.Tag = "2";
            this.ckbShowOrHidePassword.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbShowOrHidePassword.UncheckedState.BorderRadius = 0;
            this.ckbShowOrHidePassword.UncheckedState.BorderThickness = 0;
            this.ckbShowOrHidePassword.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbShowOrHidePassword.CheckedChanged += new System.EventHandler(this.ckbShowOrHidePassword_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 10F);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(190, 58);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 17);
            this.label3.TabIndex = 24;
            this.label3.Text = "معرف الحساب";
            // 
            // txtAccountID
            // 
            this.txtAccountID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAccountID.DefaultText = "";
            this.txtAccountID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtAccountID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtAccountID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAccountID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtAccountID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAccountID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAccountID.ForeColor = System.Drawing.Color.Black;
            this.txtAccountID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtAccountID.Location = new System.Drawing.Point(41, 78);
            this.txtAccountID.Name = "txtAccountID";
            this.txtAccountID.PasswordChar = '\0';
            this.txtAccountID.PlaceholderText = "";
            this.txtAccountID.ReadOnly = true;
            this.txtAccountID.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtAccountID.SelectedText = "";
            this.txtAccountID.Size = new System.Drawing.Size(241, 36);
            this.txtAccountID.TabIndex = 0;
            this.txtAccountID.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10F);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(212, 194);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 17);
            this.label2.TabIndex = 22;
            this.label2.Text = "كلمة السر";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 10F);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(180, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(101, 17);
            this.label1.TabIndex = 21;
            this.label1.Text = "اسم المستخدم";
            // 
            // txtPassword
            // 
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtPassword.Location = new System.Drawing.Point(41, 216);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.PlaceholderText = "";
            this.txtPassword.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(241, 36);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPassword.Validating += new System.ComponentModel.CancelEventHandler(this.txtPassword_Validating);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 20F);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(342, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(273, 33);
            this.label6.TabIndex = 19;
            this.label6.Text = "تعديل حساب مستخدم";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.panel1.Controls.Add(this.picImage);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(702, 96);
            this.panel1.TabIndex = 47;
            // 
            // picImage
            // 
            this.picImage.BackColor = System.Drawing.Color.Transparent;
            this.picImage.Image = ((System.Drawing.Image)(resources.GetObject("picImage.Image")));
            this.picImage.ImageRotate = 0F;
            this.picImage.Location = new System.Drawing.Point(608, 11);
            this.picImage.Name = "picImage";
            this.picImage.Size = new System.Drawing.Size(82, 74);
            this.picImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImage.TabIndex = 20;
            this.picImage.TabStop = false;
            this.picImage.UseTransparentBackground = true;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            this.errorProvider1.RightToLeft = true;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BorderRadius = 21;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.CustomizableEdges.TopRight = false;
            this.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnClose.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.IndicateFocus = true;
            this.btnClose.Location = new System.Drawing.Point(510, 24);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(180, 45);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "إغلاق";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BorderRadius = 21;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.CustomizableEdges.TopRight = false;
            this.btnSave.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSave.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSave.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(81)))), ((int)(((byte)(126)))));
            this.btnSave.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IndicateFocus = true;
            this.btnSave.Location = new System.Drawing.Point(313, 24);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 45);
            this.btnSave.TabIndex = 14;
            this.btnSave.Text = "حفظ";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Gainsboro;
            this.panel2.Controls.Add(this.btnClose);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 429);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(702, 81);
            this.panel2.TabIndex = 46;
            // 
            // ckbDefaultSettings
            // 
            this.ckbDefaultSettings.AutoSize = true;
            this.ckbDefaultSettings.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbDefaultSettings.CheckedState.BorderRadius = 0;
            this.ckbDefaultSettings.CheckedState.BorderThickness = 0;
            this.ckbDefaultSettings.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ckbDefaultSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ckbDefaultSettings.Location = new System.Drawing.Point(38, 220);
            this.ckbDefaultSettings.Name = "ckbDefaultSettings";
            this.ckbDefaultSettings.Size = new System.Drawing.Size(138, 23);
            this.ckbDefaultSettings.TabIndex = 13;
            this.ckbDefaultSettings.Tag = "512";
            this.ckbDefaultSettings.Text = "إعدادات إفتراضية";
            this.ckbDefaultSettings.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbDefaultSettings.UncheckedState.BorderRadius = 0;
            this.ckbDefaultSettings.UncheckedState.BorderThickness = 0;
            this.ckbDefaultSettings.UncheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(137)))), ((int)(((byte)(149)))));
            this.ckbDefaultSettings.CheckedChanged += new System.EventHandler(this.ckbDefaultSettings_CheckedChanged);
            // 
            // frmUpdateAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(702, 510);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmUpdateAccount";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تعديل حساب مستخدم";
            this.Load += new System.EventHandler(this.frmUpdateAccount_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CheckBox ckbReports;
        private Guna.UI2.WinForms.Guna2CheckBox ckbFines;
        private Guna.UI2.WinForms.Guna2CheckBox ckbReservations;
        private Guna.UI2.WinForms.Guna2CheckBox ckbBorrowing;
        private Guna.UI2.WinForms.Guna2CheckBox ckbUsers;
        private Guna.UI2.WinForms.Guna2CheckBox ckbAuthors;
        private Guna.UI2.WinForms.Guna2CheckBox ckbBooks;
        private Guna.UI2.WinForms.Guna2CheckBox ckbCategories;
        private System.Windows.Forms.GroupBox groupBox2;
        private Guna.UI2.WinForms.Guna2CheckBox ckbUsersSystem;
        private Guna.UI2.WinForms.Guna2TextBox txtUserName;
        private System.Windows.Forms.GroupBox groupBox1;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        public Guna.UI2.WinForms.Guna2PictureBox picImage;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel2;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private Guna.UI2.WinForms.Guna2TextBox txtAccountID;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2CheckBox ckbShowOrHidePassword;
        private Guna.UI2.WinForms.Guna2CheckBox ckbDefaultSettings;
    }
}