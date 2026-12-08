using System;
using System.Windows.Forms;
using HighlandsCoffee.BLL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.UI
{
    public partial class frmDanhMuc : Form
    {
        private readonly DanhMucBLL bll = new DanhMucBLL();

        public frmDanhMuc()
        {
            InitializeComponent();
            LoadDanhMuc();
        }

        private void LoadDanhMuc()
        {
            dgvDanhMuc.DataSource = bll.LayTatCaDanhMuc();
            if (dgvDanhMuc.Columns.Contains("MaDM")) dgvDanhMuc.Columns["MaDM"].HeaderText = "Mã DM";
            if (dgvDanhMuc.Columns.Contains("TenDM")) dgvDanhMuc.Columns["TenDM"].HeaderText = "Tên danh mục";
            if (dgvDanhMuc.Columns.Contains("MoTa")) dgvDanhMuc.Columns["MoTa"].HeaderText = "Mô tả";
        }

        private void LamMoi()
        {
            txtMaDM.Clear();
            txtTenDM.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();
            txtTenDM.Focus();
        }

        private void dgvDanhMuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDanhMuc.Rows[e.RowIndex];
            txtMaDM.Text = row.Cells["MaDM"].Value?.ToString();
            txtTenDM.Text = row.Cells["TenDM"].Value?.ToString();
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var dm = new DanhMuc { TenDM = txtTenDM.Text.Trim(), MoTa = txtMoTa.Text.Trim() };
            var res = bll.ThemDanhMuc(dm);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadDanhMuc(); LamMoi(); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaDM.Text, out int maDM);
            var dm = new DanhMuc { MaDM = maDM, TenDM = txtTenDM.Text.Trim(), MoTa = txtMoTa.Text.Trim() };
            var res = bll.SuaDanhMuc(dm);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadDanhMuc(); LamMoi(); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaDM.Text, out int maDM);
            if (maDM <= 0)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa danh mục này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = bll.XoaDanhMuc(maDM);
                MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Success) { LoadDanhMuc(); LamMoi(); }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            LoadDanhMuc();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvDanhMuc.DataSource = bll.TimKiem(txtTimKiem.Text);
        }
    }
}
