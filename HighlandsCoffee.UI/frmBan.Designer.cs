using System.Drawing;
using System.Windows.Forms;

namespace HighlandsCoffee.UI
{
    partial class frmBan
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlTop;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Panel pnlInput;
        private Label lblMa, lblTen, lblKV, lblCho, lblTT;
        private TextBox txtMaBan, txtTenBan;
        private ComboBox cboKhuVuc, cboTrangThaiBan;
        private NumericUpDown numSoCho;
        private Button btnThem, btnSua, btnXoa, btnLamMoi;
        private DataGridView dgvBan;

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
            this.lblMa = new Label();
            this.txtMaBan = new TextBox();
            this.lblTen = new Label();
            this.txtTenBan = new TextBox();
            this.lblKV = new Label();
            this.cboKhuVuc = new ComboBox();
            this.lblCho = new Label();
            this.numSoCho = new NumericUpDown();
            this.lblTT = new Label();
            this.cboTrangThaiBan = new ComboBox();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();
            this.btnLamMoi = new Button();
            this.dgvBan = new DataGridView();

            this.pnlTop.SuspendLayout();
            this.pnlInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoCho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBan)).BeginInit();
            this.SuspendLayout();

            this.pnlTop.BackColor = Color.White;
            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Size = new Size(960, 52);
            this.pnlTop.Controls.Add(this.txtTimKiem);
            this.pnlTop.Controls.Add(this.btnTimKiem);

            this.txtTimKiem.Location = new Point(15, 13);
            this.txtTimKiem.PlaceholderText = "Tìm tên bàn, khu vực, trạng thái...";
            this.txtTimKiem.Size = new Size(280, 27);

            this.btnTimKiem.BackColor = Color.FromArgb(125, 25, 29);
            this.btnTimKiem.FlatStyle = FlatStyle.Flat;
            this.btnTimKiem.ForeColor = Color.White;
            this.btnTimKiem.Location = new Point(305, 12);
            this.btnTimKiem.Size = new Size(100, 29);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            this.pnlInput.BackColor = Color.OldLace;
            this.pnlInput.Dock = DockStyle.Top;
            this.pnlInput.Size = new Size(960, 145);
            this.pnlInput.Controls.AddRange(new Control[]
            {
                this.lblMa, this.txtMaBan, this.lblTen, this.txtTenBan, this.lblKV, this.cboKhuVuc,
                this.lblCho, this.numSoCho, this.lblTT, this.cboTrangThaiBan,
                this.btnThem, this.btnSua, this.btnXoa, this.btnLamMoi
            });

            this.lblMa.AutoSize = true;
            this.lblMa.Location = new Point(15, 18);
            this.lblMa.Text = "Mã bàn:";

            this.txtMaBan.Location = new Point(90, 15);
            this.txtMaBan.ReadOnly = true;
            this.txtMaBan.Size = new Size(70, 27);

            this.lblTen.AutoSize = true;
            this.lblTen.Location = new Point(180, 18);
            this.lblTen.Text = "Tên bàn:";

            this.txtTenBan.Location = new Point(245, 15);
            this.txtTenBan.Size = new Size(180, 27);

            this.lblKV.AutoSize = true;
            this.lblKV.Location = new Point(445, 18);
            this.lblKV.Text = "Khu vực:";

            this.cboKhuVuc.Items.AddRange(new object[] { "Quầy", "Tầng 1", "Tầng 2", "Sân vườn" });
            this.cboKhuVuc.Location = new Point(510, 15);
            this.cboKhuVuc.Size = new Size(140, 27);

            this.lblCho.AutoSize = true;
            this.lblCho.Location = new Point(15, 55);
            this.lblCho.Text = "Số chỗ:";

            this.numSoCho.Location = new Point(90, 52);
            this.numSoCho.Maximum = 20;
            this.numSoCho.Minimum = 1;
            this.numSoCho.Size = new Size(70, 27);
            this.numSoCho.Value = 4;

            this.lblTT.AutoSize = true;
            this.lblTT.Location = new Point(180, 55);
            this.lblTT.Text = "Trạng thái:";

            this.cboTrangThaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboTrangThaiBan.Items.AddRange(new object[] { "Trống", "Có khách", "Đặt trước" });
            this.cboTrangThaiBan.Location = new Point(255, 52);
            this.cboTrangThaiBan.Size = new Size(170, 27);

            this.btnThem.BackColor = Color.FromArgb(46, 125, 50);
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.ForeColor = Color.White;
            this.btnThem.Location = new Point(90, 96);
            this.btnThem.Size = new Size(105, 32);
            this.btnThem.Text = "Thêm bàn";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnSua.BackColor = Color.FromArgb(2, 119, 189);
            this.btnSua.FlatStyle = FlatStyle.Flat;
            this.btnSua.ForeColor = Color.White;
            this.btnSua.Location = new Point(205, 96);
            this.btnSua.Size = new Size(105, 32);
            this.btnSua.Text = "Cập nhật";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            this.btnXoa.BackColor = Color.FromArgb(183, 28, 28);
            this.btnXoa.FlatStyle = FlatStyle.Flat;
            this.btnXoa.ForeColor = Color.White;
            this.btnXoa.Location = new Point(320, 96);
            this.btnXoa.Size = new Size(90, 32);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            this.btnLamMoi.BackColor = Color.Gray;
            this.btnLamMoi.FlatStyle = FlatStyle.Flat;
            this.btnLamMoi.ForeColor = Color.White;
            this.btnLamMoi.Location = new Point(420, 96);
            this.btnLamMoi.Size = new Size(95, 32);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.dgvBan.AllowUserToAddRows = false;
            this.dgvBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBan.BackgroundColor = Color.White;
            this.dgvBan.Dock = DockStyle.Fill;
            this.dgvBan.ReadOnly = true;
            this.dgvBan.RowHeadersVisible = false;
            this.dgvBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBan.CellClick += new DataGridViewCellEventHandler(this.dgvBan_CellClick);

            this.BackColor = Color.OldLace;
            this.ClientSize = new Size(960, 480);
            this.Controls.Add(this.dgvBan);
            this.Controls.Add(this.pnlInput);
            this.Controls.Add(this.pnlTop);
            this.Name = "frmBan";
            this.Text = "Quản lý Bàn";

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoCho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBan)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
