using System.Data;
using Microsoft.Data.SqlClient;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.DAL
{
    public class BanDAL
    {
        public DataTable GetAllBan()
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = "SELECT MaBan, TenBan, KhuVuc, SoCho, TrangThaiBan FROM Ban WHERE TrangThai = 1 ORDER BY MaBan";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TimKiemBan(string keyword)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"SELECT MaBan, TenBan, KhuVuc, SoCho, TrangThaiBan
                           FROM Ban
                           WHERE TrangThai = 1 AND (TenBan LIKE @KW OR KhuVuc LIKE @KW OR TrangThaiBan LIKE @KW)
                           ORDER BY MaBan";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@KW", "%" + keyword + "%");
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool InsertBan(Ban ban)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Ban (TenBan, KhuVuc, SoCho, TrangThaiBan, TrangThai)
                           VALUES (@TenBan, @KhuVuc, @SoCho, @TrangThaiBan, 1)";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenBan", ban.TenBan);
            cmd.Parameters.AddWithValue("@KhuVuc", ban.KhuVuc);
            cmd.Parameters.AddWithValue("@SoCho", ban.SoCho);
            cmd.Parameters.AddWithValue("@TrangThaiBan", ban.TrangThaiBan);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateBan(Ban ban)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Ban
                           SET TenBan = @TenBan, KhuVuc = @KhuVuc, SoCho = @SoCho, TrangThaiBan = @TrangThaiBan
                           WHERE MaBan = @MaBan";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", ban.MaBan);
            cmd.Parameters.AddWithValue("@TenBan", ban.TenBan);
            cmd.Parameters.AddWithValue("@KhuVuc", ban.KhuVuc);
            cmd.Parameters.AddWithValue("@SoCho", ban.SoCho);
            cmd.Parameters.AddWithValue("@TrangThaiBan", ban.TrangThaiBan);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool CapNhatTrangThaiBan(int maBan, string trangThaiBan)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "UPDATE Ban SET TrangThaiBan = @TrangThaiBan WHERE MaBan = @MaBan";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", maBan);
            cmd.Parameters.AddWithValue("@TrangThaiBan", trangThaiBan);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteBan(int maBan)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "UPDATE Ban SET TrangThai = 0 WHERE MaBan = @MaBan";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaBan", maBan);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
