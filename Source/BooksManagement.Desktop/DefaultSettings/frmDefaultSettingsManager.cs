using BooksManagement.BLL;
using System;
using System.Data;
using System.Windows.Forms;

namespace BooksManagement.Desktop.DefaultSettings
{
    public partial class frmDefaultSettingsManager : Form
    {
        DataView DefaultSettingsView;

        public frmDefaultSettingsManager()
        {
            InitializeComponent();
        }

        private void LoadDefaultSettings()
        {
            DefaultSettingsView = SettingsManager.GetAllSettings().DefaultView;
            dgvDefaultSettings.DataSource = DefaultSettingsView;
        }

        private void frmDefaultSettingsManager_Load(object sender, EventArgs e)
        {
            LoadDefaultSettings();
        }

        private void updateDefaultSettings_Click(object sender, EventArgs e)
        {
            if(dgvDefaultSettings.CurrentCell != null)
            {
                short SettingID = Convert.ToInt16(dgvDefaultSettings.CurrentRow.Cells["SettingID"].Value);
                clsMain.BlurBackground(new frmUpdateDefaultSettings(SettingID));
                LoadDefaultSettings();
            }
        }
    }
}