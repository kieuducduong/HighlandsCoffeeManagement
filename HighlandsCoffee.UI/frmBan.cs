using System;
using System.Windows.Forms;
using HighlandsCoffee.BLL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.UI
{
    public partial class frmBan : Form
    {
        private readonly BanBLL bll = new BanBLL();

        public frmBan()
        {
            InitializeComponent();
            LoadBan();
        }

        private void LoadBan()
        {
            dgvBan.DataSource = bll.LayTatCaBan();
            if (dgvBan.Columns.Contains("MaBan")) dgvBan.Columns["MaBan"].HeaderText = "Mã bàn";
            if (dgvBan.Columns.Contains("TenBan")) dgvBan.Columns["TenBan"].HeaderText = "Tên bàn";
            if (dgvBan.Columns.Contains("KhuVuc")) dgvBan.Columns["KhuVuc"].HeaderText = "Khu vực";
            if (dgvBan.Columns.Contains("SoCho")) dgvBan.Columns["SoCho"].HeaderText = "Số chỗ";
            if (dgvBan.Columns.Contains("TrangThaiBan")) dgvBan.Columns["TrangThaiBan"].HeaderText = "Trạng thái";
        }

        private void LamMoi()
        {
            txtMaBan.Clear();
            txtTenBan.Clear();
            numSoCho.Value = 4;
            cboTrangThaiBan.SelectedIndex = 0;
            txtTimKiem.Clear();
            txtTenBan.Focus();
        }

        private void dgvBan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvBan.Rows[e.RowIndex];
            txtMaBan.Text = row.Cells["MaBan"].Value?.ToString();
            txtTenBan.Text = row.Cells["TenBan"].Value?.ToString();
            cboKhuVuc.Text = row.Cells["KhuVuc"].Value?.ToString() ?? "Tầng 1";
            if (int.TryParse(row.Cells["SoCho"].Value?.ToString(), out int soCho))
                numSoCho.Value = Math.Clamp(soCho, 1, 20);
            cboTrangThaiBan.Text = row.Cells["TrangThaiBan"].Value?.ToString() ?? "Trống";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var ban = new Ban
            {
                TenBan = txtTenBan.Text.Trim(),
                KhuVuc = cboKhuVuc.Text.Trim(),
                SoCho = (int)numSoCho.Value,
                TrangThaiBan = cboTrangThaiBan.Text
            };
            var res = bll.ThemBan(ban);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadBan(); LamMoi(); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaBan.Text, out int maBan);
            var ban = new Ban
            {
                MaBan = maBan,
                TenBan = txtTenBan.Text.Trim(),
                KhuVuc = cboKhuVuc.Text.Trim(),
                SoCho = (int)numSoCho.Value,
                TrangThaiBan = cboTrangThaiBan.Text
            };
            var res = bll.SuaBan(ban);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadBan(); LamMoi(); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaBan.Text, out int maBan);
            if (maBan <= 0)
            {
                MessageBox.Show("Vui lòng chọn bàn cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa bàn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = bll.XoaBan(maBan);
                MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Success) { LoadBan(); LamMoi(); }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            LoadBan();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvBan.DataSource = bll.TimKiem(txtTimKiem.Text);
        }
    }
}
