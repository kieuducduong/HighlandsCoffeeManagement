using System;

namespace HighlandsCoffee.Models
{
    public class HoaDon
    {
        public int MaHD { get; set; }
        public int? MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public int MaNV { get; set; }
        public string TenNV { get; set; } = string.Empty;
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public DateTime? NgayThanhToan { get; set; }
        public decimal TamTinh { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TongTien { get; set; }
        public string PhuongThucTT { get; set; } = "Tiền mặt";
        public string TrangThai { get; set; } = "Đang phục vụ";
        public string GhiChu { get; set; } = string.Empty;
    }
}
