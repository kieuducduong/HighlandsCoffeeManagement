using System.Drawing;
using System.Windows.Forms;

namespace HighlandsCoffee.UI
{
    partial class frmBanHang
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer splitMain;
        private SplitContainer splitRight;
        private Label lblTitleBan;
        private FlowLayoutPanel flpBan;
        private Panel pnlChuyenBan;
        private Label lblChuyen;
        private ComboBox cboChuyenBan;
        private Button btnChuyenBan;
        private Panel pnlFilter;
        private ComboBox cboDanhMuc;
        private TextBox txtTimMon;
        private DataGridView dgvThucDon;
        private Label lblHint;
        private Label lblBanDangChon;
        private DataGridView dgvGioHang;
        private Panel pnlCartTools;
        private Button btnTangSL, btnGiamSL, btnXoaMon;
        private Panel pnlPay;
        private Label lblTamTinh, lblGiam, lblTongTien, lblPT, lblDua, lblTienThua, lblGC;
        private TextBox txtGiamGia, txtKhachDua, txtGhiChu;
        private ComboBox cboPhuongThuc;
        private Button btnLuuOrder, btnThanhToan, btnHuyDon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitMain = new SplitContainer();
            this.splitRight = new SplitContainer();
            this.lblTitleBan = new Label();
            this.flpBan = new FlowLayoutPanel();
            this.pnlChuyenBan = new Panel();
            this.lblChuyen = new Label();
            this.cboChuyenBan = new ComboBox();
            this.btnChuyenBan = new Button();
            this.pnlFilter = new Panel();
            this.cboDanhMuc = new ComboBox();
            this.txtTimMon = new TextBox();
            this.dgvThucDon = new DataGridView();
            this.lblHint = new Label();
            this.lblBanDangChon = new Label();
            this.dgvGioHang = new DataGridView();
            this.pnlCartTools = new Panel();
            this.btnTangSL = new Button();
            this.btnGiamSL = new Button();
            this.btnXoaMon = new Button();
            this.pnlPay = new Panel();
            this.lblTamTinh = new Label();
            this.lblGiam = new Label();
            this.txtGiamGia = new TextBox();
            this.lblTongTien = new Label();
            this.lblPT = new Label();
            this.cboPhuongThuc = new ComboBox();
            this.lblDua = new Label();
            this.txtKhachDua = new TextBox();
            this.lblTienThua = new Label();
            this.lblGC = new Label();
            this.txtGhiChu = new TextBox();
            this.btnLuuOrder = new Button();
            this.btnThanhToan = new Button();
            this.btnHuyDon = new Button();

            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();
            this.pnlChuyenBan.SuspendLayout();
            this.pnlFilter.SuspendLayout();
            this.pnlCartTools.SuspendLayout();
            this.pnlPay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThucDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.SuspendLayout();

            this.splitMain.Dock = DockStyle.Fill;
            this.splitMain.SplitterDistance = 260;

            this.lblTitleBan.BackColor = Color.FromArgb(125, 25, 29);
            this.lblTitleBan.Dock = DockStyle.Top;
            this.lblTitleBan.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTitleBan.ForeColor = Color.White;
            this.lblTitleBan.Height = 32;
            this.lblTitleBan.Text = "SƠ ĐỒ BÀN (Chọn bàn để gọi món)";
            this.lblTitleBan.TextAlign = ContentAlignment.MiddleCenter;

            this.flpBan.AutoScroll = true;
            this.flpBan.BackColor = Color.OldLace;
            this.flpBan.Dock = DockStyle.Fill;
            this.flpBan.Padding = new Padding(6);

            this.pnlChuyenBan.BackColor = Color.White;
            this.pnlChuyenBan.Dock = DockStyle.Bottom;
            this.pnlChuyenBan.Height = 72;
            this.pnlChuyenBan.Controls.Add(this.lblChuyen);
            this.pnlChuyenBan.Controls.Add(this.cboChuyenBan);
            this.pnlChuyenBan.Controls.Add(this.btnChuyenBan);

            this.lblChuyen.AutoSize = true;
            this.lblChuyen.Location = new Point(8, 6);
            this.lblChuyen.Text = "Chuyển sang bàn:";

            this.cboChuyenBan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboChuyenBan.Location = new Point(8, 28);
            this.cboChuyenBan.Size = new Size(140, 27);

