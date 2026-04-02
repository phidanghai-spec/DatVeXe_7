USE master;
GO

IF DB_ID('CNPM') IS NOT NULL
BEGIN
    ALTER DATABASE CNPM SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE CNPM;
END
GO

CREATE DATABASE CNPM;
GO
USE CNPM;
GO

CREATE TABLE TuyenXe (
    MaTuyen char(10) NOT NULL PRIMARY KEY,
    DiemDi nvarchar(50),
    DiemDen nvarchar(50),
    KhoangCach int
);

CREATE TABLE ChuyenXe (
    MaChuyen char(10) NOT NULL PRIMARY KEY,
    GioKhoiHanh varchar(5),
    SoLuongGhe int,
    TrangThai nvarchar(20),
    MaTuyen char(10),
    Gia decimal(10, 2),
    NgayDi date,
    CONSTRAINT FK_ChuyenXe_TuyenXe FOREIGN KEY (MaTuyen) REFERENCES TuyenXe(MaTuyen)
);

CREATE TABLE KhachHang (
    MaKH char(10) NOT NULL PRIMARY KEY,
    Ten nvarchar(50),
    SDT varchar(15),
    Email varchar(50),
    DiaChi nvarchar(100),
    TenDangNhap varchar(20),
    MatKhau varchar(20)
);

CREATE TABLE NhanVien (
    MaNV char(10) NOT NULL PRIMARY KEY,
    Ten nvarchar(50),
    SDT varchar(15),
    Email varchar(50),
    ChucVu nvarchar(30),
    TenDangNhap varchar(20),
    MatKhau varchar(20)
);

CREATE TABLE ThanhToan (
    MaTT char(10) NOT NULL PRIMARY KEY,
    PhuongThuc nvarchar(20),
    NgayTT date,
    TrangThai nvarchar(20)
);

CREATE TABLE Ve (
    MaVe char(10) NOT NULL PRIMARY KEY,
    ThoiGianDatVe datetime,
    MaChuyen char(10),
    MaKH char(10),
    MaTT char(10),
    MaNV char(10),
    SoGhe nvarchar(10) NOT NULL,
    CONSTRAINT FK_Ve_ChuyenXe FOREIGN KEY (MaChuyen) REFERENCES ChuyenXe(MaChuyen),
    CONSTRAINT FK_Ve_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_Ve_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT FK_Ve_ThanhToan FOREIGN KEY (MaTT) REFERENCES ThanhToan(MaTT)
);
GO
