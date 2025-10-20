namespace BooksManagement.Desktop.DefaultSettings
{
    partial class frmDefaultSettingsManager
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDefaultSettingsManager));
            this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
            this.dgvDefaultSettings = new Guna.UI2.WinForms.Guna2DataGridView();
            this.SettingID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DefaultDaysToBorrow = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DefaultPricePreDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateDefaultSettings = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDefaultSettings)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2Separator1
            // 
            this.guna2Separator1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2Separator1.Location = new System.Drawing.Point(23, 143);
            this.guna2Separator1.Name = "guna2Separator1";
            this.guna2Separator1.Size = new System.Drawing.Size(927, 10);
            this.guna2Separator1.TabIndex = 9;
            // 
            // dgvDefaultSettings
            // 
            this.dgvDefaultSettings.AllowUserToAddRows = false;
            this.dgvDefaultSettings.AllowUserToDeleteRows = false;
            this.dgvDefaultSettings.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dgvDefaultSettings.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDefaultSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDefaultSettings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDefaultSettings.ColumnHeadersHeight = 40;
            this.dgvDefaultSettings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvDefaultSettings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SettingID,
            this.DefaultDaysToBorrow,
            this.DefaultPricePreDay});
            this.dgvDefaultSettings.ContextMenuStrip = this.contextMenuStrip1;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(241)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDefaultSettings.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDefaultSettings.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDefaultSettings.Location = new System.Drawing.Point(26, 172);
            this.dgvDefaultSettings.Name = "dgvDefaultSettings";
            this.dgvDefaultSettings.ReadOnly = true;
            this.dgvDefaultSettings.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvDefaultSettings.RowHeadersVisible = false;
            this.dgvDefaultSettings.RowHeadersWidth = 62;
            this.dgvDefaultSettings.RowTemplate.Height = 35;
            this.dgvDefaultSettings.Size = new System.Drawing.Size(931, 345);
            this.dgvDefaultSettings.TabIndex = 13;
            this.dgvDefaultSettings.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvDefaultSettings.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvDefaultSettings.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvDefaultSettings.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvDefaultSettings.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvDefaultSettings.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvDefaultSettings.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDefaultSettings.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(234)))), ((int)(((byte)(237)))));
            this.dgvDefaultSettings.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvDefaultSettings.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDefaultSettings.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvDefaultSettings.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dgvDefaultSettings.ThemeStyle.HeaderStyle.Height = 40;
            this.dgvDefaultSettings.ThemeStyle.ReadOnly = true;
            this.dgvDefaultSettings.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvDefaultSettings.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDefaultSettings.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgvDefaultSettings.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dgvDefaultSettings.ThemeStyle.RowsStyle.Height = 35;
            this.dgvDefaultSettings.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dgvDefaultSettings.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // SettingID
            // 
            this.SettingID.DataPropertyName = "SettingID";
            this.SettingID.HeaderText = "المعرف";
            this.SettingID.Name = "SettingID";
            this.SettingID.ReadOnly = true;
            // 
            // DefaultDaysToBorrow
            // 
            this.DefaultDaysToBorrow.DataPropertyName = "DefaultDaysToBorrow";
            this.DefaultDaysToBorrow.HeaderText = "الإيام الإفتراضية للإستعارة";
            this.DefaultDaysToBorrow.Name = "DefaultDaysToBorrow";
            this.DefaultDaysToBorrow.ReadOnly = true;
            // 
            // DefaultPricePreDay
            // 
            this.DefaultPricePreDay.DataPropertyName = "DefaultPricePreDay";
            this.DefaultPricePreDay.HeaderText = "السعر اليومي الإفتراضي";
            this.DefaultPricePreDay.Name = "DefaultPricePreDay";
            this.DefaultPricePreDay.ReadOnly = true;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateDefaultSettings});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(129, 36);
            // 
            // updateDefaultSettings
            // 
            this.updateDefaultSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(55)))), ((int)(((byte)(89)))));
            this.updateDefaultSettings.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.updateDefaultSettings.ForeColor = System.Drawing.Color.White;
            this.updateDefaultSettings.Image = ((System.Drawing.Image)(resources.GetObject("updateDefaultSettings.Image")));
            this.updateDefaultSettings.Name = "updateDefaultSettings";
            this.updateDefaultSettings.Size = new System.Drawing.Size(128, 32);
            this.updateDefaultSettings.Text = "تعديل";
            this.updateDefaultSettings.Click += new System.EventHandler(this.updateDefaultSettings_Click);
            // 
            // frmDefaultSettingsManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(978, 630);
            this.Controls.Add(this.dgvDefaultSettings);
            this.Controls.Add(this.guna2Separator1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmDefaultSettingsManager";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmDefaultSettingsManager_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDefaultSettings)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        public Guna.UI2.WinForms.Guna2Separator guna2Separator1;
        private Guna.UI2.WinForms.Guna2DataGridView dgvDefaultSettings;
        private System.Windows.Forms.DataGridViewTextBoxColumn SettingID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DefaultDaysToBorrow;
        private System.Windows.Forms.DataGridViewTextBoxColumn DefaultPricePreDay;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem updateDefaultSettings;
    }
}