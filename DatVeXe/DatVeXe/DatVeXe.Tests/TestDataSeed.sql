-- ============================================================
-- TestDataSeed.sql - DatVeXe QA Seed Data
-- Database: CNPM | Server: DESKTOP-026F415\SQLEXPRESS
-- CHAY FILE NAY SAU KHI DA CHAY SQLQuery1.sql
-- ============================================================

USE CNPM;
GO

-- ========== BUOC 0: DON DEP VE CU ==========
DELETE FROM Ve;
GO

-- ========== BUOC 0.1: THEM COT TongTien NEU CHUA CO ==========
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'ThanhToan' AND COLUMN_NAME = 'TongTien'
)
    ALTER TABLE ThanhToan ADD TongTien decimal(18,2) NULL;
GO

-- ========== BUOC 0.2: THEM COT HoVaTen NEU CHUA CO ==========
IF NOT EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_NAME = 'Ve' AND COLUMN_NAME = 'HoVaTen'
)
    ALTER TABLE Ve ADD HoVaTen nvarchar(100) NULL;
GO

-- ========== BUOC 0.3: XOA FK CU TREN MaNV (neu co) ==========
DECLARE @fkName NVARCHAR(256) = NULL;
SELECT @fkName = fk.name
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
JOIN sys.columns c ON fkc.parent_object_id = c.object_id
                   AND fkc.parent_column_id = c.column_id
WHERE fk.parent_object_id = OBJECT_ID('Ve') AND c.name = 'MaNV';

IF @fkName IS NOT NULL
    EXEC('ALTER TABLE Ve DROP CONSTRAINT [' + @fkName + ']');
GO

-- ========== BUOC 0.4: DOI MANV SANG NULLABLE ==========
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('Ve') AND name = 'MaNV' AND is_nullable = 0
)
    ALTER TABLE Ve ALTER COLUMN MaNV CHAR(10) NULL;
GO

-- ========== BUOC 0.5: THEM LAI FK TREN MaNV (nullable) ==========
IF NOT EXISTS (
    SELECT 1 FROM sys.foreign_keys fk
    JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
    JOIN sys.columns c ON fkc.parent_object_id = c.object_id
                       AND fkc.parent_column_id = c.column_id
    WHERE fk.parent_object_id = OBJECT_ID('Ve') AND c.name = 'MaNV'
)
    ALTER TABLE Ve ADD CONSTRAINT FK_Ve_NhanVien
        FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV);
GO

PRINT 'Schema san sang.';
GO

-- ========== BUOC 1: NHAN VIEN ==========
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNV = 'NV01')
    INSERT INTO NhanVien (MaNV, Ten, SDT, Email, ChucVu, TenDangNhap, MatKhau)
    VALUES ('NV01', N'Admin He Thong', '0900000001', 'admin@datvexe.vn',
            'Admin', 'admin', 'adminpassword');

-- Cập nhật nếu NV01 tồn tại nhưng ChucVu hoặc MatKhau sai
UPDATE NhanVien SET ChucVu = 'Admin', MatKhau = 'adminpassword'
WHERE MaNV = 'NV01';
GO

-- ========== BUOC 2: TUYEN XE ==========
IF NOT EXISTS (SELECT 1 FROM TuyenXe WHERE MaTuyen = 'TUY01')
    INSERT INTO TuyenXe (MaTuyen, DiemDi, DiemDen, KhoangCach)
    VALUES ('TUY01', N'Ha Noi', N'Hai Phong', 120);

IF NOT EXISTS (SELECT 1 FROM TuyenXe WHERE MaTuyen = 'TUY02')
    INSERT INTO TuyenXe (MaTuyen, DiemDi, DiemDen, KhoangCach)
    VALUES ('TUY02', N'Ha Noi', N'Da Nang', 800);

IF NOT EXISTS (SELECT 1 FROM TuyenXe WHERE MaTuyen = 'TUY03')
    INSERT INTO TuyenXe (MaTuyen, DiemDi, DiemDen, KhoangCach)
    VALUES ('TUY03', N'Da Nang', N'TP HCM', 900);

PRINT 'Tuyen xe OK';
GO

