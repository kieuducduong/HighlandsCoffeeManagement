namespace HighlandsCoffee.Models
{
    public class DanhMuc
    {
        public int MaDM { get; set; }
        public string TenDM { get; set; } = string.Empty;
        public string MoTa { get; set; } = string.Empty;
        public bool TrangThai { get; set; } = true;
    }
}
