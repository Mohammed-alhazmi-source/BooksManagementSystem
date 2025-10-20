using BooksManagement.BLL;
using System;
using System.Windows.Forms;

namespace BooksManagement.Desktop.DefaultSettings
{
    public partial class frmUpdateDefaultSettings : Form
    {
        private short _SettingID;
        private SettingsManager Setting;

        public frmUpdateDefaultSettings(short SettingID)
        {
            InitializeComponent();
            _SettingID = SettingID;
        }

        private bool IsFieldsFill()
        {
            if (string.IsNullOrEmpty(txtDefaultDaysToBorrow.Text) || string.IsNullOrEmpty(txtDefaultPricePreDay.Text))
                return true;

            return false;
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!IsFieldsFill())
            {
                if (Setting != null)
                {
                    Setting.DefaultDaysToBorrow = Convert.ToInt16(txtDefaultDaysToBorrow.Text);
                    Setting.DefaultPricePreDay = Convert.ToDecimal(txtDefaultPricePreDay.Text);

                    if (Setting.Save())
                    {
                        using (frmDialogMessage message = new frmDialogMessage("تم التعديل بنجاح"))
                            message.ShowDialog();
                    }

                    else
                    {
                        using (frmDialogMessage message = new frmDialogMessage("علمية التعديل لم تنجح هناك مشكلة"))
                            message.ShowDialog();
                    }
                }
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("لايمكن ترك الحقول فارغة"))
                    message.ShowDialog();
            }
        }

        private void frmUpdateDefaultSettings_Load(object sender, EventArgs e)
        {
            Setting = SettingsManager.Find(_SettingID);

            if (Setting != null)
            {
                txtSettingID.Text = Setting.SettingID.ToString();
                txtDefaultDaysToBorrow.Text = Setting.DefaultDaysToBorrow.ToString();
                txtDefaultPricePreDay.Text = Setting.DefaultPricePreDay.ToString();
            }
            else
            {
                using (frmDialogMessage message = new frmDialogMessage("هناك مشكلة في جلب بيانات الاعدادات الافتراضية"))
                    message.ShowDialog();
                
                this.Close();
            }
        }
    }
}