-- ========== BUOC 3: CHUYEN XE ==========
IF NOT EXISTS (SELECT 1 FROM ChuyenXe WHERE MaChuyen = 'CHU01')
    INSERT INTO ChuyenXe (MaChuyen, MaTuyen, GioKhoiHanh, NgayDi, SoLuongGhe, Gia, TrangThai)
    VALUES ('CHU01', 'TUY01', '08:00:00', '2026-12-25', 40, 150000, N'Hoat dong');

IF NOT EXISTS (SELECT 1 FROM ChuyenXe WHERE MaChuyen = 'CHU02')
    INSERT INTO ChuyenXe (MaChuyen, MaTuyen, GioKhoiHanh, NgayDi, SoLuongGhe, Gia, TrangThai)
    VALUES ('CHU02', 'TUY02', '09:00:00', '2026-12-26', 45, 400000, N'Hoat dong');

IF NOT EXISTS (SELECT 1 FROM ChuyenXe WHERE MaChuyen = 'CHU03')
    INSERT INTO ChuyenXe (MaChuyen, MaTuyen, GioKhoiHanh, NgayDi, SoLuongGhe, Gia, TrangThai)
    VALUES ('CHU03', 'TUY03', '10:00:00', '2026-12-27', 50, 500000, N'Hoat dong');

PRINT 'Chuyen xe OK';
GO

-- ========== BUOC 4: KHACH HANG ==========
IF NOT EXISTS (SELECT 1 FROM KhachHang WHERE TenDangNhap = 'duy')
    INSERT INTO KhachHang (MaKH, Ten, SDT, Email, DiaChi, TenDangNhap, MatKhau)
    VALUES ('KH01', N'Duy', '0901234567', 'duy@gmail.com', N'HCM', 'duy', '12345678');

-- Cập nhật mật khẩu nếu khác
UPDATE KhachHang SET MatKhau = '12345678' WHERE TenDangNhap = 'duy';

PRINT 'Khach hang OK';
GO

-- ========== BUOC 5: THANH TOAN ==========
IF NOT EXISTS (SELECT 1 FROM ThanhToan WHERE MaTT = 'TT01')
    INSERT INTO ThanhToan (MaTT, PhuongThuc, NgayTT, TrangThai, TongTien)
    VALUES ('TT01', 'VNPay', '2026-01-15', 'Booked', 150000);

PRINT 'Thanh toan OK';
GO

-- ========== BUOC 6: VE MAU (MaNV = NULL vi khach tu dat online) ==========
DELETE FROM Ve WHERE MaVe = 'VE0001';

IF EXISTS (SELECT 1 FROM KhachHang WHERE MaKH = 'KH01')
    INSERT INTO Ve (MaVe, MaChuyen, MaKH, MaTT, SoGhe, ThoiGianDatVe, HoVaTen, MaNV)
    VALUES ('VE0001', 'CHU01', 'KH01', 'TT01', '5', '2026-01-15 08:30:00', N'Duy', NULL);

PRINT 'Ve mau OK';
GO

PRINT '>>> Seed data completed! Database: CNPM <<<';
GO

-- ========== KIEM TRA KET QUA ==========
SELECT 'TuyenXe'   AS Bang, COUNT(*) AS SoLuong FROM TuyenXe  WHERE MaTuyen  IN ('TUY01','TUY02','TUY03')
UNION ALL
SELECT 'ChuyenXe',          COUNT(*)             FROM ChuyenXe WHERE MaChuyen IN ('CHU01','CHU02','CHU03')
UNION ALL
SELECT 'KhachHang',         COUNT(*)             FROM KhachHang WHERE TenDangNhap = 'duy'
UNION ALL
SELECT 'ThanhToan',         COUNT(*)             FROM ThanhToan WHERE MaTT = 'TT01'
UNION ALL
SELECT 'Ve',                COUNT(*)             FROM Ve        WHERE MaVe = 'VE0001';

-- Them data cho nhan vien
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNV = 'NV02') INSERT INTO NhanVien (MaNV, Ten, SDT, Email, ChucVu, TenDangNhap, MatKhau) VALUES ('NV02', N'Employee Test', '0900000002', 'emp@datvexe.vn', 'Employee', 'employee_test', '123456');