            this.btnChuyenBan.BackColor = Color.FromArgb(2, 119, 189);
            this.btnChuyenBan.FlatStyle = FlatStyle.Flat;
            this.btnChuyenBan.ForeColor = Color.White;
            this.btnChuyenBan.Location = new Point(155, 27);
            this.btnChuyenBan.Size = new Size(85, 29);
            this.btnChuyenBan.Text = "Chuyển";
            this.btnChuyenBan.Click += new System.EventHandler(this.btnChuyenBan_Click);

            this.splitMain.Panel1.Controls.Add(this.flpBan);
            this.splitMain.Panel1.Controls.Add(this.pnlChuyenBan);
            this.splitMain.Panel1.Controls.Add(this.lblTitleBan);

            this.splitRight.Dock = DockStyle.Fill;
            this.splitRight.SplitterDistance = 360;

            this.pnlFilter.BackColor = Color.White;
            this.pnlFilter.Dock = DockStyle.Top;
            this.pnlFilter.Height = 46;
            this.pnlFilter.Controls.Add(this.cboDanhMuc);
            this.pnlFilter.Controls.Add(this.txtTimMon);

            this.cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDanhMuc.Location = new Point(8, 10);
            this.cboDanhMuc.Size = new Size(165, 27);
            this.cboDanhMuc.SelectedIndexChanged += new System.EventHandler(this.cboDanhMuc_SelectedIndexChanged);

            this.txtTimMon.Location = new Point(180, 10);
            this.txtTimMon.PlaceholderText = "Tìm món...";
            this.txtTimMon.Size = new Size(165, 27);
            this.txtTimMon.TextChanged += new System.EventHandler(this.txtTimMon_TextChanged);

