using System;
using System.Data;
using System.Windows.Forms;
using HighlandsCoffee.BLL;
using HighlandsCoffee.Models;

namespace HighlandsCoffee.UI
{
    public partial class frmSanPham : Form
    {
        private readonly SanPhamBLL spBll = new SanPhamBLL();
        private readonly DanhMucBLL dmBll = new DanhMucBLL();
        private bool isLoadingCombo = false;

        public frmSanPham()
        {
            InitializeComponent();
            LoadDanhMucCombos();
            LoadSanPham();
        }

        private void LoadDanhMucCombos()
        {
            isLoadingCombo = true;
            DataTable dt = dmBll.LayTatCaDanhMuc();

            cboDanhMuc.DataSource = dt.Copy();
            cboDanhMuc.DisplayMember = "TenDM";
            cboDanhMuc.ValueMember = "MaDM";

            DataTable dtLoc = dt.Copy();
            DataRow allRow = dtLoc.NewRow();
            allRow["MaDM"] = 0;
            allRow["TenDM"] = "-- Tất cả danh mục --";
            dtLoc.Rows.InsertAt(allRow, 0);

            cboLocDanhMuc.DataSource = dtLoc;
            cboLocDanhMuc.DisplayMember = "TenDM";
            cboLocDanhMuc.ValueMember = "MaDM";
            isLoadingCombo = false;
        }

        private void LoadSanPham(int maDM = 0)
        {
            dgvSanPham.DataSource = maDM == 0 ? spBll.LayTatCaSanPham() : spBll.LayTheoDanhMuc(maDM);
            FormatGrid();
        }

        private void FormatGrid()
        {
            if (dgvSanPham.Columns.Contains("MaDM")) dgvSanPham.Columns["MaDM"].Visible = false;
            if (dgvSanPham.Columns.Contains("MaSP")) dgvSanPham.Columns["MaSP"].HeaderText = "Mã SP";
            if (dgvSanPham.Columns.Contains("TenSP")) dgvSanPham.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            if (dgvSanPham.Columns.Contains("TenDM")) dgvSanPham.Columns["TenDM"].HeaderText = "Danh mục";
            if (dgvSanPham.Columns.Contains("KichCo")) dgvSanPham.Columns["KichCo"].HeaderText = "Size";
            if (dgvSanPham.Columns.Contains("DonGia"))
            {
                dgvSanPham.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvSanPham.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            }
            if (dgvSanPham.Columns.Contains("MoTa")) dgvSanPham.Columns["MoTa"].HeaderText = "Mô tả";
        }

        private void LamMoi()
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtDonGia.Clear();
            txtMoTa.Clear();
            txtTimKiem.Clear();
            if (cboKichCo.Items.Count > 1) cboKichCo.SelectedIndex = 1;
            txtTenSP.Focus();
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSanPham.Rows[e.RowIndex];
            txtMaSP.Text = row.Cells["MaSP"].Value?.ToString();
            txtTenSP.Text = row.Cells["TenSP"].Value?.ToString();
            cboDanhMuc.SelectedValue = Convert.ToInt32(row.Cells["MaDM"].Value);
            cboKichCo.Text = row.Cells["KichCo"].Value?.ToString() ?? "M";
            txtDonGia.Text = row.Cells["DonGia"].Value?.ToString();
            txtMoTa.Text = row.Cells["MoTa"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            decimal.TryParse(txtDonGia.Text.Replace(",", "").Trim(), out decimal gia);
            int maDM = cboDanhMuc.SelectedValue != null ? Convert.ToInt32(cboDanhMuc.SelectedValue) : 0;

            var sp = new SanPham
            {
                TenSP = txtTenSP.Text.Trim(),
                MaDM = maDM,
                KichCo = cboKichCo.Text,
                DonGia = gia,
                MoTa = txtMoTa.Text.Trim()
            };

            var res = spBll.ThemSanPham(sp);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadSanPham(); LamMoi(); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaSP.Text, out int maSP);
            decimal.TryParse(txtDonGia.Text.Replace(",", "").Trim(), out decimal gia);
            int maDM = cboDanhMuc.SelectedValue != null ? Convert.ToInt32(cboDanhMuc.SelectedValue) : 0;

            var sp = new SanPham
            {
                MaSP = maSP,
                TenSP = txtTenSP.Text.Trim(),
                MaDM = maDM,
                KichCo = cboKichCo.Text,
                DonGia = gia,
                MoTa = txtMoTa.Text.Trim()
            };

            var res = spBll.SuaSanPham(sp);
            MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) { LoadSanPham(); LamMoi(); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            int.TryParse(txtMaSP.Text, out int maSP);
            if (maSP <= 0)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = spBll.XoaSanPham(maSP);
                MessageBox.Show(res.Message, "Thông báo", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (res.Success) { LoadSanPham(); LamMoi(); }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            cboLocDanhMuc.SelectedIndex = 0;
            LoadSanPham();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            int maDM = cboLocDanhMuc.SelectedValue != null ? Convert.ToInt32(cboLocDanhMuc.SelectedValue) : 0;
            dgvSanPham.DataSource = spBll.TimKiem(txtTimKiem.Text, maDM);
            FormatGrid();
        }

        private void cboLocDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingCombo || cboLocDanhMuc.SelectedValue == null) return;
            int maDM = Convert.ToInt32(cboLocDanhMuc.SelectedValue);
            LoadSanPham(maDM);
        }
    }
}
