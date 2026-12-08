namespace HighlandsCoffee.Models
{
    public class ChiTietHoaDon
    {
        public int MaCTHD { get; set; }
        public int MaHD { get; set; }
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public string KichCo { get; set; } = "M";
        public int SoLuong { get; set; } = 1;
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
        public string GhiChu { get; set; } = string.Empty;
    }
}
