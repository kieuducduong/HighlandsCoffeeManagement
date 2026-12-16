using HighlandsCoffee.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace HighlandsCoffee.DAL
{
    public class TaiKhoanDAL
    {
        //Kiem tra dang nhap
        public bool KiemTraDangNhap(string user, string pass)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"
                SELECT
                    tk.TenDangNhap,
                    tk.MaNhanVien AS MaNV,
                    cv.TenChucVu AS QuyenHan,
                    nv.HoTen
                FROM TaiKhoan tk
                JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
                WHERE tk.TenDangNhap = @User
                AND tk.MatKhauHash = @Pass
                AND tk.TrangThai = 1
                AND nv.TrangThai = 1";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@User", user);
            cmd.Parameters.AddWithValue("@Pass", pass);

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                Session.TenDangNhap = reader["TenDangNhap"].ToString()!;
                Session.MaNV = Convert.ToInt32(reader["MaNV"]);
                Session.QuyenHan = reader["QuyenHan"].ToString()!;
                Session.HoTen = reader["HoTen"].ToString()!;

                return true;
            }

            return false;
        }

        //Lay danh sach tai khoan
        public DataTable GetDanhSachTaiKhoan()
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();

            string sql = @"
                SELECT
                    tk.TenDangNhap,
                    nv.HoTen,
                    cv.TenChucVu AS QuyenHan,
                    tk.TrangThai
                FROM TaiKhoan tk
                JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
                JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu";

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        //Them tai khoan
        public bool ThemTaiKhoan(TaiKhoan tk)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"
                INSERT INTO TaiKhoan
                (TenDangNhap, MatKhauHash, MaNhanVien, TrangThai)
                VALUES
                (@User, @Pass, @MaNV, 1)";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@User", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@Pass", tk.MatKhau);
            cmd.Parameters.AddWithValue("@MaNV", tk.MaNV);

            return cmd.ExecuteNonQuery() > 0;
        }

        //Cap nhat trang thai tai khoan
        public bool CapNhatQuyenVaTrangThai(
            string username,
            string quyenMoi,
            bool trangThai)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"
                UPDATE TaiKhoan
                SET TrangThai = @TT
                WHERE TenDangNhap = @User";

            using SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@TT", trangThai);
            cmd.Parameters.AddWithValue("@User", username);

            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
