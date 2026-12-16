namespace HighlandsCoffee.UI
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlSidebar = new Panel();
            panel1 = new Panel();
            lblUser = new Label();
            btnDangXuat = new Button();
            pictureBox1 = new PictureBox();
            btnThoat = new Button();
            btnKetNoiSQL = new Button();
            btnPhanQuyen = new Button();
            btnNhanVien = new Button();
            lblDbStatusSide = new Label();
            lblVersion = new Label();
            lblThuongHieu = new Label();
            pnlHeader = new Panel();
            lblTieuDeChinh = new Label();
            lblNgayGio = new Label();
            lblThongTinPhai = new Label();
            lblBreadcrumb = new Label();
            pnlStatus = new Panel();
            lblTongBanGhi = new Label();
            lblTrangThaiHeThong = new Label();
            lblMayChu = new Label();
            lblDatabase = new Label();
            pnlNoiDung = new Panel();
            lblTieuDe = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            pnlSidebar.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlHeader.SuspendLayout();
            pnlStatus.SuspendLayout();
            pnlNoiDung.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(125, 25, 29);
            pnlSidebar.Controls.Add(panel1);
            pnlSidebar.Controls.Add(btnDangXuat);
            pnlSidebar.Controls.Add(pictureBox1);
            pnlSidebar.Controls.Add(btnThoat);
            pnlSidebar.Controls.Add(btnKetNoiSQL);
            pnlSidebar.Controls.Add(btnPhanQuyen);
            pnlSidebar.Controls.Add(btnNhanVien);
            pnlSidebar.Controls.Add(lblDbStatusSide);
            pnlSidebar.Controls.Add(lblVersion);
            pnlSidebar.Controls.Add(lblThuongHieu);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 536);
            pnlSidebar.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(145, 40, 44);
            panel1.Controls.Add(lblUser);
            panel1.Location = new Point(12, 162);
            panel1.Name = "panel1";
            panel1.Size = new Size(163, 69);
            panel1.TabIndex = 10;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.BackColor = Color.FromArgb(125, 25, 29);
            lblUser.ForeColor = Color.White;
            lblUser.Location = new Point(12, 13);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(119, 40);
            lblUser.TabIndex = 1;
            lblUser.Text = "Xin chào: \r\nPhạm Xuân Tiến ";
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(125, 25, 29);
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI", 10F);
            btnDangXuat.ForeColor = Color.White;
            btnDangXuat.Location = new Point(3, 332);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(195, 42);
            btnDangXuat.TabIndex = 7;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.Highlands_Coffee_Logo_wine;
            pictureBox1.Location = new Point(36, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(154, 116);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.FromArgb(125, 25, 29);
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 10F);
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(3, 368);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(195, 42);
            btnThoat.TabIndex = 8;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.MiddleLeft;
            btnThoat.UseVisualStyleBackColor = false;
            // 
            // btnKetNoiSQL
            // 
            btnKetNoiSQL.BackColor = Color.FromArgb(125, 25, 29);
            btnKetNoiSQL.FlatAppearance.BorderSize = 0;
            btnKetNoiSQL.FlatStyle = FlatStyle.Flat;
            btnKetNoiSQL.Font = new Font("Segoe UI", 10F);
            btnKetNoiSQL.ForeColor = Color.White;
            btnKetNoiSQL.Location = new Point(2, 303);
            btnKetNoiSQL.Name = "btnKetNoiSQL";
            btnKetNoiSQL.Size = new Size(212, 42);
            btnKetNoiSQL.TabIndex = 6;
            btnKetNoiSQL.Text = "Cấu hình Kết nối SQL \r\nServer";
            btnKetNoiSQL.TextAlign = ContentAlignment.MiddleLeft;
            btnKetNoiSQL.UseVisualStyleBackColor = false;
            // 
            // btnPhanQuyen
            // 
            btnPhanQuyen.BackColor = Color.FromArgb(125, 25, 29);
            btnPhanQuyen.FlatAppearance.BorderSize = 0;
            btnPhanQuyen.FlatStyle = FlatStyle.Flat;
            btnPhanQuyen.Font = new Font("Segoe UI", 10F);
            btnPhanQuyen.ForeColor = Color.White;
            btnPhanQuyen.Location = new Point(2, 264);
            btnPhanQuyen.Name = "btnPhanQuyen";
            btnPhanQuyen.Size = new Size(195, 42);
            btnPhanQuyen.TabIndex = 5;
            btnPhanQuyen.Text = "Phân quyền Tài khoản";
            btnPhanQuyen.TextAlign = ContentAlignment.MiddleLeft;
            btnPhanQuyen.UseVisualStyleBackColor = false;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.FromArgb(125, 25, 29);
            btnNhanVien.FlatAppearance.BorderSize = 0;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.Font = new Font("Segoe UI", 10F);
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Location = new Point(2, 229);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(195, 42);
            btnNhanVien.TabIndex = 4;
            btnNhanVien.Text = "Quản lý Nhân viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = false;
            // 
            // lblDbStatusSide
            // 
            lblDbStatusSide.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblDbStatusSide.AutoSize = true;
            lblDbStatusSide.ForeColor = Color.White;
            lblDbStatusSide.Location = new Point(12, 487);
            lblDbStatusSide.Name = "lblDbStatusSide";
            lblDbStatusSide.Size = new Size(131, 40);
            lblDbStatusSide.TabIndex = 3;
            lblDbStatusSide.Text = "Database Status:\r\nKết nối SQL Server";
            // 
            // lblVersion
            // 
            lblVersion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblVersion.AutoSize = true;
            lblVersion.ForeColor = Color.White;
            lblVersion.Location = new Point(12, 467);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(91, 20);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "Version 1.0.0";
            // 
            // lblThuongHieu
            // 
            lblThuongHieu.AutoSize = true;
            lblThuongHieu.ForeColor = Color.Yellow;
            lblThuongHieu.Location = new Point(36, 119);
            lblThuongHieu.Name = "lblThuongHieu";
            lblThuongHieu.Size = new Size(154, 40);
            lblThuongHieu.TabIndex = 0;
            lblThuongHieu.Text = " HIGHLANDS COFFEE\r\nHỆ THỐNG QUẢN TRỊ\r\n";
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblTieuDeChinh);
            pnlHeader.Controls.Add(lblNgayGio);
            pnlHeader.Controls.Add(lblThongTinPhai);
            pnlHeader.Controls.Add(lblBreadcrumb);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(220, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(981, 60);
            pnlHeader.TabIndex = 1;
            // 
            // lblTieuDeChinh
            // 
            lblTieuDeChinh.AutoSize = true;
            lblTieuDeChinh.Location = new Point(6, 9);
            lblTieuDeChinh.Name = "lblTieuDeChinh";
            lblTieuDeChinh.Size = new Size(252, 20);
            lblTieuDeChinh.TabIndex = 4;
            lblTieuDeChinh.Text = "QUẢN LÝ NHÂN VIÊN & PHÂN QUYỀN";
            // 
            // lblNgayGio
            // 
            lblNgayGio.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNgayGio.AutoSize = true;
            lblNgayGio.Location = new Point(845, 29);
            lblNgayGio.Name = "lblNgayGio";
            lblNgayGio.Size = new Size(124, 20);
            lblNgayGio.TabIndex = 3;
            lblNgayGio.Text = "02/12/2026 13:30";
            // 
            // lblThongTinPhai
            // 
            lblThongTinPhai.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblThongTinPhai.AutoSize = true;
            lblThongTinPhai.Location = new Point(796, 9);
            lblThongTinPhai.Name = "lblThongTinPhai";
            lblThongTinPhai.Size = new Size(173, 20);
            lblThongTinPhai.TabIndex = 2;
            lblThongTinPhai.Text = "Phạm Xuân Tiến (Admin)";
            // 
            // lblBreadcrumb
            // 
            lblBreadcrumb.AutoSize = true;
            lblBreadcrumb.Location = new Point(6, 29);
            lblBreadcrumb.Name = "lblBreadcrumb";
            lblBreadcrumb.Size = new Size(209, 20);
            lblBreadcrumb.TabIndex = 1;
            lblBreadcrumb.Text = "Hệ thống > Quản lý Nhân viên";
            lblBreadcrumb.Click += lblBreadcrumb_Click;
            // 
            // pnlStatus
            // 
            pnlStatus.BackColor = Color.White;
            pnlStatus.Controls.Add(lblTongBanGhi);
            pnlStatus.Controls.Add(lblTrangThaiHeThong);
            pnlStatus.Controls.Add(lblMayChu);
            pnlStatus.Controls.Add(lblDatabase);
            pnlStatus.Dock = DockStyle.Bottom;
            pnlStatus.Location = new Point(220, 508);
            pnlStatus.Name = "pnlStatus";
            pnlStatus.Size = new Size(981, 28);
            pnlStatus.TabIndex = 1;
            // 
            // lblTongBanGhi
            // 
            lblTongBanGhi.AutoSize = true;
            lblTongBanGhi.Location = new Point(599, 4);
            lblTongBanGhi.Name = "lblTongBanGhi";
            lblTongBanGhi.Size = new Size(152, 20);
            lblTongBanGhi.TabIndex = 3;
            lblTongBanGhi.Text = "Tổng số: 12 nhân viên";
            // 
            // lblTrangThaiHeThong
            // 
            lblTrangThaiHeThong.AutoSize = true;
            lblTrangThaiHeThong.Location = new Point(452, 4);
            lblTrangThaiHeThong.Name = "lblTrangThaiHeThong";
            lblTrangThaiHeThong.Size = new Size(141, 20);
            lblTrangThaiHeThong.TabIndex = 2;
            lblTrangThaiHeThong.Text = "Trạng thái: Sẵn sàng";
            // 
            // lblMayChu
            // 
            lblMayChu.AutoSize = true;
            lblMayChu.Location = new Point(6, 4);
            lblMayChu.Name = "lblMayChu";
            lblMayChu.Size = new Size(224, 20);
            lblMayChu.TabIndex = 0;
            lblMayChu.Text = "Máy chủ: Localhost\\SQLEXPRESS";
            // 
            // lblDatabase
            // 
            lblDatabase.AutoSize = true;
            lblDatabase.Location = new Point(236, 4);
            lblDatabase.Name = "lblDatabase";
            lblDatabase.Size = new Size(210, 20);
            lblDatabase.TabIndex = 1;
            lblDatabase.Text = "Database: HighlandsCoffeeDB";
            // 
            // pnlNoiDung
            // 
            pnlNoiDung.BackColor = Color.OldLace;
            pnlNoiDung.Controls.Add(lblTieuDe);
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(220, 60);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(981, 476);
            pnlNoiDung.TabIndex = 1;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Location = new Point(439, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(0, 20);
            lblTieuDe.TabIndex = 3;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1201, 536);
            Controls.Add(pnlStatus);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            Name = "frmMain";
            Text = "HỆ THỐNG QUẢN LÝ HIGHLANDS COFFEE";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlStatus.ResumeLayout(false);
            pnlStatus.PerformLayout();
            pnlNoiDung.ResumeLayout(false);
            pnlNoiDung.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlHeader;
        private Panel pnlStatus;
        private Panel pnlNoiDung;
        private Label lblDbStatusSide;
        private Label lblVersion;
        private Label lblUser;
        private Label lblThuongHieu;
        private Button btnThoat;
        private Button btnDangXuat;
        private Button btnKetNoiSQL;
        private Button btnPhanQuyen;
        private Button btnNhanVien;
        private Label lblNgayGio;
        private Label lblThongTinPhai;
        private Label lblBreadcrumb;
        private Label lblTieuDe;
        private Label lblTieuDeChinh;
        private Label lblTongBanGhi;
        private Label lblTrangThaiHeThong;
        private Label lblMayChu;
        private Label lblDatabase;
        private PictureBox pictureBox1;
        private Panel panel1;
        private ContextMenuStrip contextMenuStrip1;
    }
}


