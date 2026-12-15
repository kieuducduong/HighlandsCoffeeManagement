using System.Drawing;
using System.Windows.Forms;

namespace HighlandsCoffee.UI
{
    partial class frmDonHang
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private Label lblTu, lblDen, lblChiTiet;
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private ComboBox cboTrangThai;
        private TextBox txtTimKiem;
        private Button btnLoc, btnXemHoaDon, btnHuyDon;
        private SplitContainer splitDonHang;
        private DataGridView dgvHoaDon, dgvChiTiet;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new Panel();
            this.lblTu = new Label();
            this.dtpTuNgay = new DateTimePicker();
            this.lblDen = new Label();
            this.dtpDenNgay = new DateTimePicker();
            this.cboTrangThai = new ComboBox();
            this.txtTimKiem = new TextBox();
            this.btnLoc = new Button();
            this.btnXemHoaDon = new Button();
            this.btnHuyDon = new Button();
            this.splitDonHang = new SplitContainer();
            this.dgvHoaDon = new DataGridView();
            this.lblChiTiet = new Label();
            this.dgvChiTiet = new DataGridView();

            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitDonHang)).BeginInit();
            this.splitDonHang.Panel1.SuspendLayout();
            this.splitDonHang.Panel2.SuspendLayout();
            this.splitDonHang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = Color.White;
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Size = new Size(970, 56);
            this.pnlTop.Controls.AddRange(new Control[]
            {
                this.lblTu, this.dtpTuNgay, this.lblDen, this.dtpDenNgay, this.cboTrangThai, this.txtTimKiem,
                this.btnLoc, this.btnXemHoaDon, this.btnHuyDon
            });

            this.lblTu.AutoSize = true;
            this.lblTu.Location = new Point(10, 18);
            this.lblTu.Text = "Từ:";

            this.dtpTuNgay.Format = DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new Point(38, 14);
            this.dtpTuNgay.Size = new Size(125, 27);

            this.lblDen.AutoSize = true;
            this.lblDen.Location = new Point(170, 18);
            this.lblDen.Text = "Đến:";

            this.dtpDenNgay.Format = DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new Point(205, 14);
            this.dtpDenNgay.Size = new Size(125, 27);

            this.cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang phục vụ", "Đã thanh toán", "Đã hủy" });
            this.cboTrangThai.Location = new Point(340, 14);
            this.cboTrangThai.Size = new Size(135, 27);

            this.txtTimKiem.Location = new Point(485, 14);
            this.txtTimKiem.PlaceholderText = "Mã HĐ, bàn, nhân viên...";
            this.txtTimKiem.Size = new Size(165, 27);

            this.btnLoc.BackColor = Color.FromArgb(125, 25, 29);
            this.btnLoc.FlatStyle = FlatStyle.Flat;
            this.btnLoc.ForeColor = Color.White;
            this.btnLoc.Location = new Point(660, 13);
            this.btnLoc.Size = new Size(85, 29);
            this.btnLoc.Text = "Lọc đơn";
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);

            this.btnXemHoaDon.BackColor = Color.FromArgb(2, 119, 189);
            this.btnXemHoaDon.FlatStyle = FlatStyle.Flat;
            this.btnXemHoaDon.ForeColor = Color.White;
            this.btnXemHoaDon.Location = new Point(755, 13);
            this.btnXemHoaDon.Size = new Size(105, 29);
            this.btnXemHoaDon.Text = "In / Xem HĐ";
            this.btnXemHoaDon.Click += new System.EventHandler(this.btnXemHoaDon_Click);

            this.btnHuyDon.BackColor = Color.FromArgb(183, 28, 28);
            this.btnHuyDon.FlatStyle = FlatStyle.Flat;
            this.btnHuyDon.ForeColor = Color.White;
            this.btnHuyDon.Location = new Point(868, 13);
            this.btnHuyDon.Size = new Size(85, 29);
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.Click += new System.EventHandler(this.btnHuyDon_Click);

            this.splitDonHang.Dock = DockStyle.Fill;
            this.splitDonHang.Orientation = Orientation.Horizontal;
            this.splitDonHang.SplitterDistance = 260;

            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoaDon.BackgroundColor = Color.White;
            this.dgvHoaDon.Dock = DockStyle.Fill;
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.RowHeadersVisible = false;
            this.dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.CellClick += new DataGridViewCellEventHandler(this.dgvHoaDon_CellClick);

            this.lblChiTiet.BackColor = Color.OldLace;
            this.lblChiTiet.Dock = DockStyle.Top;
            this.lblChiTiet.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblChiTiet.Height = 26;
            this.lblChiTiet.Padding = new Padding(8, 4, 0, 0);
            this.lblChiTiet.Text = "Chi tiết món của đơn hàng đang chọn";

            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = Color.White;
            this.dgvChiTiet.Dock = DockStyle.Fill;
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.splitDonHang.Panel1.Controls.Add(this.dgvHoaDon);
            this.splitDonHang.Panel2.Controls.Add(this.dgvChiTiet);
            this.splitDonHang.Panel2.Controls.Add(this.lblChiTiet);

            this.BackColor = Color.OldLace;
            this.ClientSize = new Size(970, 500);
            this.Controls.Add(this.splitDonHang);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmDonHang";
            this.Text = "Quản lý Đơn hàng & Hóa đơn";

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.splitDonHang.Panel1.ResumeLayout(false);
            this.splitDonHang.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitDonHang)).EndInit();
            this.splitDonHang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
