using System.Data;
using HighlandsCoffee.DAL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.BLL
{
    public class BanBLL
    {
        private readonly BanDAL dal = new BanDAL();

        public DataTable LayTatCaBan() => dal.GetAllBan();
        public DataTable TimKiem(string kw) => dal.TimKiemBan(kw.Trim());

        public (bool Success, string Message) ThemBan(Ban ban)
        {
            if (string.IsNullOrWhiteSpace(ban.TenBan))
                return (false, "Tên bàn không được để trống!");
            if (ban.SoCho <= 0)
                return (false, "Số chỗ ngồi phải lớn hơn 0!");
            return dal.InsertBan(ban)
                ? (true, "Thêm bàn mới thành công!")
                : (false, "Thêm bàn thất bại.");
        }

        public (bool Success, string Message) SuaBan(Ban ban)
        {
            if (ban.MaBan <= 0)
                return (false, "Vui lòng chọn bàn cần sửa!");
            if (string.IsNullOrWhiteSpace(ban.TenBan))
                return (false, "Tên bàn không được để trống!");
            if (ban.SoCho <= 0)
                return (false, "Số chỗ ngồi phải lớn hơn 0!");
            return dal.UpdateBan(ban)
                ? (true, "Cập nhật thông tin bàn thành công!")
                : (false, "Cập nhật bàn thất bại.");
        }

        public bool CapNhatTrangThaiBan(int maBan, string trangThaiBan) => dal.CapNhatTrangThaiBan(maBan, trangThaiBan);

        public (bool Success, string Message) XoaBan(int maBan)
        {
            if (maBan <= 0)
                return (false, "Vui lòng chọn bàn cần xóa!");
            return dal.DeleteBan(maBan)
                ? (true, "Xóa bàn thành công!")
                : (false, "Xóa bàn thất bại.");
        }
    }
}
