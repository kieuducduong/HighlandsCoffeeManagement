using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.DAL
{
    public class HoaDonDAL
    {
        public HoaDon? GetHoaDonDangPhucVuTheoBan(int maBan)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT TOP 1 hd.MaHD, hd.MaBan, b.TenBan, hd.MaNV, nv.HoTen AS TenNV,
                                  hd.NgayLap, hd.NgayThanhToan, hd.TamTinh, hd.GiamGia, hd.TongTien,
                                  hd.PhuongThucTT, hd.TrangThai, hd.GhiChu
                           FROM HoaDon hd
                           LEFT JOIN Ban b ON hd.MaBan = b.MaBan
                           LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                           WHERE hd.MaBan = @MaBan AND hd.TrangThai = N'Đang phục vụ'
                           ORDER BY hd.MaHD DESC";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", maBan);
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new HoaDon
                {
                    MaHD = Convert.ToInt32(reader["MaHD"]),
                    MaBan = reader["MaBan"] == DBNull.Value ? null : Convert.ToInt32(reader["MaBan"]),
                    TenBan = reader["TenBan"]?.ToString() ?? string.Empty,
                    MaNV = Convert.ToInt32(reader["MaNV"]),
                    TenNV = reader["TenNV"]?.ToString() ?? string.Empty,
                    NgayLap = Convert.ToDateTime(reader["NgayLap"]),
                    NgayThanhToan = reader["NgayThanhToan"] == DBNull.Value ? null : Convert.ToDateTime(reader["NgayThanhToan"]),
                    TamTinh = Convert.ToDecimal(reader["TamTinh"]),
                    GiamGia = Convert.ToDecimal(reader["GiamGia"]),
                    TongTien = Convert.ToDecimal(reader["TongTien"]),
                    PhuongThucTT = reader["PhuongThucTT"]?.ToString() ?? "Tiền mặt",
                    TrangThai = reader["TrangThai"]?.ToString() ?? "Đang phục vụ",
                    GhiChu = reader["GhiChu"]?.ToString() ?? string.Empty
                };
            }
            return null;
        }

        public List<ChiTietHoaDon> GetChiTietHoaDonList(int maHD)
        {
            var list = new List<ChiTietHoaDon>();
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT ct.MaCTHD, ct.MaHD, ct.MaSP, sp.TenSP, sp.KichCo, ct.SoLuong, ct.DonGia, ct.GhiChu
                           FROM ChiTietHoaDon ct
                           JOIN SanPham sp ON ct.MaSP = sp.MaSP
                           WHERE ct.MaHD = @MaHD
                           ORDER BY ct.MaCTHD";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHD);
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ChiTietHoaDon
                {
                    MaCTHD = Convert.ToInt32(reader["MaCTHD"]),
                    MaHD = Convert.ToInt32(reader["MaHD"]),
                    MaSP = Convert.ToInt32(reader["MaSP"]),
                    TenSP = reader["TenSP"].ToString()!,
                    KichCo = reader["KichCo"].ToString()!,
                    SoLuong = Convert.ToInt32(reader["SoLuong"]),
                    DonGia = Convert.ToDecimal(reader["DonGia"]),
                    GhiChu = reader["GhiChu"]?.ToString() ?? string.Empty
                });
            }
            return list;
        }

        public DataTable GetChiTietHoaDonTable(int maHD)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"SELECT ct.MaCTHD, sp.TenSP, sp.KichCo, ct.SoLuong, ct.DonGia, ct.ThanhTien, ct.GhiChu
                           FROM ChiTietHoaDon ct
                           JOIN SanPham sp ON ct.MaSP = sp.MaSP
                           WHERE ct.MaHD = @MaHD
                           ORDER BY ct.MaCTHD";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", maHD);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetDanhSachHoaDon(DateTime tuNgay, DateTime denNgay, string trangThai = "Tất cả", string keyword = "")
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"SELECT hd.MaHD, ISNULL(b.TenBan, N'Mang về') AS TenBan, nv.HoTen AS NhanVien,
                                  hd.NgayLap, hd.NgayThanhToan, hd.TamTinh, hd.GiamGia, hd.TongTien,
                                  ISNULL(hd.PhuongThucTT, N'') AS PhuongThucTT, hd.TrangThai, ISNULL(hd.GhiChu, N'') AS GhiChu
                           FROM HoaDon hd
                           LEFT JOIN Ban b ON hd.MaBan = b.MaBan
                           LEFT JOIN NhanVien nv ON hd.MaNV = nv.MaNV
                           WHERE hd.NgayLap >= @TuNgay AND hd.NgayLap < @DenNgay
                             AND (@TrangThai = N'Tất cả' OR hd.TrangThai = @TrangThai)
                             AND (@KW = N'' OR CAST(hd.MaHD AS NVARCHAR(20)) LIKE @KWLike OR b.TenBan LIKE @KWLike OR nv.HoTen LIKE @KWLike)
                           ORDER BY hd.MaHD DESC";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
            cmd.Parameters.AddWithValue("@DenNgay", denNgay.Date.AddDays(1));
            cmd.Parameters.AddWithValue("@TrangThai", trangThai);
            cmd.Parameters.AddWithValue("@KW", keyword);
            cmd.Parameters.AddWithValue("@KWLike", "%" + keyword + "%");
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public int LuuOrder(HoaDon hd, List<ChiTietHoaDon> items)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            using SqlTransaction tran = conn.BeginTransaction();
            try
            {
                int maHD = hd.MaHD;
                if (maHD <= 0)
                {
                    string insertHd = @"INSERT INTO HoaDon (MaBan, MaNV, NgayLap, TamTinh, GiamGia, TongTien, PhuongThucTT, TrangThai, GhiChu)
                                        OUTPUT INSERTED.MaHD
                                        VALUES (@MaBan, @MaNV, GETDATE(), @TamTinh, @GiamGia, @TongTien, @PhuongThucTT, N'Đang phục vụ', @GhiChu)";
                    using SqlCommand cmd = new SqlCommand(insertHd, conn, tran);
                    cmd.Parameters.AddWithValue("@MaBan", (object?)hd.MaBan ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaNV", hd.MaNV);
                    cmd.Parameters.AddWithValue("@TamTinh", hd.TamTinh);
                    cmd.Parameters.AddWithValue("@GiamGia", hd.GiamGia);
                    cmd.Parameters.AddWithValue("@TongTien", hd.TongTien);
                    cmd.Parameters.AddWithValue("@PhuongThucTT", hd.PhuongThucTT);
                    cmd.Parameters.AddWithValue("@GhiChu", hd.GhiChu);
                    maHD = Convert.ToInt32(cmd.ExecuteScalar());
                }
                else
                {
                    string updateHd = @"UPDATE HoaDon
                                        SET TamTinh = @TamTinh, GiamGia = @GiamGia, TongTien = @TongTien,
                                            PhuongThucTT = @PhuongThucTT, GhiChu = @GhiChu
                                        WHERE MaHD = @MaHD";
                    using SqlCommand cmd = new SqlCommand(updateHd, conn, tran);
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.Parameters.AddWithValue("@TamTinh", hd.TamTinh);
                    cmd.Parameters.AddWithValue("@GiamGia", hd.GiamGia);
                    cmd.Parameters.AddWithValue("@TongTien", hd.TongTien);
                    cmd.Parameters.AddWithValue("@PhuongThucTT", hd.PhuongThucTT);
                    cmd.Parameters.AddWithValue("@GhiChu", hd.GhiChu);
                    cmd.ExecuteNonQuery();

                    string deleteCt = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD";
                    using SqlCommand delCmd = new SqlCommand(deleteCt, conn, tran);
                    delCmd.Parameters.AddWithValue("@MaHD", maHD);
                    delCmd.ExecuteNonQuery();
                }

                string insertCt = @"INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia, GhiChu)
                                    VALUES (@MaHD, @MaSP, @SoLuong, @DonGia, @GhiChu)";
                foreach (var item in items)
                {
                    using SqlCommand ctCmd = new SqlCommand(insertCt, conn, tran);
                    ctCmd.Parameters.AddWithValue("@MaHD", maHD);
                    ctCmd.Parameters.AddWithValue("@MaSP", item.MaSP);
                    ctCmd.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                    ctCmd.Parameters.AddWithValue("@DonGia", item.DonGia);
                    ctCmd.Parameters.AddWithValue("@GhiChu", item.GhiChu);
                    ctCmd.ExecuteNonQuery();
                }

                if (hd.MaBan.HasValue)
                {
                    string updateBan = "UPDATE Ban SET TrangThaiBan = N'Có khách' WHERE MaBan = @MaBan";
                    using SqlCommand banCmd = new SqlCommand(updateBan, conn, tran);
                    banCmd.Parameters.AddWithValue("@MaBan", hd.MaBan.Value);
                    banCmd.ExecuteNonQuery();
                }

                tran.Commit();
                return maHD;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public bool ThanhToanHoaDon(int maHD, int? maBan, decimal tamTinh, decimal giamGia, decimal tongTien, string phuongThucTT, string ghiChu)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            using SqlTransaction tran = conn.BeginTransaction();
            try
            {
                string sqlHd = @"UPDATE HoaDon
                                 SET NgayThanhToan = GETDATE(),
                                     TamTinh = @TamTinh,
                                     GiamGia = @GiamGia,
                                     TongTien = @TongTien,
                                     PhuongThucTT = @PhuongThucTT,
                                     TrangThai = N'Đã thanh toán',
                                     GhiChu = @GhiChu
                                 WHERE MaHD = @MaHD";
                using SqlCommand cmd = new SqlCommand(sqlHd, conn, tran);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@TamTinh", tamTinh);
                cmd.Parameters.AddWithValue("@GiamGia", giamGia);
                cmd.Parameters.AddWithValue("@TongTien", tongTien);
                cmd.Parameters.AddWithValue("@PhuongThucTT", phuongThucTT);
                cmd.Parameters.AddWithValue("@GhiChu", ghiChu);
                cmd.ExecuteNonQuery();

                if (maBan.HasValue)
                {
                    string sqlBan = "UPDATE Ban SET TrangThaiBan = N'Trống' WHERE MaBan = @MaBan";
                    using SqlCommand banCmd = new SqlCommand(sqlBan, conn, tran);
                    banCmd.Parameters.AddWithValue("@MaBan", maBan.Value);
                    banCmd.ExecuteNonQuery();
                }

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public bool ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            using SqlTransaction tran = conn.BeginTransaction();
            try
            {
                string sqlHd = "UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaHD = @MaHD AND TrangThai = N'Đang phục vụ'";
                using SqlCommand cmd = new SqlCommand(sqlHd, conn, tran);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                cmd.ExecuteNonQuery();

                string sqlCu = "UPDATE Ban SET TrangThaiBan = N'Trống' WHERE MaBan = @MaBanCu";
                using SqlCommand cmdCu = new SqlCommand(sqlCu, conn, tran);
                cmdCu.Parameters.AddWithValue("@MaBanCu", maBanCu);
                cmdCu.ExecuteNonQuery();

                string sqlMoi = "UPDATE Ban SET TrangThaiBan = N'Có khách' WHERE MaBan = @MaBanMoi";
                using SqlCommand cmdMoi = new SqlCommand(sqlMoi, conn, tran);
                cmdMoi.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                cmdMoi.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public bool HuyHoaDon(int maHD)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            using SqlTransaction tran = conn.BeginTransaction();
            try
            {
                int? maBan = null;
                string getBan = "SELECT MaBan FROM HoaDon WHERE MaHD = @MaHD";
                using (SqlCommand getCmd = new SqlCommand(getBan, conn, tran))
                {
                    getCmd.Parameters.AddWithValue("@MaHD", maHD);
                    object? res = getCmd.ExecuteScalar();
                    if (res != null && res != DBNull.Value)
                        maBan = Convert.ToInt32(res);
                }

                string sqlHd = "UPDATE HoaDon SET TrangThai = N'Đã hủy' WHERE MaHD = @MaHD AND TrangThai = N'Đang phục vụ'";
                using SqlCommand cmd = new SqlCommand(sqlHd, conn, tran);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0 && maBan.HasValue)
                {
                    string sqlBan = "UPDATE Ban SET TrangThaiBan = N'Trống' WHERE MaBan = @MaBan";
                    using SqlCommand banCmd = new SqlCommand(sqlBan, conn, tran);
                    banCmd.Parameters.AddWithValue("@MaBan", maBan.Value);
                    banCmd.ExecuteNonQuery();
                }

                tran.Commit();
                return rows > 0;
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }
    }
}
