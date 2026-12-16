
using System;
using System.Drawing;
using System.Windows.Forms;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.UI
{
    public partial class frmMain : Form
    {
        private Button? btnBanHang;
        private Button? btnDanhMuc;
        private Button? btnSanPham;
        private Button? btnBan;
        private Button? btnDonHang;

        public frmMain()
        {
            InitializeComponent();
            KhoiTaoMenuTV2();
            CapNhatThongTinPhien();
            MoFormCon(new frmBanHang(), "BÁN HÀNG & GỌI MÓN (POS)", "Bán hàng > Gọi món");
        }

        private void CapNhatThongTinPhien()
        {
            string ten = string.IsNullOrWhiteSpace(Session.HoTen) ? "Nhân viên" : Session.HoTen;
            string quyen = string.IsNullOrWhiteSpace(Session.QuyenHan) ? "User" : Session.QuyenHan;
            lblUser.Text = $"Xin chào:\r\n{ten}";
            lblThongTinPhai.Text = $"{ten} ({quyen})";
            lblNgayGio.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }

        private void KhoiTaoMenuTV2()
        {
            btnNhanVien.Click += (s, e) => MoFormCon(new frmNhanVien(), "QUẢN LÝ NHÂN VIÊN & PHÂN QUYỀN", "Hệ thống > Quản lý Nhân viên");
            btnDangXuat.Click += (s, e) =>
            {
                Session.Clear();
                Close();
            };
            btnThoat.Click += (s, e) => Application.Exit();

            btnBanHang = TaoNutSidebar("Bán hàng (POS)", 200);
            btnDanhMuc = TaoNutSidebar("Quản lý Danh mục", 242);
            btnSanPham = TaoNutSidebar("Quản lý Sản phẩm", 284);
            btnBan = TaoNutSidebar("Quản lý Bàn", 326);
            btnDonHang = TaoNutSidebar("Quản lý Đơn hàng", 368);

            btnBanHang.Click += (s, e) => MoFormCon(new frmBanHang(), "BÁN HÀNG & GỌI MÓN (POS)", "Bán hàng > Gọi món");
            btnDanhMuc.Click += (s, e) => MoFormCon(new frmDanhMuc(), "QUẢN LÝ DANH MỤC ĐỒ UỐNG", "Sản phẩm > Danh mục");
            btnSanPham.Click += (s, e) => MoFormCon(new frmSanPham(), "QUẢN LÝ SẢN PHẨM", "Sản phẩm > Danh sách món");
            btnBan.Click += (s, e) => MoFormCon(new frmBan(), "QUẢN LÝ BÀN & KHU VỰC", "Bán hàng > Quản lý Bàn");
            btnDonHang.Click += (s, e) => MoFormCon(new frmDonHang(), "QUẢN LÝ ĐƠN HÀNG & HÓA ĐƠN", "Bán hàng > Đơn hàng");

            btnNhanVien.Location = new Point(10, 410);
            btnPhanQuyen.Visible = false;
            btnKetNoiSQL.Visible = false;
            btnDangXuat.Location = new Point(10, 452);
            btnThoat.Location = new Point(10, 494);

            pnlSidebar.Controls.AddRange(new Control[] { btnBanHang, btnDanhMuc, btnSanPham, btnBan, btnDonHang });
        }

        private Button TaoNutSidebar(string text, int top)
        {
            return new Button
            {
                Text = text,
                Location = new Point(10, top),
                Size = new Size(200, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(145, 40, 44),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
        }

        private void MoFormCon(Form formCon, string tieuDe = "HỆ THỐNG QUẢN LÝ HIGHLANDS COFFEE", string breadcrumb = "Hệ thống")
        {
            pnlNoiDung.Controls.Clear();
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            pnlNoiDung.Controls.Add(formCon);
            lblTieuDeChinh.Text = tieuDe;
            lblBreadcrumb.Text = breadcrumb;
            formCon.Show();
        }

        private void lblBreadcrumb_Click(object sender, EventArgs e)
        {
            MoFormCon(new frmNhanVien(), "QUẢN LÝ NHÂN VIÊN & PHÂN QUYỀN", "Hệ thống > Quản lý Nhân viên");
        }
    }
}
