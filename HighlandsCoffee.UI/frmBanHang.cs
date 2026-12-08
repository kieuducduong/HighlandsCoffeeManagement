using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HighlandsCoffee.BLL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.UI
{
    public partial class frmBanHang : Form
    {
        private readonly BanBLL banBll = new BanBLL();
        private readonly DanhMucBLL dmBll = new DanhMucBLL();
        private readonly SanPhamBLL spBll = new SanPhamBLL();
        private readonly HoaDonBLL hdBll = new HoaDonBLL();

        private int selectedMaBan = 0;
        private string selectedTenBan = string.Empty;
        private HoaDon? currentHoaDon = null;
        private List<ChiTietHoaDon> gioHang = new List<ChiTietHoaDon>();
        private bool isLoadingDanhMuc = false;

        public frmBanHang()
        {
            InitializeComponent();
            cboPhuongThuc.SelectedIndex = 0;
            LoadDanhMuc();
            LoadThucDon();
            LoadSoDoBan();
        }

        private void LoadDanhMuc()
        {
            isLoadingDanhMuc = true;
            DataTable dt = dmBll.LayTatCaDanhMuc();
            DataRow all = dt.NewRow();
            all["MaDM"] = 0;
            all["TenDM"] = "-- Tất cả món --";
            dt.Rows.InsertAt(all, 0);

            cboDanhMuc.DataSource = dt;
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";
            isLoadingDanhMuc = false;
        }

        private void LoadThucDon()
        {
            int maDM = cboDanhMuc.SelectedValue != null ? Convert.ToInt32(cboDanhMuc.SelectedValue) : 0;
            string kw = txtTimMon.Text.Trim();
            dgvThucDon.DataSource = string.IsNullOrEmpty(kw) ? spBll.LayTheoDanhMuc(maDM) : spBll.TimKiem(kw, maDM);

            if (dgvThucDon.Columns.Contains("MaDM")) dgvThucDon.Columns["MaDM"].Visible = false;
            if (dgvThucDon.Columns.Contains("MoTa")) dgvThucDon.Columns["MoTa"].Visible = false;
            if (dgvThucDon.Columns.Contains("TenDM")) dgvThucDon.Columns["TenDM"].Visible = false;
            if (dgvThucDon.Columns.Contains("MaSP")) dgvThucDon.Columns["MaSP"].Visible = false;
            if (dgvThucDon.Columns.Contains("TenSP")) dgvThucDon.Columns["TenSP"].HeaderText = "Tên món";
            if (dgvThucDon.Columns.Contains("KichCo")) dgvThucDon.Columns["KichCo"].HeaderText = "Size";
            if (dgvThucDon.Columns.Contains("DonGia"))
            {
                dgvThucDon.Columns["DonGia"].HeaderText = "Giá";
                dgvThucDon.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            }
        }

        private void LoadSoDoBan()
        {
            flpBan.Controls.Clear();
            DataTable dtBan = banBll.LayTatCaBan();

            cboChuyenBan.DataSource = dtBan.Copy();
            cboChuyenBan.DisplayMember = "TenBan";
            cboChuyenBan.ValueMember = "MaBan";

            foreach (DataRow row in dtBan.Rows)
            {
                int maBan = Convert.ToInt32(row["MaBan"]);
                string tenBan = row["TenBan"].ToString()!;
                string trangThai = row["TrangThaiBan"].ToString()!;

                Button btn = new Button
                {
                    Width = 108,
                    Height = 68,
                    Margin = new Padding(5),
                    Text = $"{tenBan}\n({trangThai})",
                    Tag = maBan,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                };

                if (trangThai == "Có khách")
                {
                    btn.BackColor = Color.FromArgb(198, 40, 40);
                    btn.ForeColor = Color.White;
                }
                else if (trangThai == "Đặt trước")
                {
                    btn.BackColor = Color.FromArgb(249, 168, 37);
                    btn.ForeColor = Color.Black;
                }
                else
                {
                    btn.BackColor = Color.FromArgb(232, 245, 233);
                    btn.ForeColor = Color.FromArgb(27, 94, 32);
                }

                if (maBan == selectedMaBan)
                {
                    btn.FlatAppearance.BorderSize = 3;
                    btn.FlatAppearance.BorderColor = Color.Navy;
                }

                btn.Click += (s, e) => ChonBan(maBan, tenBan);
                flpBan.Controls.Add(btn);
            }
        }

        private void ChonBan(int maBan, string tenBan)
        {
            selectedMaBan = maBan;
            selectedTenBan = tenBan;
            currentHoaDon = hdBll.LayHoaDonDangPhucVuTheoBan(maBan);

            if (currentHoaDon != null)
            {
                gioHang = hdBll.LayChiTietList(currentHoaDon.MaHD);
                txtGiamGia.Text = currentHoaDon.GiamGia.ToString("0");
                txtGhiChu.Text = currentHoaDon.GhiChu;
                lblBanDangChon.Text = $"{tenBan} - Đơn #{currentHoaDon.MaHD} (Đang phục vụ)";
            }
            else
            {
                gioHang = new List<ChiTietHoaDon>();
                txtGiamGia.Text = "0";
                txtGhiChu.Clear();
                lblBanDangChon.Text = $"{tenBan} - Đơn mới";
            }

            HienThiGioHang();
            LoadSoDoBan();
        }

        private void HienThiGioHang()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = gioHang.Select(x => new
            {
                x.MaSP,
                TenMon = x.TenSP,
                Size = x.KichCo,
                SL = x.SoLuong,
                DonGia = x.DonGia,
                ThanhTien = x.ThanhTien
            }).ToList();

            if (dgvGioHang.Columns.Contains("MaSP")) dgvGioHang.Columns["MaSP"].Visible = false;
            if (dgvGioHang.Columns.Contains("TenMon")) dgvGioHang.Columns["TenMon"].HeaderText = "Món";
            if (dgvGioHang.Columns.Contains("Size")) dgvGioHang.Columns["Size"].HeaderText = "Size";
            if (dgvGioHang.Columns.Contains("SL")) dgvGioHang.Columns["SL"].HeaderText = "SL";
            if (dgvGioHang.Columns.Contains("DonGia"))
            {
                dgvGioHang.Columns["DonGia"].HeaderText = "Giá";
                dgvGioHang.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            }
            if (dgvGioHang.Columns.Contains("ThanhTien"))
            {
                dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }

            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            decimal tamTinh = gioHang.Sum(x => x.ThanhTien);
            decimal.TryParse(txtGiamGia.Text.Replace(",", "").Trim(), out decimal giamGia);
            if (giamGia < 0) giamGia = 0;
            if (giamGia > tamTinh) giamGia = tamTinh;
            decimal tong = tamTinh - giamGia;

            decimal.TryParse(txtKhachDua.Text.Replace(",", "").Trim(), out decimal khachDua);
            decimal tienThua = Math.Max(0, khachDua - tong);

            lblTamTinh.Text = $"Tạm tính: {tamTinh:N0} đ";
            lblTongTien.Text = $"TỔNG CỘNG: {tong:N0} đ";
            lblTienThua.Text = $"Tiền thừa: {tienThua:N0} đ";
        }

        private void dgvThucDon_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (selectedMaBan <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn ở sơ đồ bên trái trước khi gọi món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvThucDon.Rows[e.RowIndex];
            int maSP = Convert.ToInt32(row.Cells["MaSP"].Value);
            string tenSP = row.Cells["TenSP"].Value.ToString()!;
            string kichCo = row.Cells["KichCo"].Value.ToString()!;
            decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);

            var existing = gioHang.FirstOrDefault(x => x.MaSP == maSP);
            if (existing != null)
            {
                existing.SoLuong++;
            }
            else
            {
                gioHang.Add(new ChiTietHoaDon
                {
                    MaSP = maSP,
                    TenSP = tenSP,
                    KichCo = kichCo,
                    SoLuong = 1,
                    DonGia = donGia
                });
            }
            HienThiGioHang();
        }

        private void btnTangSL_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null) return;
            int maSP = Convert.ToInt32(dgvGioHang.CurrentRow.Cells["MaSP"].Value);
            var item = gioHang.FirstOrDefault(x => x.MaSP == maSP);
            if (item != null) { item.SoLuong++; HienThiGioHang(); }
        }

        private void btnGiamSL_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null) return;
            int maSP = Convert.ToInt32(dgvGioHang.CurrentRow.Cells["MaSP"].Value);
            var item = gioHang.FirstOrDefault(x => x.MaSP == maSP);
            if (item != null)
            {
                item.SoLuong--;
                if (item.SoLuong <= 0) gioHang.Remove(item);
                HienThiGioHang();
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            if (dgvGioHang.CurrentRow == null) return;
            int maSP = Convert.ToInt32(dgvGioHang.CurrentRow.Cells["MaSP"].Value);
            gioHang.RemoveAll(x => x.MaSP == maSP);
            HienThiGioHang();
        }

        private HoaDon BuildHoaDonModel()
        {
            decimal.TryParse(txtGiamGia.Text.Replace(",", "").Trim(), out decimal giamGia);
            return new HoaDon
            {
                MaHD = currentHoaDon?.MaHD ?? 0,
                MaBan = selectedMaBan,
                TenBan = selectedTenBan,
                MaNV = Session.MaNV > 0 ? Session.MaNV : 1,
                TenNV = Session.HoTen,
                GiamGia = giamGia,
                PhuongThucTT = cboPhuongThuc.Text,
                GhiChu = txtGhiChu.Text.Trim()
            };
        }

        private void btnLuuOrder_Click(object sender, EventArgs e)
        {
            if (selectedMaBan <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var hd = BuildHoaDonModel();
            var res = hdBll.LuuOrder(hd, gioHang);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) ChonBan(selectedMaBan, selectedTenBan);
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (selectedMaBan <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            decimal.TryParse(txtGiamGia.Text.Replace(",", "").Trim(), out decimal giamGia);
            decimal.TryParse(txtKhachDua.Text.Replace(",", "").Trim(), out decimal khachDua);

            var hd = BuildHoaDonModel();
            var res = hdBll.ThanhToan(hd, gioHang, giamGia, cboPhuongThuc.Text, txtGhiChu.Text.Trim());
            if (!res.Success)
            {
                MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            hd.MaHD = res.MaHD;
            using (var frmPrint = new frmHoaDonPrint(hd, gioHang, khachDua))
            {
                frmPrint.ShowDialog();
            }

            gioHang.Clear();
            currentHoaDon = null;
            txtKhachDua.Text = "0";
            txtGiamGia.Text = "0";
            txtGhiChu.Clear();
            lblBanDangChon.Text = $"{selectedTenBan} - Đã thanh toán";
            HienThiGioHang();
            LoadSoDoBan();
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            if (currentHoaDon == null || selectedMaBan <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn đang có khách để chuyển!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboChuyenBan.SelectedValue == null) return;
            int maBanMoi = Convert.ToInt32(cboChuyenBan.SelectedValue);
            var res = hdBll.ChuyenBan(currentHoaDon.MaHD, selectedMaBan, maBanMoi);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) ChonBan(maBanMoi, cboChuyenBan.Text);
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            if (currentHoaDon == null)
            {
                gioHang.Clear();
                HienThiGioHang();
                return;
            }
            if (MessageBox.Show($"Bạn chắc chắn muốn hủy đơn #{currentHoaDon.MaHD}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = hdBll.HuyHoaDon(currentHoaDon.MaHD);
                MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Success) ChonBan(selectedMaBan, selectedTenBan);
            }
        }

        private void cboDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!isLoadingDanhMuc) LoadThucDon();
        }

        private void txtTien_TextChanged(object? sender, EventArgs e) => CapNhatTongTien();

        private void txtTimMon_TextChanged(object sender, EventArgs e)
        {
            LoadThucDon();
        }
    }
}
