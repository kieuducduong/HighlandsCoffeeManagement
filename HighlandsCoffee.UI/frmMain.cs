using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HighlandsCoffee.UI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
            MoFormCon(new frmNhanVien());
        }
        private void MoFormCon(Form formCon)
        {
            pnlNoiDung.Controls.Clear();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(formCon);
            formCon.Show();
        }

        private void lblBreadcrumb_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmNhanVien());
        }
    }
}
