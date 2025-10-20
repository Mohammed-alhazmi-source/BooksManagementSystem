namespace BooksManagement.Desktop.Reports
{
    partial class frmReportsManager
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.dgvReports = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btnBooksCopiesFreeSpace = new Guna.UI2.WinForms.Guna2Button();
            this.btnBooksCopiesBorrowed = new Guna.UI2.WinForms.Guna2Button();
            this.btnBooksCopiesTheLate = new Guna.UI2.WinForms.Guna2Button();
            this.btnBookCopyMaxReservation = new Guna.UI2.WinForms.Guna2Button();
            this.btnBookCopiesMax = new Guna.UI2.WinForms.Guna2Button();
            this.btnAuthorsTheBooksMax = new Guna.UI2.WinForms.Guna2Button();
            this.btnAuthorsTheBooksMin = new Guna.UI2.WinForms.Guna2Button();
            this.btnBookCopiesMin = new Guna.UI2.WinForms.Guna2Button();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnBookCopyMinReservation = new Guna.UI2.WinForms.Guna2Button();
            this.btnLoginsToSystem = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2Separator1.Location = new System.Drawing.Point(23, 235);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(927, 10);
            this.guna2Separator1.TabIndex = 0;
            // 
            // dgvReports
            // 
            this.dgvReports.AllowUserToAddRows = false;
            this.dgvReports.AllowUserToDeleteRows = false;
            this.dgvReports.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvReports.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvReports.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvReports.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvReports.ColumnHeadersHeight = 40;
            this.dgvReports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(241)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvReports.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvReports.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReports.Location = new System.Drawing.Point(21, 251);
            this.dgvReports.Name = "dgvReports";
            this.dgvReports.ReadOnly = true;
            this.dgvReports.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvReports.RowHeadersVisible = false;
            this.dgvReports.RowHeadersWidth = 62;
            this.dgvReports.RowTemplate.Height = 35;
            this.dgvReports.Size = new System.Drawing.Size(931, 345);
            this.dgvReports.TabIndex = 11;
            this.dgvReports.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReports.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvReports.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvReports.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvReports.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvReports.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvReports.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReports.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            this.dgvReports.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvReports.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReports.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvReports.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvReports.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvReports.ThemeStyle.ReadOnly = true;
            this.dgvReports.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvReports.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvReports.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvReports.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvReports.ThemeStyle.RowsStyle.Height = 35;
            this.dgvReports.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvReports.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // btnBooksCopiesFreeSpace
            // 
            this.btnBooksCopiesFreeSpace.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBooksCopiesFreeSpace.BackColor = System.Drawing.Color.Transparent;
            this.btnBooksCopiesFreeSpace.BorderRadius = 21;
            this.btnBooksCopiesFreeSpace.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBooksCopiesFreeSpace.CustomizableEdges.TopRight = false;
            this.btnBooksCopiesFreeSpace.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBooksCopiesFreeSpace.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBooksCopiesFreeSpace.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBooksCopiesFreeSpace.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBooksCopiesFreeSpace.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnBooksCopiesFreeSpace.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBooksCopiesFreeSpace.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnBooksCopiesFreeSpace.ForeColor = System.Drawing.Color.White;
            this.btnBooksCopiesFreeSpace.IndicateFocus = true;
            this.btnBooksCopiesFreeSpace.Location = new System.Drawing.Point(709, 3);
            this.btnBooksCopiesFreeSpace.Name = "btnBooksCopiesFreeSpace";
            this.btnBooksCopiesFreeSpace.Size = new System.Drawing.Size(214, 45);
            this.btnBooksCopiesFreeSpace.TabIndex = 12;
            this.btnBooksCopiesFreeSpace.Text = "عرض النسخ المتاحة";
            this.btnBooksCopiesFreeSpace.Click += new System.EventHandler(this.btnBooksCopiesFreeSpace_Click);
            // 
            // btnBooksCopiesBorrowed
            // 
            this.btnBooksCopiesBorrowed.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBooksCopiesBorrowed.BackColor = System.Drawing.Color.Transparent;
            this.btnBooksCopiesBorrowed.BorderRadius = 21;
            this.btnBooksCopiesBorrowed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBooksCopiesBorrowed.CustomizableEdges.TopRight = false;
            this.btnBooksCopiesBorrowed.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBooksCopiesBorrowed.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBooksCopiesBorrowed.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBooksCopiesBorrowed.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBooksCopiesBorrowed.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnBooksCopiesBorrowed.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBooksCopiesBorrowed.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnBooksCopiesBorrowed.ForeColor = System.Drawing.Color.White;
            this.btnBooksCopiesBorrowed.IndicateFocus = true;
            this.btnBooksCopiesBorrowed.Location = new System.Drawing.Point(464, 3);
            this.btnBooksCopiesBorrowed.Name = "btnBooksCopiesBorrowed";
            this.btnBooksCopiesBorrowed.Size = new System.Drawing.Size(239, 45);
            this.btnBooksCopiesBorrowed.TabIndex = 13;
            this.btnBooksCopiesBorrowed.Text = "عرض النسخ المستعارة";
            this.btnBooksCopiesBorrowed.Click += new System.EventHandler(this.btnBooksCopiesBorrowed_Click);
            // 
            // btnBooksCopiesTheLate
            // 
            this.btnBooksCopiesTheLate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBooksCopiesTheLate.BackColor = System.Drawing.Color.Transparent;
            this.btnBooksCopiesTheLate.BorderRadius = 21;
            this.btnBooksCopiesTheLate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBooksCopiesTheLate.CustomizableEdges.TopRight = false;
            this.btnBooksCopiesTheLate.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBooksCopiesTheLate.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBooksCopiesTheLate.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBooksCopiesTheLate.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBooksCopiesTheLate.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnBooksCopiesTheLate.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBooksCopiesTheLate.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnBooksCopiesTheLate.ForeColor = System.Drawing.Color.White;
            this.btnBooksCopiesTheLate.IndicateFocus = true;
            this.btnBooksCopiesTheLate.Location = new System.Drawing.Point(259, 3);
            this.btnBooksCopiesTheLate.Name = "btnBooksCopiesTheLate";
            this.btnBooksCopiesTheLate.Size = new System.Drawing.Size(199, 45);
            this.btnBooksCopiesTheLate.TabIndex = 14;
            this.btnBooksCopiesTheLate.Text = "عرض النسخ المتأخرة";
            this.btnBooksCopiesTheLate.Click += new System.EventHandler(this.btnBooksCopiesTheLate_Click);
            // 
            // btnBookCopyMaxReservation
            // 
            this.btnBookCopyMaxReservation.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBookCopyMaxReservation.BackColor = System.Drawing.Color.Transparent;
            this.btnBookCopyMaxReservation.BorderRadius = 21;
            this.btnBookCopyMaxReservation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookCopyMaxReservation.CustomizableEdges.TopRight = false;
            this.btnBookCopyMaxReservation.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBookCopyMaxReservation.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBookCopyMaxReservation.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBookCopyMaxReservation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBookCopyMaxReservation.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnBookCopyMaxReservation.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBookCopyMaxReservation.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnBookCopyMaxReservation.ForeColor = System.Drawing.Color.White;
            this.btnBookCopyMaxReservation.IndicateFocus = true;
            this.btnBookCopyMaxReservation.Location = new System.Drawing.Point(14, 3);
            this.btnBookCopyMaxReservation.Name = "btnBookCopyMaxReservation";
            this.btnBookCopyMaxReservation.Size = new System.Drawing.Size(239, 45);
            this.btnBookCopyMaxReservation.TabIndex = 15;
            this.btnBookCopyMaxReservation.Text = "عرض النسخ الاكثر حجزاً";
            this.btnBookCopyMaxReservation.Click += new System.EventHandler(this.btnBookCopyMaxReservation_Click);
            // 
            // btnBookCopiesMax
            // 
            this.btnBookCopiesMax.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBookCopiesMax.BackColor = System.Drawing.Color.Transparent;
            this.btnBookCopiesMax.BorderRadius = 21;
            this.btnBookCopiesMax.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookCopiesMax.CustomizableEdges.TopRight = false;
            this.btnBookCopiesMax.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBookCopiesMax.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBookCopiesMax.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBookCopiesMax.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBookCopiesMax.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnBookCopiesMax.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBookCopiesMax.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnBookCopiesMax.ForeColor = System.Drawing.Color.White;
            this.btnBookCopiesMax.IndicateFocus = true;
            this.btnBookCopiesMax.Location = new System.Drawing.Point(691, 54);
            this.btnBookCopiesMax.Name = "btnBookCopiesMax";
            this.btnBookCopiesMax.Size = new System.Drawing.Size(232, 45);
            this.btnBookCopiesMax.TabIndex = 16;
            this.btnBookCopiesMax.Text = "عرض الاكثر نسخ للكتب";
            this.btnBookCopiesMax.Click += new System.EventHandler(this.btnBookCopiesMax_Click);
            // 
            // btnAuthorsTheBooksMax
            // 
            this.btnAuthorsTheBooksMax.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAuthorsTheBooksMax.BackColor = System.Drawing.Color.Transparent;
            this.btnAuthorsTheBooksMax.BorderRadius = 21;
            this.btnAuthorsTheBooksMax.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAuthorsTheBooksMax.CustomizableEdges.TopRight = false;
            this.btnAuthorsTheBooksMax.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAuthorsTheBooksMax.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAuthorsTheBooksMax.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAuthorsTheBooksMax.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAuthorsTheBooksMax.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnAuthorsTheBooksMax.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnAuthorsTheBooksMax.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnAuthorsTheBooksMax.ForeColor = System.Drawing.Color.White;
            this.btnAuthorsTheBooksMax.IndicateFocus = true;
            this.btnAuthorsTheBooksMax.Location = new System.Drawing.Point(446, 54);
            this.btnAuthorsTheBooksMax.Name = "btnAuthorsTheBooksMax";
            this.btnAuthorsTheBooksMax.Size = new System.Drawing.Size(239, 45);
            this.btnAuthorsTheBooksMax.TabIndex = 17;
            this.btnAuthorsTheBooksMax.Text = "عرض الاكثر مؤلفين تأليفاً";
            this.btnAuthorsTheBooksMax.Click += new System.EventHandler(this.btnAuthorsTheBooksMax_Click);
            // 
            // btnAuthorsTheBooksMin
            // 
            this.btnAuthorsTheBooksMin.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAuthorsTheBooksMin.BackColor = System.Drawing.Color.Transparent;
            this.btnAuthorsTheBooksMin.BorderRadius = 21;
            this.btnAuthorsTheBooksMin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAuthorsTheBooksMin.CustomizableEdges.TopRight = false;
            this.btnAuthorsTheBooksMin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnAuthorsTheBooksMin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnAuthorsTheBooksMin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnAuthorsTheBooksMin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnAuthorsTheBooksMin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnAuthorsTheBooksMin.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnAuthorsTheBooksMin.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnAuthorsTheBooksMin.ForeColor = System.Drawing.Color.White;
            this.btnAuthorsTheBooksMin.IndicateFocus = true;
            this.btnAuthorsTheBooksMin.Location = new System.Drawing.Point(674, 105);
            this.btnAuthorsTheBooksMin.Name = "btnAuthorsTheBooksMin";
            this.btnAuthorsTheBooksMin.Size = new System.Drawing.Size(249, 45);
            this.btnAuthorsTheBooksMin.TabIndex = 19;
            this.btnAuthorsTheBooksMin.Text = "عرض الاقل مؤلفين تأليفاً";
            this.btnAuthorsTheBooksMin.Click += new System.EventHandler(this.btnAuthorsTheBooksMin_Click);
            // 
            // btnBookCopiesMin
            // 
            this.btnBookCopiesMin.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBookCopiesMin.BackColor = System.Drawing.Color.Transparent;
            this.btnBookCopiesMin.BorderRadius = 21;
            this.btnBookCopiesMin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookCopiesMin.CustomizableEdges.TopRight = false;
            this.btnBookCopiesMin.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBookCopiesMin.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBookCopiesMin.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBookCopiesMin.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBookCopiesMin.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnBookCopiesMin.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBookCopiesMin.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnBookCopiesMin.ForeColor = System.Drawing.Color.White;
            this.btnBookCopiesMin.IndicateFocus = true;
            this.btnBookCopiesMin.Location = new System.Drawing.Point(208, 54);
            this.btnBookCopiesMin.Name = "btnBookCopiesMin";
            this.btnBookCopiesMin.Size = new System.Drawing.Size(232, 45);
            this.btnBookCopiesMin.TabIndex = 18;
            this.btnBookCopiesMin.Text = "عرض الاقل نسخ للكتب";
            this.btnBookCopiesMin.Click += new System.EventHandler(this.btnBookCopiesMin_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Controls.Add(this.btnBooksCopiesFreeSpace);
            this.flowLayoutPanel1.Controls.Add(this.btnBooksCopiesBorrowed);
            this.flowLayoutPanel1.Controls.Add(this.btnBooksCopiesTheLate);
            this.flowLayoutPanel1.Controls.Add(this.btnBookCopyMaxReservation);
            this.flowLayoutPanel1.Controls.Add(this.btnBookCopiesMax);
            this.flowLayoutPanel1.Controls.Add(this.btnAuthorsTheBooksMax);
            this.flowLayoutPanel1.Controls.Add(this.btnBookCopiesMin);
            this.flowLayoutPanel1.Controls.Add(this.btnAuthorsTheBooksMin);
            this.flowLayoutPanel1.Controls.Add(this.btnBookCopyMinReservation);
            this.flowLayoutPanel1.Controls.Add(this.btnLoginsToSystem);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(26, 42);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(926, 171);
            this.flowLayoutPanel1.TabIndex = 20;
            // 
            // btnBookCopyMinReservation
            // 
            this.btnBookCopyMinReservation.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBookCopyMinReservation.BackColor = System.Drawing.Color.Transparent;
            this.btnBookCopyMinReservation.BorderRadius = 21;
            this.btnBookCopyMinReservation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookCopyMinReservation.CustomizableEdges.TopRight = false;
            this.btnBookCopyMinReservation.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBookCopyMinReservation.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBookCopyMinReservation.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBookCopyMinReservation.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBookCopyMinReservation.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnBookCopyMinReservation.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnBookCopyMinReservation.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnBookCopyMinReservation.ForeColor = System.Drawing.Color.White;
            this.btnBookCopyMinReservation.IndicateFocus = true;
            this.btnBookCopyMinReservation.Location = new System.Drawing.Point(446, 105);
            this.btnBookCopyMinReservation.Name = "btnBookCopyMinReservation";
            this.btnBookCopyMinReservation.Size = new System.Drawing.Size(222, 45);
            this.btnBookCopyMinReservation.TabIndex = 20;
            this.btnBookCopyMinReservation.Text = "عرض النسخ الاقل حجزاً";
            this.btnBookCopyMinReservation.Click += new System.EventHandler(this.btnBookCopyMinReservation_Click);
            // 
            // btnLoginsToSystem
            // 
            this.btnLoginsToSystem.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnLoginsToSystem.BackColor = System.Drawing.Color.Transparent;
            this.btnLoginsToSystem.BorderRadius = 21;
            this.btnLoginsToSystem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLoginsToSystem.CustomizableEdges.TopRight = false;
            this.btnLoginsToSystem.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnLoginsToSystem.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnLoginsToSystem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnLoginsToSystem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnLoginsToSystem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.btnLoginsToSystem.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnLoginsToSystem.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.btnLoginsToSystem.ForeColor = System.Drawing.Color.White;
            this.btnLoginsToSystem.IndicateFocus = true;
            this.btnLoginsToSystem.Location = new System.Drawing.Point(116, 105);
            this.btnLoginsToSystem.Name = "btnLoginsToSystem";
            this.btnLoginsToSystem.Size = new System.Drawing.Size(324, 45);
            this.btnLoginsToSystem.TabIndex = 21;
            this.btnLoginsToSystem.Text = "عرض تسجيلات الدخول الى النظام";
            this.btnLoginsToSystem.Click += new System.EventHandler(this.btnLoginsToSystem_Click);
            // 
            // frmReportsManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(978, 630);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.dgvReports);
            this.Controls.Add(this.guna2Separator1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmReportsManager";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvReports)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvReports;
        private Guna.UI2.WinForms.Guna2Button btnBooksCopiesFreeSpace;
        private Guna.UI2.WinForms.Guna2Button btnBooksCopiesBorrowed;
        private Guna.UI2.WinForms.Guna2Button btnBooksCopiesTheLate;
        private Guna.UI2.WinForms.Guna2Button btnBookCopyMaxReservation;
        private Guna.UI2.WinForms.Guna2Button btnBookCopiesMax;
        private Guna.UI2.WinForms.Guna2Button btnAuthorsTheBooksMax;
        private Guna.UI2.WinForms.Guna2Button btnAuthorsTheBooksMin;
        private Guna.UI2.WinForms.Guna2Button btnBookCopiesMin;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private Guna.UI2.WinForms.Guna2Button btnBookCopyMinReservation;
        private Guna.UI2.WinForms.Guna2Button btnLoginsToSystem;
    }
}