using System.Drawing;
using System.Windows.Forms;

namespace HighlandsCoffee.UI
{
    partial class frmDanhMuc
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Panel pnlInput;
        private Label lblMaDM;
        private TextBox txtMaDM;
        private Label lblTenDM;
        private TextBox txtTenDM;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvDanhMuc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTop = new Panel();
            this.txtTimKiem = new TextBox();
            this.btnTimKiem = new Button();
            this.pnlInput = new Panel();
            this.lblMaDM = new Label();
            this.txtMaDM = new TextBox();
            this.lblTenDM = new Label();
            this.txtTenDM = new TextBox();
            this.lblMoTa = new Label();
            this.txtMoTa = new TextBox();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.dgvDanhMuc = new DataGridView();

            this.pnlTop.SuspendLayout();
            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhMuc)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = Color.White;
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Location = new Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new Size(960, 52);
            this.pnlTop.Controls.Add(this.txtTimKiem);
            this.pnlTop.Controls.Add(this.btnTimKiem);

            this.txtTimKiem.Location = new Point(15, 13);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.PlaceholderText = "Tìm tên danh mục đồ uống...";
            this.txtTimKiem.Size = new Size(280, 27);

            this.btnTimKiem.BackColor = Color.FromArgb(125, 25, 29);
            this.btnTimKiem.FlatStyle = FlatStyle.Flat;
            this.btnTimKiem.ForeColor = Color.White;
            this.btnTimKiem.Location = new Point(305, 12);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new Size(100, 29);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.pnlInput.BackColor = Color.OldLace;
            this.pnlInput.Dock = DockStyle.Top;
            this.pnlInput.Location = new Point(0, 52);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Size = new Size(960, 130);
            this.pnlInput.Controls.Add(this.lblMaDM);
            this.pnlInput.Controls.Add(this.txtMaDM);
            this.pnlInput.Controls.Add(this.lblTenDM);
            this.pnlInput.Controls.Add(this.txtTenDM);
            this.pnlInput.Controls.Add(this.lblMoTa);
            this.pnlInput.Controls.Add(this.txtMoTa);
            this.pnlInput.Controls.Add(this.btnThem);
            this.pnlInput.Controls.Add(this.btnSua);
            this.pnlInput.Controls.Add(this.btnXoa);
            this.pnlInput.Controls.Add(this.btnLamMoi);

            this.lblMaDM.AutoSize = true;
            this.lblMaDM.Location = new Point(15, 18);
            this.lblMaDM.Name = "lblMaDM";
            this.lblMaDM.Text = "Mã DM:";

            this.txtMaDM.Location = new Point(90, 15);
            this.txtMaDM.Name = "txtMaDM";
            this.txtMaDM.ReadOnly = true;
            this.txtMaDM.Size = new Size(80, 27);

            this.lblTenDM.AutoSize = true;
            this.lblTenDM.Location = new Point(195, 18);
            this.lblTenDM.Name = "lblTenDM";
            this.lblTenDM.Text = "Tên danh mục:";

            this.txtTenDM.Location = new Point(305, 15);
            this.txtTenDM.Name = "txtTenDM";
            this.txtTenDM.Size = new Size(260, 27);

            this.lblMoTa.AutoSize = true;
            this.lblMoTa.Location = new Point(15, 55);
            this.lblMoTa.Name = "lblMoTa";
            this.lblMoTa.Text = "Mô tả:";

            this.txtMoTa.Location = new Point(90, 52);
            this.txtMoTa.Name = "txtMoTa";
            this.txtMoTa.Size = new Size(475, 27);

            this.btnThem.BackColor = Color.FromArgb(46, 125, 50);
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.ForeColor = Color.White;
            this.btnThem.Location = new Point(90, 90);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new Size(105, 30);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.BackColor = Color.FromArgb(2, 119, 189);
            this.btnSua.FlatStyle = FlatStyle.Flat;
            this.btnSua.ForeColor = Color.White;
            this.btnSua.Location = new Point(205, 90);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new Size(105, 30);
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.BackColor = Color.FromArgb(183, 28, 28);
            this.btnXoa.FlatStyle = FlatStyle.Flat;
            this.btnXoa.ForeColor = Color.White;
            this.btnXoa.Location = new Point(320, 90);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new Size(90, 30);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.BackColor = Color.Gray;
            this.btnLamMoi.FlatStyle = FlatStyle.Flat;
            this.btnLamMoi.ForeColor = Color.White;
            this.btnLamMoi.Location = new Point(420, 90);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new Size(95, 30);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.dgvDanhMuc.AllowUserToAddRows = false;
            this.dgvDanhMuc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDanhMuc.BackgroundColor = Color.White;
            this.dgvDanhMuc.Dock = DockStyle.Fill;
            this.dgvDanhMuc.Location = new Point(0, 182);
            this.dgvDanhMuc.Name = "dgvDanhMuc";
            this.dgvDanhMuc.ReadOnly = true;
            this.dgvDanhMuc.RowHeadersVisible = false;
            this.dgvDanhMuc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhMuc.Size = new Size(960, 298);
            this.dgvDanhMuc.CellClick += new DataGridViewCellEventHandler(this.dgvDanhMuc_CellClick);

            this.BackColor = Color.OldLace;
            this.ClientSize = new Size(960, 480);
            this.Controls.Add(this.dgvDanhMuc);
            this.Controls.Add(this.pnlInput);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmDanhMuc";
            this.Text = "Quản lý Danh mục Đồ uống";

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhMuc)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
