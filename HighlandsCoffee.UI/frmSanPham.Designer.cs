using System.Drawing;
using System.Windows.Forms;

namespace HighlandsCoffee.UI
{
    partial class frmSanPham
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private Label lblLoc;
        private ComboBox cboLocDanhMuc;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Panel pnlInput;
        private Label lblMa, lblTen, lblDM, lblSize, lblGia, lblMoTa;
        private TextBox txtMaSP, txtTenSP, txtDonGia, txtMoTa;
        private ComboBox cboDanhMuc, cboKichCo;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private DataGridView dgvSanPham;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new Panel();
            this.lblLoc = new Label();
            this.cboLocDanhMuc = new ComboBox();
            this.txtTimKiem = new TextBox();
            this.btnTimKiem = new Button();
            this.pnlInput = new Panel();
            this.lblMa = new Label();
            this.txtMaSP = new TextBox();
            this.lblTen = new Label();
            this.txtTenSP = new TextBox();
            this.lblDM = new Label();
            this.cboDanhMuc = new ComboBox();
            this.lblSize = new Label();
            this.cboKichCo = new ComboBox();
            this.lblGia = new Label();
            this.txtDonGia = new TextBox();
            this.lblMoTa = new Label();
            this.txtMoTa = new TextBox();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.dgvSanPham = new DataGridView();

            this.pnlTop.SuspendLayout();
            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = Color.White;
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Size = new Size(960, 52);
            this.pnlTop.Controls.Add(this.lblLoc);
            this.pnlTop.Controls.Add(this.cboLocDanhMuc);
            this.pnlTop.Controls.Add(this.txtTimKiem);
            this.pnlTop.Controls.Add(this.btnTimKiem);

            this.lblLoc.AutoSize = true;
            this.lblLoc.Location = new Point(15, 17);
            this.lblLoc.Text = "Lọc danh mục:";

            this.cboLocDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboLocDanhMuc.Location = new Point(110, 13);
            this.cboLocDanhMuc.Size = new Size(180, 27);
            this.cboLocDanhMuc.SelectedIndexChanged += new System.EventHandler(this.cboLocDanhMuc_SelectedIndexChanged);

            this.txtTimKiem.Location = new Point(305, 13);
            this.txtTimKiem.PlaceholderText = "Tìm theo tên sản phẩm...";
            this.txtTimKiem.Size = new Size(250, 27);

            this.btnTimKiem.BackColor = Color.FromArgb(125, 25, 29);
            this.btnTimKiem.FlatStyle = FlatStyle.Flat;
            this.btnTimKiem.ForeColor = Color.White;
            this.btnTimKiem.Location = new Point(565, 12);
            this.btnTimKiem.Size = new Size(100, 29);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.pnlInput.BackColor = Color.OldLace;
            this.pnlInput.Dock = DockStyle.Top;
            this.pnlInput.Size = new Size(960, 160);
            this.pnlInput.Controls.AddRange(new Control[]
            {
                this.lblMa, this.txtMaSP, this.lblTen, this.txtTenSP, this.lblDM, this.cboDanhMuc,
                this.lblSize, this.cboKichCo, this.lblGia, this.txtDonGia, this.lblMoTa, this.txtMoTa,
                this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi
            });

            this.lblMa.AutoSize = true;
            this.lblMa.Location = new Point(15, 18);
            this.lblMa.Text = "Mã SP:";

            this.txtMaSP.Location = new Point(95, 15);
            this.txtMaSP.ReadOnly = true;
            this.txtMaSP.Size = new Size(80, 27);

            this.lblTen.AutoSize = true;
            this.lblTen.Location = new Point(195, 18);
            this.lblTen.Text = "Tên sản phẩm:";

            this.txtTenSP.Location = new Point(295, 15);
            this.txtTenSP.Size = new Size(240, 27);

            this.lblDM.AutoSize = true;
            this.lblDM.Location = new Point(555, 18);
            this.lblDM.Text = "Danh mục:";

            this.cboDanhMuc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboDanhMuc.Location = new Point(630, 15);
            this.cboDanhMuc.Size = new Size(200, 27);

            this.lblSize.AutoSize = true;
            this.lblSize.Location = new Point(15, 55);
            this.lblSize.Text = "Kích cỡ:";

            this.cboKichCo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboKichCo.Items.AddRange(new object[] { "S", "M", "L" });
            this.cboKichCo.Location = new Point(95, 52);
            this.cboKichCo.Size = new Size(80, 27);

            this.lblGia.AutoSize = true;
            this.lblGia.Location = new Point(195, 55);
            this.lblGia.Text = "Đơn giá (VNĐ):";

            this.txtDonGia.Location = new Point(295, 52);
            this.txtDonGia.Size = new Size(150, 27);

            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Location = new Point(465, 55);
            this.lblMoTa.Text = "Mô tả:";

            this.txtMoTa.Location = new Point(515, 52);
            this.txtMoTa.Size = new Size(315, 27);

            this.btnThem.BackColor = Color.FromArgb(46, 125, 50);
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.ForeColor = Color.White;
            this.btnThem.Location = new Point(95, 102);
            this.btnThem.Size = new Size(105, 32);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.BackColor = Color.FromArgb(2, 119, 189);
            this.btnSua.FlatStyle = FlatStyle.Flat;
            this.btnSua.ForeColor = Color.White;
            this.btnSua.Location = new Point(210, 102);
            this.btnSua.Size = new Size(105, 32);
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.BackColor = Color.FromArgb(183, 28, 28);
            this.btnXoa.FlatStyle = FlatStyle.Flat;
            this.btnXoa.ForeColor = Color.White;
            this.btnXoa.Location = new Point(325, 102);
            this.btnXoa.Size = new Size(90, 32);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.BackColor = Color.Gray;
            this.btnLamMoi.FlatStyle = FlatStyle.Flat;
            this.btnLamMoi.ForeColor = Color.White;
            this.btnLamMoi.Location = new Point(425, 102);
            this.btnLamMoi.Size = new Size(95, 32);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanPham.BackgroundColor = Color.White;
            this.dgvSanPham.Dock = DockStyle.Fill;
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersVisible = false;
            this.dgvSanPham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.CellClick += new DataGridViewCellEventHandler(this.dgvSanPham_CellClick);

            this.BackColor = Color.OldLace;
            this.ClientSize = new Size(960, 500);
            this.Controls.Add(this.dgvSanPham);
            this.Controls.Add(this.pnlInput);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmSanPham";
            this.Text = "Quản lý Sản phẩm";

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
