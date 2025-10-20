using System;
using System.Windows.Forms;

namespace BooksManagement.Desktop
{
    public partial class frmDialogMessage : Form
    {
        string _Message;
        public frmDialogMessage(string message)
        {
            InitializeComponent();
            _Message = message;

            lblMessage.Text = _Message;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}