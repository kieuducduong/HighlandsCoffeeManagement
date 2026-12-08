using System.Data;
using Microsoft.Data.SqlClient;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.DAL
{
    public class SanPhamDAL
    {
        public DataTable GetAllSanPham()
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"SELECT sp.MaSP, sp.TenSP, sp.MaDM, dm.TenDM, sp.KichCo, sp.DonGia, sp.MoTa
                           FROM SanPham sp
                           JOIN DanhMuc dm ON sp.MaDM = dm.MaDM
                           WHERE sp.TrangThai = 1 AND dm.TrangThai = 1
                           ORDER BY sp.MaDM, sp.MaSP";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable GetSanPhamTheoDanhMuc(int maDM)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"SELECT sp.MaSP, sp.TenSP, sp.MaDM, dm.TenDM, sp.KichCo, sp.DonGia, sp.MoTa
                           FROM SanPham sp
                           JOIN DanhMuc dm ON sp.MaDM = dm.MaDM
                           WHERE sp.TrangThai = 1 AND dm.TrangThai = 1 AND (@MaDM = 0 OR sp.MaDM = @MaDM)
                           ORDER BY sp.MaSP";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaDM", maDM);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TimKiemSanPham(string keyword, int maDM = 0)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"SELECT sp.MaSP, sp.TenSP, sp.MaDM, dm.TenDM, sp.KichCo, sp.DonGia, sp.MoTa
                           FROM SanPham sp
                           JOIN DanhMuc dm ON sp.MaDM = dm.MaDM
                           WHERE sp.TrangThai = 1 AND dm.TrangThai = 1
                             AND (@MaDM = 0 OR sp.MaDM = @MaDM)
                             AND (sp.TenSP LIKE @KW OR dm.TenDM LIKE @KW)
                           ORDER BY sp.MaSP";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaDM", maDM);
            cmd.Parameters.AddWithValue("@KW", "%" + keyword + "%");
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool InsertSanPham(SanPham sp)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO SanPham (TenSP, MaDM, KichCo, DonGia, MoTa, TrangThai)
                           VALUES (@TenSP, @MaDM, @KichCo, @DonGia, @MoTa, 1)";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenSP", sp.TenSP);
            cmd.Parameters.AddWithValue("@MaDM", sp.MaDM);
            cmd.Parameters.AddWithValue("@KichCo", sp.KichCo);
            cmd.Parameters.AddWithValue("@DonGia", sp.DonGia);
            cmd.Parameters.AddWithValue("@MoTa", sp.MoTa);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateSanPham(SanPham sp)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE SanPham
                           SET TenSP = @TenSP, MaDM = @MaDM, KichCo = @KichCo, DonGia = @DonGia, MoTa = @MoTa
                           WHERE MaSP = @MaSP";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSP", sp.MaSP);
            cmd.Parameters.AddWithValue("@TenSP", sp.TenSP);
            cmd.Parameters.AddWithValue("@MaDM", sp.MaDM);
            cmd.Parameters.AddWithValue("@KichCo", sp.KichCo);
            cmd.Parameters.AddWithValue("@DonGia", sp.DonGia);
            cmd.Parameters.AddWithValue("@MoTa", sp.MoTa);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteSanPham(int maSP)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "UPDATE SanPham SET TrangThai = 0 WHERE MaSP = @MaSP";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
