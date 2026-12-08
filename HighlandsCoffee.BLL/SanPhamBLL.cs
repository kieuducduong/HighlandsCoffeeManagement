using System.Data;
using HighlandsCoffee.DAL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.BLL
{
    public class SanPhamBLL
    {
        private readonly SanPhamDAL dal = new SanPhamDAL();

        public DataTable LayTatCaSanPham() => dal.GetAllSanPham();
        public DataTable LayTheoDanhMuc(int maDM) => dal.GetSanPhamTheoDanhMuc(maDM);
        public DataTable TimKiem(string kw, int maDM = 0) => dal.TimKiemSanPham(kw.Trim(), maDM);

        public (bool Success, string Message) ThemSanPham(SanPham sp)
        {
            if (string.IsNullOrWhiteSpace(sp.TenSP))
                return (false, "Tên sản phẩm không được để trống!");
            if (sp.MaDM <= 0)
                return (false, "Vui lòng chọn danh mục đồ uống!");
            if (sp.DonGia <= 0)
                return (false, "Đơn giá phải lớn hơn 0!");
            return dal.InsertSanPham(sp)
                ? (true, "Thêm sản phẩm mới thành công!")
                : (false, "Thêm sản phẩm thất bại.");
        }

        public (bool Success, string Message) SuaSanPham(SanPham sp)
        {
            if (sp.MaSP <= 0)
                return (false, "Vui lòng chọn sản phẩm cần sửa!");
            if (string.IsNullOrWhiteSpace(sp.TenSP))
                return (false, "Tên sản phẩm không được để trống!");
            if (sp.MaDM <= 0)
                return (false, "Vui lòng chọn danh mục đồ uống!");
            if (sp.DonGia <= 0)
                return (false, "Đơn giá phải lớn hơn 0!");
            return dal.UpdateSanPham(sp)
                ? (true, "Cập nhật sản phẩm thành công!")
                : (false, "Cập nhật sản phẩm thất bại.");
        }

        public (bool Success, string Message) XoaSanPham(int maSP)
        {
            if (maSP <= 0)
                return (false, "Vui lòng chọn sản phẩm cần xóa!");
            return dal.DeleteSanPham(maSP)
                ? (true, "Xóa sản phẩm thành công!")
                : (false, "Xóa sản phẩm thất bại.");
        }
    }
}
