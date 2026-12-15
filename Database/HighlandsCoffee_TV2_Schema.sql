-- =============================================
-- Highlands Coffee Management - TV2 (Issue #3)
-- Chức năng: Danh mục, Sản phẩm, Bàn, Bán hàng (POS), Đơn hàng & Hóa đơn
-- Tương thích với bảng NhanVien(MaNV) và TaiKhoan đã có trong HighlandsCoffeeDB
-- =============================================

IF DB_ID(N'HighlandsCoffeeDB') IS NULL
BEGIN
    CREATE DATABASE HighlandsCoffeeDB;
END
GO

USE HighlandsCoffeeDB;
GO

IF OBJECT_ID(N'dbo.DanhMuc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DanhMuc (
        MaDM INT IDENTITY(1,1) PRIMARY KEY,
        TenDM NVARCHAR(100) NOT NULL,
        MoTa NVARCHAR(255) NULL,
        TrangThai BIT NOT NULL CONSTRAINT DF_DanhMuc_TrangThai DEFAULT 1
    );
END
GO

IF OBJECT_ID(N'dbo.SanPham', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SanPham (
        MaSP INT IDENTITY(1,1) PRIMARY KEY,
        TenSP NVARCHAR(150) NOT NULL,
        MaDM INT NOT NULL,
        KichCo NVARCHAR(10) NOT NULL CONSTRAINT DF_SanPham_KichCo DEFAULT N'M',
        DonGia DECIMAL(18, 0) NOT NULL,
        MoTa NVARCHAR(255) NULL,
        TrangThai BIT NOT NULL CONSTRAINT DF_SanPham_TrangThai DEFAULT 1,
        CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (MaDM) REFERENCES dbo.DanhMuc(MaDM)
    );
END
GO

IF OBJECT_ID(N'dbo.Ban', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Ban (
        MaBan INT IDENTITY(1,1) PRIMARY KEY,
        TenBan NVARCHAR(50) NOT NULL,
        KhuVuc NVARCHAR(50) NOT NULL CONSTRAINT DF_Ban_KhuVuc DEFAULT N'Tầng 1',
        SoCho INT NOT NULL CONSTRAINT DF_Ban_SoCho DEFAULT 4,
        TrangThaiBan NVARCHAR(30) NOT NULL CONSTRAINT DF_Ban_TrangThaiBan DEFAULT N'Trống',
        TrangThai BIT NOT NULL CONSTRAINT DF_Ban_TrangThai DEFAULT 1
    );
END
GO

IF OBJECT_ID(N'dbo.HoaDon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoaDon (
        MaHD INT IDENTITY(1,1) PRIMARY KEY,
        MaBan INT NULL,
        MaNV INT NOT NULL,
        NgayLap DATETIME NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT GETDATE(),
        NgayThanhToan DATETIME NULL,
        TamTinh DECIMAL(18, 0) NOT NULL CONSTRAINT DF_HoaDon_TamTinh DEFAULT 0,
        GiamGia DECIMAL(18, 0) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT 0,
        TongTien DECIMAL(18, 0) NOT NULL CONSTRAINT DF_HoaDon_TongTien DEFAULT 0,
        PhuongThucTT NVARCHAR(50) NULL,
        TrangThai NVARCHAR(30) NOT NULL CONSTRAINT DF_HoaDon_TrangThai DEFAULT N'Đang phục vụ',
        GhiChu NVARCHAR(255) NULL,
        CONSTRAINT FK_HoaDon_Ban FOREIGN KEY (MaBan) REFERENCES dbo.Ban(MaBan),
        CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNV) REFERENCES dbo.NhanVien(MaNV)
    );
END
GO

IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietHoaDon (
        MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
        MaHD INT NOT NULL,
        MaSP INT NOT NULL,
        SoLuong INT NOT NULL CONSTRAINT DF_CTHD_SoLuong DEFAULT 1,
        DonGia DECIMAL(18, 0) NOT NULL,
        ThanhTien AS (SoLuong * DonGia) PERSISTED,
        GhiChu NVARCHAR(200) NULL,
        CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHD) REFERENCES dbo.HoaDon(MaHD) ON DELETE CASCADE,
        CONSTRAINT FK_CTHD_SanPham FOREIGN KEY (MaSP) REFERENCES dbo.SanPham(MaSP)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DanhMuc)
BEGIN
    INSERT INTO dbo.DanhMuc (TenDM, MoTa) VALUES
    (N'Cà phê Phin', N'Cà phê truyền thống Việt Nam pha phin đậm đà'),
    (N'Freeze', N'Thức uống đá xay mát lạnh đặc trưng Highlands'),
    (N'Trà', N'Các dòng trà thanh mát kết hợp hương vị tự nhiên'),
    (N'Cà phê Espresso', N'Cà phê máy chuẩn vị hiện đại'),
    (N'Bánh ngọt & Đồ ăn nhẹ', N'Bánh mì que và các loại bánh ăn kèm');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.SanPham)
