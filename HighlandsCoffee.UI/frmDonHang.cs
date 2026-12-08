using System;
using System.Windows.Forms;
using HighlandsCoffee.BLL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.UI
{
    public partial class frmDonHang : Form
    {
        private readonly HoaDonBLL bll = new HoaDonBLL();

        public frmDonHang()
        {
            InitializeComponent();
            cboTrangThai.SelectedIndex = 0;
            dtpTuNgay.Value = DateTime.Today.AddDays(-7);
            dtpDenNgay.Value = DateTime.Today;
            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            dgvHoaDon.DataSource = bll.LayDanhSachHoaDon(dtpTuNgay.Value, dtpDenNgay.Value, cboTrangThai.Text, txtTimKiem.Text);
            if (dgvHoaDon.Columns.Contains("MaHD")) dgvHoaDon.Columns["MaHD"].HeaderText = "Mã HĐ";
            if (dgvHoaDon.Columns.Contains("TenBan")) dgvHoaDon.Columns["TenBan"].HeaderText = "Bàn";
            if (dgvHoaDon.Columns.Contains("NhanVien")) dgvHoaDon.Columns["NhanVien"].HeaderText = "Nhân viên";
            if (dgvHoaDon.Columns.Contains("NgayLap")) dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
            if (dgvHoaDon.Columns.Contains("NgayThanhToan")) dgvHoaDon.Columns["NgayThanhToan"].HeaderText = "Thanh toán";
            if (dgvHoaDon.Columns.Contains("TamTinh"))
            {
                dgvHoaDon.Columns["TamTinh"].HeaderText = "Tạm tính";
                dgvHoaDon.Columns["TamTinh"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHoaDon.Columns.Contains("GiamGia"))
            {
                dgvHoaDon.Columns["GiamGia"].HeaderText = "Giảm giá";
                dgvHoaDon.Columns["GiamGia"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHoaDon.Columns.Contains("TongTien"))
            {
                dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }
            if (dgvHoaDon.Columns.Contains("PhuongThucTT")) dgvHoaDon.Columns["PhuongThucTT"].HeaderText = "Hình thức";
            if (dgvHoaDon.Columns.Contains("TrangThai")) dgvHoaDon.Columns["TrangThai"].HeaderText = "Trạng thái";
            if (dgvHoaDon.Columns.Contains("GhiChu")) dgvHoaDon.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int maHD = Convert.ToInt32(dgvHoaDon.Rows[e.RowIndex].Cells["MaHD"].Value);
            dgvChiTiet.DataSource = bll.LayChiTietTable(maHD);
            if (dgvChiTiet.Columns.Contains("MaCTHD")) dgvChiTiet.Columns["MaCTHD"].Visible = false;
            if (dgvChiTiet.Columns.Contains("TenSP")) dgvChiTiet.Columns["TenSP"].HeaderText = "Tên món";
            if (dgvChiTiet.Columns.Contains("KichCo")) dgvChiTiet.Columns["KichCo"].HeaderText = "Size";
            if (dgvChiTiet.Columns.Contains("SoLuong")) dgvChiTiet.Columns["SoLuong"].HeaderText = "SL";
            if (dgvChiTiet.Columns.Contains("DonGia"))
            {
                dgvChiTiet.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvChiTiet.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            }
            if (dgvChiTiet.Columns.Contains("ThanhTien"))
            {
                dgvChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
            if (dgvChiTiet.Columns.Contains("GhiChu")) dgvChiTiet.Columns["GhiChu"].HeaderText = "Ghi chú";
        }

        private void btnLoc_Click(object sender, EventArgs e) => LoadDanhSach();

        private void btnXemHoaDon_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var row = dgvHoaDon.CurrentRow;
            int maHD = Convert.ToInt32(row.Cells["MaHD"].Value);
            var hd = new HoaDon
            {
                MaHD = maHD,
                TenBan = row.Cells["TenBan"].Value?.ToString() ?? "Mang về",
                TenNV = row.Cells["NhanVien"].Value?.ToString() ?? Session.HoTen,
                NgayLap = Convert.ToDateTime(row.Cells["NgayLap"].Value),
                TamTinh = Convert.ToDecimal(row.Cells["TamTinh"].Value),
                GiamGia = Convert.ToDecimal(row.Cells["GiamGia"].Value),
                TongTien = Convert.ToDecimal(row.Cells["TongTien"].Value),
                PhuongThucTT = row.Cells["PhuongThucTT"].Value?.ToString() ?? "Tiền mặt",
                GhiChu = row.Cells["GhiChu"].Value?.ToString() ?? string.Empty
            };
            var items = bll.LayChiTietList(maHD);
            using var frm = new frmHoaDonPrint(hd, items);
            frm.ShowDialog();
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null) return;
            int maHD = Convert.ToInt32(dgvHoaDon.CurrentRow.Cells["MaHD"].Value);
            if (MessageBox.Show($"Bạn chắc chắn muốn hủy đơn #{maHD}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = bll.HuyHoaDon(maHD);
                MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Success) LoadDanhSach();
            }
        }
    }
}
