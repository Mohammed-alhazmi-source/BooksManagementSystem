using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BooksManagement.Desktop
{
    internal class clsMain
    {
        internal static void BlurBackground(Form Model)
        {
            Form Background = new Form();


            using (Model)
            {
                if (Background == null)
                {
                    Background = new Form();
                }

                Background.StartPosition = FormStartPosition.Manual;
                Background.FormBorderStyle = FormBorderStyle.None;
                Background.Opacity = 0.5d;
                Background.BackColor = Color.Black;
                Background.Size = frmMain.Instance.Size;
                Background.Location = frmMain.Instance.Location;
                Background.ShowInTaskbar = false;
                Background.Show();
                Model.Owner = Background;
                Model.ShowDialog(Background);
                Background.Dispose();
            }
        }

        public static Form FormBackground()
        {
            Form from = new Form();
            from.StartPosition = FormStartPosition.Manual;
            from.FormBorderStyle = FormBorderStyle.None;
            from.BackColor = Color.Black;
            from.Opacity = 0.5d;
            from.Size = frmMain.Instance.Size;
            from.Location = frmMain.Instance.Location;
            from.ShowInTaskbar = false;

            return from;
        }
    }
}