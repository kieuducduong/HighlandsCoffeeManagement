using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HighlandsCoffee.BLL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.UI
{
    public partial class frmNhanVien : Form
    {
        private readonly NhanVienBLL nvBll = new NhanVienBLL();
        private DataTable dtGoc = new DataTable();
        private bool dangThemMoi = false;
        private int maNVHienTai = 0;

        public frmNhanVien()
        {
            InitializeComponent();
            GanSuKien();
            NapComboBoxLoc();
            TaiDanhSach();
            LamMoiForm();
        }

        private void GanSuKien()
        {
            btnThemMoi.Click += BtnThemMoi_Click;
            btnCapNhat.Click += BtnCapNhat_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLuu.Click += BtnLuu_Click;
            btnLamMoi.Click += (s, e) => { LamMoiForm(); TaiDanhSach(); };
            btnTimKiem.Click += (s, e) => LocVaTim();
            txtTimKiem.TextChanged += (s, e) => LocVaTim();
            cboLocChucVu.SelectedIndexChanged += (s, e) => LocVaTim();
            cboLocTrangThai.SelectedIndexChanged += (s, e) => LocVaTim();
            dgvNhanVien.CellClick += (s, e) => HienThiLenForm();
        }

        private void NapComboBoxLoc()
        {
            cboLocChucVu.Items.Clear();
            cboLocChucVu.Items.AddRange(new object[] { "Tất cả", "Quản trị viên", "Thu ngân", "Pha chế", "Phục vụ" });
            cboLocChucVu.SelectedIndex = 0;

            cboLocTrangThai.Items.Clear();
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang hoạt động", "Ngừng hoạt động" });
            cboLocTrangThai.SelectedIndex = 0;

            cboChucVu.Items.Clear();
            cboChucVu.Items.AddRange(new object[] { "Quản trị viên", "Thu ngân", "Pha chế", "Phục vụ", "Admin", "Staff" });
            cboChucVu.SelectedIndex = 0;
        }

        private void TaiDanhSach()
        {
            try
            {
                dtGoc = nvBll.LayTatCaNhanVien();
                LocVaTim();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private void LocVaTim()
        {
            if (dtGoc.Columns.Count == 0) return;

            string tuKhoa = txtTimKiem.Text.Trim();
            DataTable dtKetQua = string.IsNullOrEmpty(tuKhoa) ? dtGoc.Copy() : nvBll.TimKiem(tuKhoa);

            string cv = cboLocChucVu.Text;
            string tt = cboLocTrangThai.Text;
            var dieuKien = new List<string>();

            if (!string.IsNullOrWhiteSpace(cv) && cv != "Tất cả" && dtKetQua.Columns.Contains("ChucVu"))
                dieuKien.Add($"ChucVu = '{cv.Replace("'", "''")}'");

            if (!string.IsNullOrWhiteSpace(tt) && tt != "Tất cả" && dtKetQua.Columns.Contains("TrangThai"))
                dieuKien.Add($"TrangThai = '{tt.Replace("'", "''")}'");

            dtKetQua.DefaultView.RowFilter = string.Join(" AND ", dieuKien);
            dgvNhanVien.DataSource = dtKetQua;

            if (dgvNhanVien.Columns?["MatKhau"] != null)
                dgvNhanVien.Columns["MatKhau"]!.Visible = false;
        }

        private string LayGiaTriDong(DataGridViewRow row, params string[] tenCot)
        {
            foreach (string col in tenCot)
            {
                if (dgvNhanVien.Columns.Contains(col))
                    return row.Cells[col].Value?.ToString() ?? "";
            }
            return "";
        }

        private void HienThiLenForm()
        {
            if (dgvNhanVien.CurrentRow == null) return;
            var row = dgvNhanVien.CurrentRow;

            string maStr = LayGiaTriDong(row, "MaNV");
            int.TryParse(maStr, out maNVHienTai);

            txtMaNV.Text = maStr;
            txtHoTen.Text = LayGiaTriDong(row, "HoTen");
            txtSDT.Text = LayGiaTriDong(row, "SoDienThoai", "SDT");
            txtEmail.Text = LayGiaTriDong(row, "Email");
            cboChucVu.Text = LayGiaTriDong(row, "ChucVu");
            txtTaiKhoan.Text = LayGiaTriDong(row, "TaiKhoan");
            txtMatKhau.Text = LayGiaTriDong(row, "MatKhau");

            string tt = LayGiaTriDong(row, "TrangThai");
            rdoHoatDong.Checked = string.IsNullOrEmpty(tt) || tt == "Đang hoạt động" || tt == "True" || tt == "1";
            rdoNgungHoatDong.Checked = !rdoHoatDong.Checked;

            dangThemMoi = false;
            txtMaNV.ReadOnly = true;
        }

        private void LamMoiForm()
        {
            maNVHienTai = 0;
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            txtTaiKhoan.Clear();
            txtMatKhau.Clear();
            if (cboChucVu.Items.Count > 0) cboChucVu.SelectedIndex = 0;
            rdoHoatDong.Checked = true;
            dangThemMoi = true;
            txtMaNV.ReadOnly = true;
            txtHoTen.Focus();
        }

        private NhanVien LayNhanVienTuForm()
        {
            return new NhanVien
            {
                MaNV = dangThemMoi ? 0 : maNVHienTai,
                HoTen = txtHoTen.Text.Trim(),
                SoDienThoai = txtSDT.Text.Trim(),
                ChucVu = cboChucVu.Text.Trim(),
                TrangThai = rdoHoatDong.Checked
            };
        }

        private void BtnThemMoi_Click(object? sender, EventArgs e)
        {
            LamMoiForm();
            dangThemMoi = true;
        }

        private void BtnCapNhat_Click(object? sender, EventArgs e)
        {
            if (maNVHienTai <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa trên bảng!");
                return;
            }
            dangThemMoi = false;
            txtHoTen.Focus();
        }

        private void BtnLuu_Click(object? sender, EventArgs e)
        {
            NhanVien nv = LayNhanVienTuForm();
            var kq = dangThemMoi ? nvBll.ThemNhanVien(nv) : nvBll.SuaNhanVien(nv);

            MessageBox.Show(kq.Message);
            if (kq.Success)
            {
                TaiDanhSach();
                LamMoiForm();
            }
        }

        private void BtnXoa_Click(object? sender, EventArgs e)
        {
            if (maNVHienTai <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var kq = nvBll.XoaNhanVien(maNVHienTai);
            MessageBox.Show(kq.Message);
            if (kq.Success)
            {
                TaiDanhSach();
                LamMoiForm();
            }
        }

        private void InitializeComponent()
        {
            txtTimKiem = new TextBox();
            panel1 = new Panel();
            btnTimKiem = new Button();
            cboLocTrangThai = new ComboBox();
            cboLocChucVu = new ComboBox();
            lblLocTrangThai = new Label();
            lblLocChucVu = new Label();
            pnlThongTinNV = new Panel();
            lblThongTinNV = new Label();
            btnLamMoi = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnCapNhat = new Button();
            btnThemMoi = new Button();
            rdoNgungHoatDong = new RadioButton();
            rdoHoatDong = new RadioButton();
            lblTrangThai = new Label();
            txtMatKhau = new TextBox();
            txtTaiKhoan = new TextBox();
            cboChucVu = new ComboBox();
            txtEmail = new TextBox();
            txtSDT = new TextBox();
            txtHoTen = new TextBox();
            txtMaNV = new TextBox();
            lblMatKhau = new Label();
            lblTaiKhoan = new Label();
            lblChucVu = new Label();
            lblEmail = new Label();
            lblSDT = new Label();
            lblHoTen = new Label();
            lblMaNV = new Label();
            lblDanhSach = new Label();
            dgvNhanVien = new DataGridView();
            pnlDanhSach = new Panel();
            panel1.SuspendLayout();
            pnlThongTinNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            pnlDanhSach.SuspendLayout();
            SuspendLayout();
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(12, 14);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tìm kiếm nhân viên...";
            txtTimKiem.Size = new Size(417, 27);
            txtTimKiem.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnTimKiem);
            panel1.Controls.Add(cboLocTrangThai);
            panel1.Controls.Add(cboLocChucVu);
            panel1.Controls.Add(lblLocTrangThai);
            panel1.Controls.Add(lblLocChucVu);
            panel1.Controls.Add(txtTimKiem);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1284, 55);
            panel1.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(929, 13);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 5;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // cboLocTrangThai
            // 
            cboLocTrangThai.FormattingEnabled = true;
            cboLocTrangThai.Location = new Point(756, 14);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(151, 28);
            cboLocTrangThai.TabIndex = 4;
            // 
            // cboLocChucVu
            // 
            cboLocChucVu.FormattingEnabled = true;
            cboLocChucVu.Location = new Point(515, 14);
            cboLocChucVu.Name = "cboLocChucVu";
            cboLocChucVu.Size = new Size(151, 28);
            cboLocChucVu.TabIndex = 3;
            // 
            // lblLocTrangThai
            // 
            lblLocTrangThai.AutoSize = true;
            lblLocTrangThai.Location = new Point(672, 17);
            lblLocTrangThai.Name = "lblLocTrangThai";
            lblLocTrangThai.Size = new Size(78, 20);
            lblLocTrangThai.TabIndex = 2;
            lblLocTrangThai.Text = "Trạng thái:";
            // 
            // lblLocChucVu
            // 
            lblLocChucVu.AutoSize = true;
            lblLocChucVu.Location = new Point(445, 17);
            lblLocChucVu.Name = "lblLocChucVu";
            lblLocChucVu.Size = new Size(64, 20);
            lblLocChucVu.TabIndex = 1;
            lblLocChucVu.Text = "Chức vụ:";
            // 
            // pnlThongTinNV
            // 
            pnlThongTinNV.AutoScroll = true;
            pnlThongTinNV.Controls.Add(lblThongTinNV);
            pnlThongTinNV.Controls.Add(btnLamMoi);
            pnlThongTinNV.Controls.Add(btnLuu);
            pnlThongTinNV.Controls.Add(btnXoa);
            pnlThongTinNV.Controls.Add(btnCapNhat);
            pnlThongTinNV.Controls.Add(btnThemMoi);
            pnlThongTinNV.Controls.Add(rdoNgungHoatDong);
            pnlThongTinNV.Controls.Add(rdoHoatDong);
            pnlThongTinNV.Controls.Add(lblTrangThai);
            pnlThongTinNV.Controls.Add(txtMatKhau);
            pnlThongTinNV.Controls.Add(txtTaiKhoan);
            pnlThongTinNV.Controls.Add(cboChucVu);
            pnlThongTinNV.Controls.Add(txtEmail);
            pnlThongTinNV.Controls.Add(txtSDT);
            pnlThongTinNV.Controls.Add(txtHoTen);
            pnlThongTinNV.Controls.Add(txtMaNV);
            pnlThongTinNV.Controls.Add(lblMatKhau);
            pnlThongTinNV.Controls.Add(lblTaiKhoan);
            pnlThongTinNV.Controls.Add(lblChucVu);
            pnlThongTinNV.Controls.Add(lblEmail);
            pnlThongTinNV.Controls.Add(lblSDT);
            pnlThongTinNV.Controls.Add(lblHoTen);
            pnlThongTinNV.Controls.Add(lblMaNV);
            pnlThongTinNV.Dock = DockStyle.Left;
            pnlThongTinNV.Location = new Point(0, 55);
            pnlThongTinNV.Name = "pnlThongTinNV";
            pnlThongTinNV.Size = new Size(447, 490);
            pnlThongTinNV.TabIndex = 2;
            // 
            // lblThongTinNV
            // 
            lblThongTinNV.AutoSize = true;
            lblThongTinNV.Location = new Point(12, 3);
            lblThongTinNV.Name = "lblThongTinNV";
            lblThongTinNV.Size = new Size(147, 20);
            lblThongTinNV.TabIndex = 21;
            lblThongTinNV.Text = "Thông Tin Nhân Viên";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(335, 456);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 20;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnLuu
            // 
            btnLuu.AutoSize = true;
            btnLuu.BackColor = Color.FromArgb(178, 40, 48);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(275, 456);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(54, 32);
            btnLuu.TabIndex = 19;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.AutoSize = true;
            btnXoa.Location = new Point(212, 456);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(57, 30);
            btnXoa.TabIndex = 18;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(112, 456);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(94, 29);
            btnCapNhat.TabIndex = 17;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.UseVisualStyleBackColor = true;
            // 
            // btnThemMoi
            // 
            btnThemMoi.Location = new Point(12, 456);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.Size = new Size(94, 29);
            btnThemMoi.TabIndex = 16;
            btnThemMoi.Text = "Thêm mới";
            btnThemMoi.UseVisualStyleBackColor = true;
            // 
            // rdoNgungHoatDong
            // 
            rdoNgungHoatDong.AutoSize = true;
            rdoNgungHoatDong.Location = new Point(120, 427);
            rdoNgungHoatDong.Name = "rdoNgungHoatDong";
            rdoNgungHoatDong.Size = new Size(149, 24);
            rdoNgungHoatDong.TabIndex = 15;
            rdoNgungHoatDong.TabStop = true;
            rdoNgungHoatDong.Text = "Ngừng hoạt động";
            rdoNgungHoatDong.UseVisualStyleBackColor = true;
            // 
            // rdoHoatDong
            // 
            rdoHoatDong.AutoSize = true;
            rdoHoatDong.Location = new Point(12, 427);
            rdoHoatDong.Name = "rdoHoatDong";
            rdoHoatDong.Size = new Size(102, 24);
            rdoHoatDong.TabIndex = 14;
            rdoHoatDong.TabStop = true;
            rdoHoatDong.Text = "Hoạt động";
            rdoHoatDong.UseVisualStyleBackColor = true;
            // 
            // lblTrangThai
            // 
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(12, 404);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(75, 20);
            lblTrangThai.TabIndex = 13;
            lblTrangThai.Text = "Trạng thái";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(12, 374);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.Size = new Size(417, 27);
            txtMatKhau.TabIndex = 12;
            // 
            // txtTaiKhoan
            // 
            txtTaiKhoan.Location = new Point(12, 321);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new Size(417, 27);
            txtTaiKhoan.TabIndex = 11;
            // 
            // cboChucVu
            // 
            cboChucVu.Location = new Point(12, 268);
            cboChucVu.Name = "cboChucVu";
            cboChucVu.Size = new Size(417, 28);
            cboChucVu.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 215);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(417, 27);
            txtEmail.TabIndex = 9;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(12, 162);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(417, 27);
            txtSDT.TabIndex = 9;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(12, 109);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(417, 27);
            txtHoTen.TabIndex = 8;
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(12, 56);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(417, 27);
            txtMaNV.TabIndex = 7;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(12, 351);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(70, 20);
            lblMatKhau.TabIndex = 6;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // lblTaiKhoan
            // 
            lblTaiKhoan.AutoSize = true;
            lblTaiKhoan.Location = new Point(12, 298);
            lblTaiKhoan.Name = "lblTaiKhoan";
            lblTaiKhoan.Size = new Size(71, 20);
            lblTaiKhoan.TabIndex = 5;
            lblTaiKhoan.Text = "Tài khoản";
            // 
            // lblChucVu
            // 
            lblChucVu.AutoSize = true;
            lblChucVu.Location = new Point(12, 245);
            lblChucVu.Name = "lblChucVu";
            lblChucVu.Size = new Size(61, 20);
            lblChucVu.TabIndex = 4;
            lblChucVu.Text = "Chức vụ";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(12, 192);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(46, 20);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            // 
            // lblSDT
            // 
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(12, 139);
            lblSDT.Name = "lblSDT";
            lblSDT.Size = new Size(97, 20);
            lblSDT.TabIndex = 2;
            lblSDT.Text = "Số điện thoại";
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(12, 86);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(73, 20);
            lblHoTen.TabIndex = 1;
            lblHoTen.Text = "Họ và tên";
            // 
            // lblMaNV
            // 
            lblMaNV.AutoSize = true;
            lblMaNV.Location = new Point(12, 33);
            lblMaNV.Name = "lblMaNV";
            lblMaNV.Size = new Size(97, 20);
            lblMaNV.TabIndex = 0;
            lblMaNV.Text = "Mã nhân viên";
            // 
            // lblDanhSach
            // 
            lblDanhSach.AutoSize = true;
            lblDanhSach.Dock = DockStyle.Top;
            lblDanhSach.Location = new Point(0, 0);
            lblDanhSach.Name = "lblDanhSach";
            lblDanhSach.Size = new Size(147, 20);
            lblDanhSach.TabIndex = 3;
            lblDanhSach.Text = "Danh sách Nhân viên";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanVien.BackgroundColor = Color.White;
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.Location = new Point(0, 20);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.RowHeadersWidth = 51;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.Size = new Size(837, 470);
            dgvNhanVien.TabIndex = 3;
            // 
            // pnlDanhSach
            // 
            pnlDanhSach.Controls.Add(dgvNhanVien);
            pnlDanhSach.Controls.Add(lblDanhSach);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(447, 55);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Size = new Size(837, 490);
            pnlDanhSach.TabIndex = 4;
            // 
            // frmNhanVien
            // 
            BackColor = Color.OldLace;
            ClientSize = new Size(1284, 545);
            Controls.Add(pnlDanhSach);
            Controls.Add(pnlThongTinNV);
            Controls.Add(panel1);
            Name = "frmNhanVien";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlThongTinNV.ResumeLayout(false);
            pnlThongTinNV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            pnlDanhSach.ResumeLayout(false);
            pnlDanhSach.PerformLayout();
            ResumeLayout(false);
        }

        private TextBox txtTimKiem = null!;
        private Panel panel1 = null!;
        private Button btnTimKiem = null!;
        private ComboBox cboLocTrangThai = null!;
        private ComboBox cboLocChucVu = null!;
        private Label lblLocTrangThai = null!;
        private Label lblLocChucVu = null!;
        private Panel pnlThongTinNV = null!;
        private Label lblThongTinNV = null!;
        private TextBox txtMatKhau = null!;
        private TextBox txtTaiKhoan = null!;
        private ComboBox cboChucVu = null!;
        private TextBox txtEmail = null!;
        private TextBox txtSDT = null!;
        private TextBox txtHoTen = null!;
        private TextBox txtMaNV = null!;
        private Label lblMatKhau = null!;
        private Label lblTaiKhoan = null!;
        private Label lblChucVu = null!;
        private Label lblEmail = null!;
        private Label lblSDT = null!;
        private Label lblHoTen = null!;
        private Label lblMaNV = null!;
        private Button btnLamMoi = null!;
        private Button btnLuu = null!;
        private Button btnXoa = null!;
        private Button btnCapNhat = null!;
        private Button btnThemMoi = null!;
        private RadioButton rdoNgungHoatDong = null!;
        private RadioButton rdoHoatDong = null!;
        private Label lblTrangThai = null!;
        private Label lblDanhSach = null!;
        private DataGridView dgvNhanVien = null!;
        private Panel pnlDanhSach = null!;
    }
}