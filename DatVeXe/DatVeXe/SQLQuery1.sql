USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'CNPM')
BEGIN
    ALTER DATABASE CNPM SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CNPM;
END
GO

CREATE DATABASE CNPM;
GO

USE CNPM
GO

-- BẢNG NHÂN VIÊN
CREATE TABLE NhanVien (
    MaNV CHAR(10) PRIMARY KEY,
    Ten NVARCHAR(50),
    SDT VARCHAR(15),
    Email VARCHAR(50),
    ChucVu NVARCHAR(30),
    TenDangNhap CHAR(20),
    MatKhau NVARCHAR(256)
);

-- BẢNG KHÁCH HÀNG
CREATE TABLE KhachHang (
    MaKH CHAR(10) PRIMARY KEY,
    Ten NVARCHAR(50),
    SDT VARCHAR(15),
    Email VARCHAR(50),
    DiaChi NVARCHAR(100),
    TenDangNhap CHAR(20),
    MatKhau NVARCHAR(256)
);

-- BẢNG TUYẾN XE
CREATE TABLE TuyenXe (
    MaTuyen CHAR(10) PRIMARY KEY,
    DiemDi NVARCHAR(50),
    DiemDen NVARCHAR(50),
    KhoangCach INT
);

-- BẢNG CHUYẾN XE
CREATE TABLE ChuyenXe (
    MaChuyen CHAR(10) PRIMARY KEY,
    GioKhoiHanh TIME,
    NgayDi DATE NULL,
    SoLuongGhe INT,
    Gia DECIMAL(10, 2),
    TrangThai NVARCHAR(20),
    MaTuyen CHAR(10),
    FOREIGN KEY (MaTuyen) REFERENCES TuyenXe(MaTuyen)
);

-- BẢNG THANH TOÁN
CREATE TABLE ThanhToan (
    MaTT CHAR(10) PRIMARY KEY,
    PhuongThuc NVARCHAR(20),
    NgayTT DATE,
    TrangThai NVARCHAR(20)
);

-- BẢNG VÉ
-- MaNV cho phép NULL vì khách hàng tự đặt online không gắn nhân viên
CREATE TABLE Ve (
    MaVe CHAR(10) PRIMARY KEY,
    ThoiGianDatVe DATETIME,
    SoGhe NVARCHAR(10) NOT NULL DEFAULT '',
    MaChuyen CHAR(10),
    MaKH CHAR(10),
    MaTT CHAR(10),
    MaNV CHAR(10) NULL,
    HoVaTen NVARCHAR(100),
    FOREIGN KEY (MaChuyen) REFERENCES ChuyenXe(MaChuyen),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY (MaTT) REFERENCES ThanhToan(MaTT),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO

-- =============================================
-- DỮ LIỆU MẪU
-- =============================================

-- Nhân viên (NV01 dùng làm mặc định cho hệ thống)
INSERT INTO NhanVien (MaNV, Ten, SDT, Email, ChucVu, TenDangNhap, MatKhau) VALUES
('NV01', N'Nguyễn Văn Admin', '0901000001', 'admin@datvexe.vn', 'Admin', 'admin', 'adminpassword'),
('NV02', N'Trần Thị Nhân Viên', '0901000002', 'nv@datvexe.vn', N'Nhân viên', 'employee', 'employee123');

-- Khách hàng
INSERT INTO KhachHang (MaKH, Ten, SDT, Email, DiaChi, TenDangNhap, MatKhau) VALUES
('KH001', N'Nguyễn Duy', '0901234567', 'duy@gmail.com', N'TP.HCM', 'duy', '12345678'),
('KH002', N'Trần Thị Bình', '0912345678', 'binh@gmail.com', N'Hà Nội', 'binh', '12345678');

-- Tuyến xe
INSERT INTO TuyenXe (MaTuyen, DiemDi, DiemDen, KhoangCach) VALUES
('TX001', N'Hà Nội', N'Hải Phòng', 120),
('TX002', N'Hà Nội', N'Đà Nẵng', 750),
('TX003', N'Đà Nẵng', N'TP.HCM', 900),
('TX004', N'TP.HCM', N'Quảng Ngãi', 820);

-- Chuyến xe
INSERT INTO ChuyenXe (MaChuyen, GioKhoiHanh, NgayDi, SoLuongGhe, Gia, TrangThai, MaTuyen) VALUES
('CHU01', '08:00:00', '2026-12-25', 40, 150000, N'Hoạt động', 'TX001'),
('CHU02', '09:00:00', '2026-12-25', 40, 400000, N'Hoạt động', 'TX002'),
('CHU03', '10:00:00', '2026-12-25', 50, 500000, N'Hoạt động', 'TX003'),
('CHU04', '14:30:00', '2026-12-25', 45, 520000, N'Hoạt động', 'TX004');

-- Kiểm tra dữ liệu đã insert
SELECT * FROM NhanVien;
SELECT * FROM KhachHang;
SELECT * FROM TuyenXe;
SELECT * FROM ChuyenXe;