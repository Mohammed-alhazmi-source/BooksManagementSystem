namespace BooksManagement.Desktop.AuthorsScreensManagement
{
    partial class frmAuthorsManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAuthorsManager));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateAuthor = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteAuthor = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvAuthors = new Guna.UI2.WinForms.Guna2DataGridView();
            this.authorID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.authorName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.authorStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AuthorBooks = new System.Windows.Forms.DataGridViewButtonColumn();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).BeginInit();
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
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateAuthor,
            this.deleteAuthor});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(129, 68);
            // 
            // updateAuthor
            // 
            this.updateAuthor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.updateAuthor.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.updateAuthor.ForeColor = System.Drawing.Color.White;
            this.updateAuthor.Image = ((System.Drawing.Image)(resources.GetObject("updateAuthor.Image")));
            this.updateAuthor.Name = "updateAuthor";
            this.updateAuthor.Size = new System.Drawing.Size(128, 32);
            this.updateAuthor.Text = "تعديل";
            this.updateAuthor.Click += new System.EventHandler(this.updateAuthor_Click);
            // 
            // deleteAuthor
            // 
            this.deleteAuthor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.deleteAuthor.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.deleteAuthor.ForeColor = System.Drawing.Color.White;
            this.deleteAuthor.Image = ((System.Drawing.Image)(resources.GetObject("deleteAuthor.Image")));
            this.deleteAuthor.Name = "deleteAuthor";
            this.deleteAuthor.Size = new System.Drawing.Size(128, 32);
            this.deleteAuthor.Text = "حذف";
            this.deleteAuthor.Click += new System.EventHandler(this.deleteAuthor_Click);
            // 
            // dgvAuthors
            // 
            this.dgvAuthors.AllowUserToAddRows = false;
            this.dgvAuthors.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvAuthors.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvAuthors.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvAuthors.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvAuthors.ColumnHeadersHeight = 40;
            this.dgvAuthors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvAuthors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.authorID,
            this.authorName,
            this.phone,
            this.Email,
            this.authorStatus,
            this.AuthorBooks});
            this.dgvAuthors.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(241)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvAuthors.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvAuthors.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAuthors.Location = new System.Drawing.Point(26, 172);
            this.dgvAuthors.Name = "dgvAuthors";
            this.dgvAuthors.ReadOnly = true;
            this.dgvAuthors.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvAuthors.RowHeadersVisible = false;
            this.dgvAuthors.RowHeadersWidth = 62;
            this.dgvAuthors.RowTemplate.Height = 35;
            this.dgvAuthors.Size = new System.Drawing.Size(931, 345);
            this.dgvAuthors.TabIndex = 11;
            this.dgvAuthors.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAuthors.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvAuthors.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvAuthors.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvAuthors.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvAuthors.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvAuthors.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAuthors.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            this.dgvAuthors.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvAuthors.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAuthors.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvAuthors.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvAuthors.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvAuthors.ThemeStyle.ReadOnly = true;
            this.dgvAuthors.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvAuthors.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvAuthors.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvAuthors.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvAuthors.ThemeStyle.RowsStyle.Height = 35;
            this.dgvAuthors.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvAuthors.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvAuthors.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAuthors_CellContentClick);
            // 
            // authorID
            // 
            this.authorID.DataPropertyName = "معرف المؤلف";
            this.authorID.HeaderText = "معرف المؤلف";
            this.authorID.Name = "authorID";
            this.authorID.ReadOnly = true;
            // 
            // authorName
            // 
            this.authorName.DataPropertyName = "اسم المؤلف";
            this.authorName.HeaderText = "اسم المؤلف";
            this.authorName.Name = "authorName";
            this.authorName.ReadOnly = true;
            // 
            // phone
            // 
            this.phone.DataPropertyName = "رقم الهاتف";
            this.phone.HeaderText = "رقم الهاتف";
            this.phone.Name = "phone";
            this.phone.ReadOnly = true;
            // 
            // Email
            // 
            this.Email.DataPropertyName = "البريد الالكتروني";
            this.Email.HeaderText = "البريد الإلكتروني";
            this.Email.Name = "Email";
            this.Email.ReadOnly = true;
            // 
            // authorStatus
            // 
            this.authorStatus.DataPropertyName = "الحالة";
            this.authorStatus.HeaderText = "الحالة";
            this.authorStatus.Name = "authorStatus";
            this.authorStatus.ReadOnly = true;
            // 
            // AuthorBooks
            // 
            this.AuthorBooks.FillWeight = 80F;
            this.AuthorBooks.HeaderText = "تفاصيل";
            this.AuthorBooks.Name = "AuthorBooks";
            this.AuthorBooks.ReadOnly = true;
            this.AuthorBooks.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.AuthorBooks.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.AuthorBooks.Text = "تفاصيل";
            this.AuthorBooks.UseColumnTextForButtonValue = true;
            // 
            // frmAuthorsManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(978, 630);
            this.Controls.Add(this.dgvAuthors);
            this.MaximizeBox = false;
            this.Name = "frmAuthorsManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAuthorsManager_Load);
            this.Controls.SetChildIndex(this.lblHeaderText, 0);
            this.Controls.SetChildIndex(this.btnAdd, 0);
            this.Controls.SetChildIndex(this.guna2Separator1, 0);
            this.Controls.SetChildIndex(this.dgvAuthors, 0);
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem updateAuthor;
        private System.Windows.Forms.ToolStripMenuItem deleteAuthor;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAuthors;
        private System.Windows.Forms.DataGridViewTextBoxColumn authorID;
        private System.Windows.Forms.DataGridViewTextBoxColumn authorName;
        private System.Windows.Forms.DataGridViewTextBoxColumn phone;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn authorStatus;
        private System.Windows.Forms.DataGridViewButtonColumn AuthorBooks;
    }
}