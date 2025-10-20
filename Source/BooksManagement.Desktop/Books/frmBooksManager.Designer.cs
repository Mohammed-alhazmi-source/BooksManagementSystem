namespace BooksManagement.Desktop.BooksScreensManagement
{
    partial class frmBooksManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBooksManager));
            this.btnAddBook = new System.Windows.Forms.Button();
            this.dgvBooks = new Guna.UI2.WinForms.Guna2DataGridView();
            this.ContextMenu = new Guna.UI2.WinForms.Guna2ContextMenuStrip();
            this.updateBook = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteBook = new System.Windows.Forms.ToolStripMenuItem();
            this.messagedialog = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.bookID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.isbn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.publisherBook = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.categoryID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.additionalDetials = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bookStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.AddBookCopies = new System.Windows.Forms.DataGridViewImageColumn();
            this.BookDetails = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.ContextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAdd
            // 
            this.btnAdd.CheckedState.ImageSize = new System.Drawing.Size(64, 64);
            this.btnAdd.DialogResult = System.Windows.Forms.DialogResult.None;
            this.btnAdd.HoverState.ImageSize = new System.Drawing.Size(58, 58);
            this.btnAdd.ImageFlip = Guna.UI2.WinForms.Enums.FlipOrientation.Normal;
            this.btnAdd.IndicateFocus = true;
            this.btnAdd.PressedState.ImageSize = new System.Drawing.Size(55, 55);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnAddBook
            // 
            this.btnAddBook.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnAddBook.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddBook.ForeColor = System.Drawing.Color.White;
            this.btnAddBook.Location = new System.Drawing.Point(447, 343);
            this.btnAddBook.Name = "btnAddBook";
            this.btnAddBook.Size = new System.Drawing.Size(170, 58);
            this.btnAddBook.TabIndex = 1;
            this.btnAddBook.Text = "إضافة";
            this.btnAddBook.UseVisualStyleBackColor = false;
            // 
            // dgvBooks
            // 
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvBooks.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvBooks.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBooks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvBooks.ColumnHeadersHeight = 40;
            this.dgvBooks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvBooks.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.bookID,
            this.bookTitle,
            this.isbn,
            this.publisherBook,
            this.categoryID,
            this.additionalDetials,
            this.bookStatus,
            this.AddBookCopies,
            this.BookDetails});
            this.dgvBooks.ContextMenuStrip = this.ContextMenu;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(241)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBooks.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvBooks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBooks.Location = new System.Drawing.Point(26, 172);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvBooks.RowHeadersVisible = false;
            this.dgvBooks.RowHeadersWidth = 62;
            this.dgvBooks.RowTemplate.Height = 35;
            this.dgvBooks.Size = new System.Drawing.Size(931, 345);
            this.dgvBooks.TabIndex = 10;
            this.dgvBooks.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBooks.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvBooks.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvBooks.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvBooks.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvBooks.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvBooks.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBooks.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            this.dgvBooks.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvBooks.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBooks.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvBooks.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvBooks.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvBooks.ThemeStyle.ReadOnly = true;
            this.dgvBooks.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvBooks.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBooks.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvBooks.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvBooks.ThemeStyle.RowsStyle.Height = 35;
            this.dgvBooks.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvBooks.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvBooks.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBooks_CellContentClick);
            // 
            // ContextMenu
            // 
            this.ContextMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.ContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateBook,
            this.deleteBook});
            this.ContextMenu.Name = "guna2ContextMenuStrip1";
            this.ContextMenu.RenderStyle.ArrowColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.ContextMenu.RenderStyle.BorderColor = System.Drawing.Color.Gainsboro;
            this.ContextMenu.RenderStyle.ColorTable = null;
            this.ContextMenu.RenderStyle.RoundedEdges = false;
            this.ContextMenu.RenderStyle.SelectionArrowColor = System.Drawing.Color.White;
            this.ContextMenu.RenderStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.ContextMenu.RenderStyle.SelectionForeColor = System.Drawing.Color.WhiteSmoke;
            this.ContextMenu.RenderStyle.SeparatorColor = System.Drawing.Color.GhostWhite;
            this.ContextMenu.RenderStyle.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            this.ContextMenu.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ContextMenu.Size = new System.Drawing.Size(129, 68);
            // 
            // updateBook
            // 
            this.updateBook.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.updateBook.ForeColor = System.Drawing.Color.White;
            this.updateBook.Image = ((System.Drawing.Image)(resources.GetObject("updateBook.Image")));
            this.updateBook.Name = "updateBook";
            this.updateBook.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.updateBook.Size = new System.Drawing.Size(128, 32);
            this.updateBook.Text = "تعديل";
            this.updateBook.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.updateBook.Click += new System.EventHandler(this.updateBook_Click);
            // 
            // deleteBook
            // 
            this.deleteBook.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.deleteBook.ForeColor = System.Drawing.Color.White;
            this.deleteBook.Image = ((System.Drawing.Image)(resources.GetObject("deleteBook.Image")));
            this.deleteBook.Name = "deleteBook";
            this.deleteBook.Size = new System.Drawing.Size(128, 32);
            this.deleteBook.Text = "حذف";
            this.deleteBook.Click += new System.EventHandler(this.deleteBook_Click);
            // 
            // messagedialog
            // 
            this.messagedialog.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OKCancel;
            this.messagedialog.Caption = null;
            this.messagedialog.Icon = Guna.UI2.WinForms.MessageDialogIcon.Question;
            this.messagedialog.Parent = null;
            this.messagedialog.Style = Guna.UI2.WinForms.MessageDialogStyle.Default;
            this.messagedialog.Text = "هل تريد بالفعل حذف الكتاب؟";
            // 
            // bookID
            // 
            this.bookID.DataPropertyName = "معرف الكتاب";
            this.bookID.HeaderText = "معرف الكتاب";
            this.bookID.Name = "bookID";
            this.bookID.ReadOnly = true;
            // 
            // bookTitle
            // 
            this.bookTitle.DataPropertyName = "العنوان";
            this.bookTitle.HeaderText = "العنوان";
            this.bookTitle.Name = "bookTitle";
            this.bookTitle.ReadOnly = true;
            // 
            // isbn
            // 
            this.isbn.DataPropertyName = "ISBN";
            this.isbn.HeaderText = "ISBN";
            this.isbn.Name = "isbn";
            this.isbn.ReadOnly = true;
            // 
            // publisherBook
            // 
            this.publisherBook.DataPropertyName = "تاريخ النشر";
            this.publisherBook.HeaderText = "تاريخ النشر";
            this.publisherBook.Name = "publisherBook";
            this.publisherBook.ReadOnly = true;
            // 
            // categoryID
            // 
            this.categoryID.DataPropertyName = "صنف الكتاب";
            this.categoryID.HeaderText = "صنف الكتاب";
            this.categoryID.Name = "categoryID";
            this.categoryID.ReadOnly = true;
            // 
            // additionalDetials
            // 
            this.additionalDetials.DataPropertyName = "تفاصيل اضافية";
            this.additionalDetials.HeaderText = "تفاصيل اضافية";
            this.additionalDetials.Name = "additionalDetials";
            this.additionalDetials.ReadOnly = true;
            // 
            // bookStatus
            // 
            this.bookStatus.DataPropertyName = "الحالة";
            this.bookStatus.HeaderText = "الحالة";
            this.bookStatus.Name = "bookStatus";
            this.bookStatus.ReadOnly = true;
            // 
            // AddBookCopies
            // 
            this.AddBookCopies.HeaderText = "إضافة نسخ";
            this.AddBookCopies.Image = global::BooksManagement.Desktop.Properties.Resources.books_filled_100px1;
            this.AddBookCopies.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom;
            this.AddBookCopies.Name = "AddBookCopies";
            this.AddBookCopies.ReadOnly = true;
            // 
            // BookDetails
            // 
            this.BookDetails.HeaderText = "تفاصيل الكتاب";
            this.BookDetails.Name = "BookDetails";
            this.BookDetails.ReadOnly = true;
            this.BookDetails.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.BookDetails.Text = "تفاصيل";
            this.BookDetails.UseColumnTextForButtonValue = true;
            // 
            // frmBooksManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(978, 630);
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.btnAddBook);
            this.MaximizeBox = false;
            this.Name = "frmBooksManager";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmBooksManager_Load);
            this.Controls.SetChildIndex(this.lblHeaderText, 0);
            this.Controls.SetChildIndex(this.btnAdd, 0);
            this.Controls.SetChildIndex(this.guna2Separator1, 0);
            this.Controls.SetChildIndex(this.btnAddBook, 0);
            this.Controls.SetChildIndex(this.dgvBooks, 0);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.ContextMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnAddBook;
        private Guna.UI2.WinForms.Guna2ContextMenuStrip ContextMenu;
        private System.Windows.Forms.ToolStripMenuItem updateBook;
        private System.Windows.Forms.ToolStripMenuItem deleteBook;
        private Guna.UI2.WinForms.Guna2MessageDialog messagedialog;
        private Guna.UI2.WinForms.Guna2DataGridView dgvBooks;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookID;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn isbn;
        private System.Windows.Forms.DataGridViewTextBoxColumn publisherBook;
        private System.Windows.Forms.DataGridViewTextBoxColumn categoryID;
        private System.Windows.Forms.DataGridViewTextBoxColumn additionalDetials;
        private System.Windows.Forms.DataGridViewTextBoxColumn bookStatus;
        private System.Windows.Forms.DataGridViewImageColumn AddBookCopies;
        private System.Windows.Forms.DataGridViewButtonColumn BookDetails;
    }
}