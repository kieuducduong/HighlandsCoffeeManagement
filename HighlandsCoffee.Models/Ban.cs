namespace HighlandsCoffee.Models
{
    public class Ban
    {
        public int MaBan { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public string KhuVuc { get; set; } = "Tầng 1";
        public int SoCho { get; set; } = 4;
        public string TrangThaiBan { get; set; } = "Trống";
        public bool TrangThai { get; set; } = true;
    }
}
