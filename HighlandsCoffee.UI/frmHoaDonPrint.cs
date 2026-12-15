using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.UI
{
    public partial class frmHoaDonPrint : Form
    {
        public frmHoaDonPrint(HoaDon hd, List<ChiTietHoaDon> items, decimal khachDua = 0)
        {
            InitializeComponent();
            var sb = new StringBuilder();
            sb.AppendLine("==========================================");
            sb.AppendLine("           HIGHLANDS COFFEE               ");
            sb.AppendLine("       HÓA ĐƠN THANH TOÁN BÁN HÀNG       ");
            sb.AppendLine("==========================================");
            sb.AppendLine($"Mã hóa đơn : #{hd.MaHD}");
            sb.AppendLine($"Bàn        : {(string.IsNullOrEmpty(hd.TenBan) ? "Mang về" : hd.TenBan)}");
            sb.AppendLine($"Nhân viên  : {(string.IsNullOrEmpty(hd.TenNV) ? Session.HoTen : hd.TenNV)}");
            sb.AppendLine($"Ngày lập   : {hd.NgayLap:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Thanh toán : {hd.PhuongThucTT}");
            sb.AppendLine("------------------------------------------");
            sb.AppendLine(string.Format("{0,-20} {1,4} {2,14}", "Tên món", "SL", "Thành tiền"));
            sb.AppendLine("------------------------------------------");
            foreach (var item in items)
            {
                string ten = item.TenSP.Length > 19 ? item.TenSP.Substring(0, 19) : item.TenSP;
                sb.AppendLine(string.Format("{0,-20} {1,4} {2,14:N0}", ten, item.SoLuong, item.ThanhTien));
            }
            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"Tạm tính   : {hd.TamTinh,26:N0} đ");
            sb.AppendLine($"Giảm giá   : {hd.GiamGia,26:N0} đ");
            sb.AppendLine($"TỔNG CỘNG  : {hd.TongTien,26:N0} đ");
            if (khachDua > 0)
            {
                sb.AppendLine($"Khách đưa  : {khachDua,26:N0} đ");
                sb.AppendLine($"Tiền thừa  : {Math.Max(0, khachDua - hd.TongTien),26:N0} đ");
            }
            if (!string.IsNullOrWhiteSpace(hd.GhiChu))
                sb.AppendLine($"Ghi chú    : {hd.GhiChu}");
            sb.AppendLine("==========================================");
            sb.AppendLine("   Cảm ơn quý khách và hẹn gặp lại!       ");
            rtbHoaDon.Text = sb.ToString();
        }

        private void btnDong_Click(object? sender, EventArgs e) => Close();
    }
}