BEGIN
    DECLARE @dmPhin INT = (SELECT TOP 1 MaDM FROM dbo.DanhMuc WHERE TenDM = N'Cà phê Phin');
    DECLARE @dmFreeze INT = (SELECT TOP 1 MaDM FROM dbo.DanhMuc WHERE TenDM = N'Freeze');
    DECLARE @dmTra INT = (SELECT TOP 1 MaDM FROM dbo.DanhMuc WHERE TenDM = N'Trà');
    DECLARE @dmEsp INT = (SELECT TOP 1 MaDM FROM dbo.DanhMuc WHERE TenDM = N'Cà phê Espresso');
    DECLARE @dmBanh INT = (SELECT TOP 1 MaDM FROM dbo.DanhMuc WHERE TenDM = N'Bánh ngọt & Đồ ăn nhẹ');

    INSERT INTO dbo.SanPham (TenSP, MaDM, KichCo, DonGia, MoTa) VALUES
    (N'Phin Sữa Đá', @dmPhin, N'M', 35000, N'Cà phê phin đậm đà kết hợp sữa đặc'),
    (N'Phin Sữa Đá (L)', @dmPhin, N'L', 45000, N'Cà phê phin sữa đá cỡ lớn'),
    (N'Phin Đen Đá', @dmPhin, N'M', 32000, N'Cà phê đen nguyên chất'),
    (N'Bạc Xỉu Đá', @dmPhin, N'M', 35000, N'Sữa tươi thơm béo quyện cà phê'),
    (N'Freeze Trà Xanh', @dmFreeze, N'M', 55000, N'Trà xanh Matcha đá xay kèm thạch'),
    (N'Freeze Sô-cô-la', @dmFreeze, N'M', 55000, N'Sô-cô-la đá xay béo ngậy'),
    (N'Cookies & Cream', @dmFreeze, N'M', 55000, N'Bánh quy nghiền đá xay'),
    (N'Trà Sen Vàng (Củ Năng)', @dmTra, N'M', 45000, N'Trà ô long thanh mát với củ năng giòn'),
    (N'Trà Thạch Đào', @dmTra, N'M', 45000, N'Trà đào thơm dịu kèm thạch đào'),
    (N'Trà Thanh Đào', @dmTra, N'M', 45000, N'Trà đào truyền thống'),
    (N'Americano Đá', @dmEsp, N'M', 45000, N'Espresso pha loãng chuẩn vị'),
    (N'Caramel Macchiato', @dmEsp, N'M', 59000, N'Espresso, sữa tươi và sốt caramel'),
    (N'Bánh Mì Que Pate', @dmBanh, N'S', 19000, N'Bánh mì que giòn rụm nhân pate'),
    (N'Bánh Mousse Đào', @dmBanh, N'S', 35000, N'Bánh mousse mềm mịn vị đào');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Ban)
BEGIN
    INSERT INTO dbo.Ban (TenBan, KhuVuc, SoCho, TrangThaiBan) VALUES
    (N'Mang về', N'Quầy', 1, N'Trống'),
    (N'Bàn 01', N'Tầng 1', 2, N'Trống'),
    (N'Bàn 02', N'Tầng 1', 4, N'Trống'),
    (N'Bàn 03', N'Tầng 1', 4, N'Trống'),
    (N'Bàn 04', N'Tầng 1', 6, N'Trống'),
    (N'Bàn 05', N'Tầng 2', 2, N'Trống'),
    (N'Bàn 06', N'Tầng 2', 4, N'Trống'),
    (N'Bàn 07', N'Tầng 2', 4, N'Trống'),
    (N'Bàn 08', N'Tầng 2', 6, N'Trống'),
    (N'Bàn 09', N'Sân vườn', 4, N'Trống'),
    (N'Bàn 10', N'Sân vườn', 4, N'Trống');
END
GO
