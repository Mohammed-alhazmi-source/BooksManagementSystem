namespace BooksManagement.Desktop.Borrowing
{
    partial class frmBorrowingManager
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBorrowingManager));
            this.dgvBorrowing = new Guna.UI2.WinForms.Guna2DataGridView();
            this.borrowID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookCopy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.user = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.borrowingDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dueDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ActualReturnDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.borrowStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateborrow = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrowing)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnAdd.HoverState.ImageSize = new System.Drawing.Size(58, 58);
            this.btnAdd.ImageFlip = Guna.UI2.WinForms.Enums.FlipOrientation.Normal;
            this.btnAdd.PressedState.ImageSize = new System.Drawing.Size(55, 55);
            // 
            // dgvBorrowing
            // 
            this.dgvBorrowing.AllowUserToAddRows = false;
            this.dgvBorrowing.AllowUserToDeleteRows = false;
            this.dgvBorrowing.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvBorrowing.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBorrowing.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBorrowing.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBorrowing.ColumnHeadersHeight = 40;
            this.dgvBorrowing.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvBorrowing.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.borrowID,
            this.bookCopy,
            this.bookName,
            this.user,
            this.borrowingDate,
            this.dueDate,
            this.ActualReturnDate,
            this.borrowStatus});
            this.dgvBorrowing.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(241)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBorrowing.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBorrowing.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBorrowing.Location = new System.Drawing.Point(26, 172);
            this.dgvBorrowing.Name = "dgvBorrowing";
            this.dgvBorrowing.ReadOnly = true;
            this.dgvBorrowing.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvBorrowing.RowHeadersVisible = false;
            this.dgvBorrowing.RowHeadersWidth = 62;
            this.dgvBorrowing.RowTemplate.Height = 35;
            this.dgvBorrowing.Size = new System.Drawing.Size(931, 345);
            this.dgvBorrowing.TabIndex = 11;
            this.dgvBorrowing.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBorrowing.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvBorrowing.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvBorrowing.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvBorrowing.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvBorrowing.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvBorrowing.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBorrowing.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            this.dgvBorrowing.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBorrowing.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBorrowing.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBorrowing.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvBorrowing.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvBorrowing.ThemeStyle.ReadOnly = true;
            this.dgvBorrowing.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBorrowing.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBorrowing.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBorrowing.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvBorrowing.ThemeStyle.RowsStyle.Height = 35;
            this.dgvBorrowing.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBorrowing.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // borrowID
            // 
            this.borrowID.DataPropertyName = "BorrowID";
            this.borrowID.HeaderText = "معرف الاستعارة";
            this.borrowID.Name = "borrowID";
            this.borrowID.ReadOnly = true;
            // 
            // bookCopy
            // 
            this.bookCopy.DataPropertyName = "BookCopyID";
            this.bookCopy.HeaderText = "رقم النسخة";
            this.bookCopy.Name = "bookCopy";
            this.bookCopy.ReadOnly = true;
            // 
            // bookName
            // 
            this.bookName.DataPropertyName = "Title";
            this.bookName.HeaderText = "اسم الكتاب";
            this.bookName.Name = "bookName";
            this.bookName.ReadOnly = true;
            // 
            // user
            // 
            this.user.DataPropertyName = "UserName";
            this.user.HeaderText = "مستعير النسخة";
            this.user.Name = "user";
            this.user.ReadOnly = true;
            // 
            // borrowingDate
            // 
            this.borrowingDate.DataPropertyName = "BorrowingDate";
            this.borrowingDate.HeaderText = "تاريخ الاستعارة";
            this.borrowingDate.Name = "borrowingDate";
            this.borrowingDate.ReadOnly = true;
            // 
            // dueDate
            // 
            this.dueDate.DataPropertyName = "DueDate";
            this.dueDate.HeaderText = "تاريخ الارجاع";
            this.dueDate.Name = "dueDate";
            this.dueDate.ReadOnly = true;
            // 
            // ActualReturnDate
            // 
            this.ActualReturnDate.DataPropertyName = "ActualReturnDate";
            this.ActualReturnDate.HeaderText = "التاريخ الفعلي";
            this.ActualReturnDate.Name = "ActualReturnDate";
            this.ActualReturnDate.ReadOnly = true;
            // 
            // borrowStatus
            // 
            this.borrowStatus.DataPropertyName = "BorrowStatus";
            this.borrowStatus.HeaderText = "الحالة";
            this.borrowStatus.Name = "borrowStatus";
            this.borrowStatus.ReadOnly = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateborrow});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 58);
            // 
            // updateborrow
            // 
            this.updateborrow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.updateborrow.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.updateborrow.ForeColor = System.Drawing.Color.White;
            this.updateborrow.Image = ((System.Drawing.Image)(resources.GetObject("updateborrow.Image")));
            this.updateborrow.Name = "updateborrow";
            this.updateborrow.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.updateborrow.Size = new System.Drawing.Size(180, 32);
            this.updateborrow.Text = "تعديل";
            this.updateborrow.Click += new System.EventHandler(this.updateborrow_Click);
            // 
            // frmBorrowingManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(978, 630);
            this.Controls.Add(this.dgvBorrowing);
            this.Name = "frmBorrowingManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmBorrowingManager_Load);
            this.Controls.SetChildIndex(this.lblHeaderText, 0);
            this.Controls.SetChildIndex(this.btnAdd, 0);
            this.Controls.SetChildIndex(this.guna2Separator1, 0);
            this.Controls.SetChildIndex(this.dgvBorrowing, 0);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBorrowing)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2DataGridView dgvBorrowing;
        private System.Windows.Forms.DataGridViewTextBoxColumn borrowID;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookCopy;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookName;
        private System.Windows.Forms.DataGridViewTextBoxColumn user;
        private System.Windows.Forms.DataGridViewTextBoxColumn borrowingDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn dueDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ActualReturnDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn borrowStatus;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem updateborrow;
    }
}