            this.dgvThucDon.AllowUserToAddRows = false;
            this.dgvThucDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvThucDon.BackgroundColor = Color.White;
            this.dgvThucDon.Dock = DockStyle.Fill;
            this.dgvThucDon.ReadOnly = true;
            this.dgvThucDon.RowHeadersVisible = false;
            this.dgvThucDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvThucDon.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvThucDon_CellDoubleClick);

            this.lblHint.BackColor = Color.Linen;
            this.lblHint.Dock = DockStyle.Bottom;
            this.lblHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            this.lblHint.Height = 24;
            this.lblHint.Text = "Nhấp đúp vào món để thêm vào đơn hàng";
            this.lblHint.TextAlign = ContentAlignment.MiddleCenter;

            this.splitRight.Panel1.Controls.Add(this.dgvThucDon);
            this.splitRight.Panel1.Controls.Add(this.pnlFilter);
            this.splitRight.Panel1.Controls.Add(this.lblHint);

            this.lblBanDangChon.BackColor = Color.FromArgb(145, 40, 44);
            this.lblBanDangChon.Dock = DockStyle.Top;
            this.lblBanDangChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblBanDangChon.ForeColor = Color.White;
            this.lblBanDangChon.Height = 32;
            this.lblBanDangChon.Text = "Chưa chọn bàn";
            this.lblBanDangChon.TextAlign = ContentAlignment.MiddleCenter;

            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.BackgroundColor = Color.White;
            this.dgvGioHang.Dock = DockStyle.Fill;
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.pnlCartTools.BackColor = Color.Linen;
            this.pnlCartTools.Dock = DockStyle.Bottom;
            this.pnlCartTools.Height = 38;
            this.pnlCartTools.Controls.AddRange(new Control[] { this.btnTangSL, this.btnGiamSL, this.btnXoaMon });

            this.btnTangSL.Location = new Point(8, 5);
            this.btnTangSL.Size = new Size(70, 28);
            this.btnTangSL.Text = "+ SL";
            this.btnTangSL.Click += new System.EventHandler(this.btnTangSL_Click);

            this.btnGiamSL.Location = new Point(84, 5);
            this.btnGiamSL.Size = new Size(70, 28);
            this.btnGiamSL.Text = "- SL";
            this.btnGiamSL.Click += new System.EventHandler(this.btnGiamSL_Click);

            this.btnXoaMon.BackColor = Color.FromArgb(183, 28, 28);
            this.btnXoaMon.FlatStyle = FlatStyle.Flat;
            this.btnXoaMon.ForeColor = Color.White;
            this.btnXoaMon.Location = new Point(160, 5);
            this.btnXoaMon.Size = new Size(90, 28);
            this.btnXoaMon.Text = "Xóa món";
            this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);

            this.pnlPay.BackColor = Color.White;
            this.pnlPay.Dock = DockStyle.Bottom;
            this.pnlPay.Height = 215;
            this.pnlPay.Controls.AddRange(new Control[]
            {
                this.lblTamTinh, this.lblGiam, this.txtGiamGia, this.lblTongTien, this.lblPT, this.cboPhuongThuc,
                this.lblDua, this.txtKhachDua, this.lblTienThua, this.lblGC, this.txtGhiChu,
                this.btnLuuOrder, this.btnThanhToan, this.btnHuyDon
            });

            this.lblTamTinh.AutoSize = true;
            this.lblTamTinh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.lblTamTinh.Location = new Point(8, 8);
            this.lblTamTinh.Text = "Tạm tính: 0 đ";

            this.lblGiam.AutoSize = true;
            this.lblGiam.Location = new Point(8, 36);
            this.lblGiam.Text = "Giảm giá (đ):";

            this.txtGiamGia.Location = new Point(110, 33);
            this.txtGiamGia.Size = new Size(120, 25);
            this.txtGiamGia.Text = "0";
            this.txtGiamGia.TextChanged += new System.EventHandler(this.txtTien_TextChanged);

            this.lblTongTien.AutoSize = true;
            this.lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblTongTien.ForeColor = Color.FromArgb(125, 25, 29);
            this.lblTongTien.Location = new Point(8, 65);
            this.lblTongTien.Text = "TỔNG CỘNG: 0 đ";

            this.lblPT.AutoSize = true;
            this.lblPT.Location = new Point(8, 96);
            this.lblPT.Text = "Thanh toán:";

            this.cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboPhuongThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "QR Pay" });
            this.cboPhuongThuc.Location = new Point(110, 93);
            this.cboPhuongThuc.Size = new Size(140, 25);

            this.lblDua.AutoSize = true;
            this.lblDua.Location = new Point(8, 126);
            this.lblDua.Text = "Khách đưa:";

            this.txtKhachDua.Location = new Point(110, 123);
            this.txtKhachDua.Size = new Size(120, 25);
            this.txtKhachDua.Text = "0";
            this.txtKhachDua.TextChanged += new System.EventHandler(this.txtTien_TextChanged);

            this.lblTienThua.AutoSize = true;
            this.lblTienThua.Location = new Point(238, 126);
            this.lblTienThua.Text = "Tiền thừa: 0 đ";

            this.lblGC.AutoSize = true;
            this.lblGC.Location = new Point(8, 154);
            this.lblGC.Text = "Ghi chú:";

            this.txtGhiChu.Location = new Point(110, 151);
            this.txtGhiChu.Size = new Size(210, 25);

            this.btnLuuOrder.BackColor = Color.FromArgb(2, 119, 189);
            this.btnLuuOrder.FlatStyle = FlatStyle.Flat;
            this.btnLuuOrder.ForeColor = Color.White;
            this.btnLuuOrder.Location = new Point(8, 180);
            this.btnLuuOrder.Size = new Size(95, 30);
            this.btnLuuOrder.Text = "Lưu Order";
            this.btnLuuOrder.Click += new System.EventHandler(this.btnLuuOrder_Click);

            this.btnThanhToan.BackColor = Color.FromArgb(46, 125, 50);
            this.btnThanhToan.FlatStyle = FlatStyle.Flat;
            this.btnThanhToan.ForeColor = Color.White;
            this.btnThanhToan.Location = new Point(110, 180);
            this.btnThanhToan.Size = new Size(130, 30);
            this.btnThanhToan.Text = "Thanh toán & In";
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);

            this.btnHuyDon.BackColor = Color.Gray;
            this.btnHuyDon.FlatStyle = FlatStyle.Flat;
            this.btnHuyDon.ForeColor = Color.White;
            this.btnHuyDon.Location = new Point(246, 180);
            this.btnHuyDon.Size = new Size(76, 30);
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.Click += new System.EventHandler(this.btnHuyDon_Click);

            this.splitRight.Panel2.Controls.Add(this.dgvGioHang);
            this.splitRight.Panel2.Controls.Add(this.pnlCartTools);
            this.splitRight.Panel2.Controls.Add(this.pnlPay);
            this.splitRight.Panel2.Controls.Add(this.lblBanDangChon);

            this.splitMain.Panel2.Controls.Add(this.splitRight);

            this.ClientSize = new Size(980, 520);
            this.Controls.Add(this.splitMain);
            this.Name = "frmBanHang";
            this.Text = "Gọi món & Thanh toán (POS)";

            this.pnlChuyenBan.ResumeLayout(false);
            this.pnlChuyenBan.PerformLayout();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlCartTools.ResumeLayout(false);
            this.pnlPay.ResumeLayout(false);
            this.pnlPay.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
            this.splitRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThucDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
