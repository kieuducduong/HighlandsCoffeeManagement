using System.Data;
using Microsoft.Data.SqlClient;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.DAL
{
    public class DanhMucDAL
    {
        public DataTable GetAllDanhMuc()
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = "SELECT MaDM, TenDM, MoTa FROM DanhMuc WHERE TrangThai = 1 ORDER BY MaDM";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable TimKiemDanhMuc(string keyword)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = "SELECT MaDM, TenDM, MoTa FROM DanhMuc WHERE TrangThai = 1 AND TenDM LIKE @KW ORDER BY MaDM";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@KW", "%" + keyword + "%");
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool InsertDanhMuc(DanhMuc dm)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "INSERT INTO DanhMuc (TenDM, MoTa, TrangThai) VALUES (@TenDM, @MoTa, 1)";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenDM", dm.TenDM);
            cmd.Parameters.AddWithValue("@MoTa", dm.MoTa);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool UpdateDanhMuc(DanhMuc dm)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "UPDATE DanhMuc SET TenDM = @TenDM, MoTa = @MoTa WHERE MaDM = @MaDM";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaDM", dm.MaDM);
            cmd.Parameters.AddWithValue("@TenDM", dm.TenDM);
            cmd.Parameters.AddWithValue("@MoTa", dm.MoTa);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool DeleteDanhMuc(int maDM)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = "UPDATE DanhMuc SET TrangThai = 0 WHERE MaDM = @MaDM";
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaDM", maDM);
            return cmd.ExecuteNonQuery() > 0;
        }
    }
}
