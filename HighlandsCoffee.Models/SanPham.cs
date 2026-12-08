namespace HighlandsCoffee.Models
{
    public class SanPham
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; } = string.Empty;
        public int MaDM { get; set; }
        public string TenDM { get; set; } = string.Empty;
        public string KichCo { get; set; } = "M";
        public decimal DonGia { get; set; }
        public string MoTa { get; set; } = string.Empty;
        public bool TrangThai { get; set; } = true;
    }
}
