using System.Drawing;
using System.Windows.Forms;

namespace HighlandsCoffee.UI
{
    partial class frmHoaDonPrint
    {
        private System.ComponentModel.IContainer components = null;
        private RichTextBox rtbHoaDon;
        private Button btnDong;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.rtbHoaDon = new RichTextBox();
            this.btnDong = new Button();
            this.SuspendLayout();

            this.rtbHoaDon.BackColor = Color.White;
            this.rtbHoaDon.Dock = DockStyle.Fill;
            this.rtbHoaDon.Font = new Font("Consolas", 10F);
            this.rtbHoaDon.Location = new Point(0, 0);
            this.rtbHoaDon.Name = "rtbHoaDon";
            this.rtbHoaDon.ReadOnly = true;
            this.rtbHoaDon.Size = new Size(440, 522);

            this.btnDong.BackColor = Color.FromArgb(125, 25, 29);
            this.btnDong.Dock = DockStyle.Bottom;
            this.btnDong.FlatStyle = FlatStyle.Flat;
            this.btnDong.ForeColor = Color.White;
            this.btnDong.Location = new Point(0, 522);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new Size(440, 38);
            this.btnDong.Text = "Đóng hóa đơn";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);

            this.ClientSize = new Size(440, 560);
            this.Controls.Add(this.rtbHoaDon);
            this.Controls.Add(this.btnDong);
            this.Name = "frmHoaDonPrint";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Hóa đơn thanh toán - Highlands Coffee";
            this.ResumeLayout(false);
        }
    }
}
