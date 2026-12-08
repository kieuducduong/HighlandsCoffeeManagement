using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using HighlandsCoffee.DAL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.BLL
{
    public class HoaDonBLL
    {
        private readonly HoaDonDAL dal = new HoaDonDAL();

        public HoaDon? LayHoaDonDangPhucVuTheoBan(int maBan) => dal.GetHoaDonDangPhucVuTheoBan(maBan);
        public List<ChiTietHoaDon> LayChiTietList(int maHD) => dal.GetChiTietHoaDonList(maHD);
        public DataTable LayChiTietTable(int maHD) => dal.GetChiTietHoaDonTable(maHD);

        public DataTable LayDanhSachHoaDon(DateTime tuNgay, DateTime denNgay, string trangThai = "Tất cả", string keyword = "")
            => dal.GetDanhSachHoaDon(tuNgay, denNgay, trangThai, keyword.Trim());

        public (bool Success, int MaHD, string Message) LuuOrder(HoaDon hd, List<ChiTietHoaDon> items)
        {
            if (items == null || items.Count == 0)
                return (false, 0, "Vui lòng chọn ít nhất một món trước khi lưu đơn!");
            if (hd.MaNV <= 0)
                hd.MaNV = Session.MaNV > 0 ? Session.MaNV : 1;

            hd.TamTinh = items.Sum(i => i.ThanhTien);
            if (hd.GiamGia < 0) hd.GiamGia = 0;
            if (hd.GiamGia > hd.TamTinh) hd.GiamGia = hd.TamTinh;
            hd.TongTien = hd.TamTinh - hd.GiamGia;

            try
            {
                int maHD = dal.LuuOrder(hd, items);
                return (true, maHD, "Đã lưu đơn hàng thành công!");
            }
            catch (Exception ex)
            {
                return (false, 0, "Lỗi khi lưu đơn hàng: " + ex.Message);
            }
        }

        public (bool Success, int MaHD, string Message) ThanhToan(HoaDon hd, List<ChiTietHoaDon> items, decimal giamGia, string phuongThucTT, string ghiChu)
        {
            if (items == null || items.Count == 0)
                return (false, 0, "Giỏ hàng trống, không thể thanh toán!");

            hd.GiamGia = giamGia < 0 ? 0 : giamGia;
            hd.PhuongThucTT = string.IsNullOrWhiteSpace(phuongThucTT) ? "Tiền mặt" : phuongThucTT;
            hd.GhiChu = ghiChu ?? string.Empty;

            var saveResult = LuuOrder(hd, items);
            if (!saveResult.Success)
                return saveResult;

            try
            {
                bool ok = dal.ThanhToanHoaDon(saveResult.MaHD, hd.MaBan, hd.TamTinh, hd.GiamGia, hd.TongTien, hd.PhuongThucTT, hd.GhiChu);
                return ok
                    ? (true, saveResult.MaHD, $"Thanh toán thành công hóa đơn #{saveResult.MaHD}!")
                    : (false, saveResult.MaHD, "Thanh toán thất bại.");
            }
            catch (Exception ex)
            {
                return (false, saveResult.MaHD, "Lỗi khi thanh toán: " + ex.Message);
            }
        }

        public (bool Success, string Message) ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            if (maHD <= 0) return (false, "Bàn hiện tại chưa có đơn hàng đang phục vụ!");
            if (maBanCu == maBanMoi) return (false, "Vui lòng chọn bàn đích khác bàn hiện tại!");
            try
            {
                return dal.ChuyenBan(maHD, maBanCu, maBanMoi)
                    ? (true, "Chuyển bàn thành công!")
                    : (false, "Chuyển bàn thất bại.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi chuyển bàn: " + ex.Message);
            }
        }

        public (bool Success, string Message) HuyHoaDon(int maHD)
        {
            if (maHD <= 0) return (false, "Vui lòng chọn đơn hàng cần hủy!");
            try
            {
                return dal.HuyHoaDon(maHD)
                    ? (true, $"Đã hủy đơn hàng #{maHD}!")
                    : (false, "Chỉ có thể hủy đơn hàng ở trạng thái 'Đang phục vụ'.");
            }
            catch (Exception ex)
            {
                return (false, "Lỗi khi hủy đơn: " + ex.Message);
            }
        }
    }
}
