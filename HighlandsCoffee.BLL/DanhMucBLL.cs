using System.Data;
using HighlandsCoffee.DAL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.BLL
{
    public class DanhMucBLL
    {
        private readonly DanhMucDAL dal = new DanhMucDAL();

        public DataTable LayTatCaDanhMuc() => dal.GetAllDanhMuc();
        public DataTable TimKiem(string kw) => dal.TimKiemDanhMuc(kw.Trim());

        public (bool Success, string Message) ThemDanhMuc(DanhMuc dm)
        {
            if (string.IsNullOrWhiteSpace(dm.TenDM))
                return (false, "Tên danh mục không được để trống!");
            return dal.InsertDanhMuc(dm)
                ? (true, "Thêm danh mục thành công!")
                : (false, "Thêm danh mục thất bại.");
        }

        public (bool Success, string Message) SuaDanhMuc(DanhMuc dm)
        {
            if (dm.MaDM <= 0)
                return (false, "Vui lòng chọn danh mục cần sửa!");
            if (string.IsNullOrWhiteSpace(dm.TenDM))
                return (false, "Tên danh mục không được để trống!");
            return dal.UpdateDanhMuc(dm)
                ? (true, "Cập nhật danh mục thành công!")
                : (false, "Cập nhật danh mục thất bại.");
        }

        public (bool Success, string Message) XoaDanhMuc(int maDM)
        {
            if (maDM <= 0)
                return (false, "Vui lòng chọn danh mục cần xóa!");
            return dal.DeleteDanhMuc(maDM)
                ? (true, "Xóa danh mục thành công!")
                : (false, "Xóa danh mục thất bại.");
        }
    }
}
