-- Tạo bảng NGUOIDUNG nếu chưa tồn tại
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='NGUOIDUNG' AND xtype='U')
BEGIN
    CREATE TABLE NGUOIDUNG (
        MaNguoiDung VARCHAR(10) PRIMARY KEY,
        TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
        MatKhau VARCHAR(50) NOT NULL,
        HoTen NVARCHAR(100) NOT NULL,
        Email VARCHAR(100),
        SDT VARCHAR(20)
    )
END

-- Xóa dữ liệu cũ nếu có
DELETE FROM NGUOIDUNG

-- Thêm dữ liệu mẫu
INSERT INTO NGUOIDUNG (MaNguoiDung, TenDangNhap, MatKhau, HoTen, Email, SDT) VALUES
('ND001', 'admin', '123456', N'Nguyễn Văn Admin', 'admin@hotel.com', '0901234567'),
('ND002', 'staff1', '123456', N'Trần Thị Nhân Viên', 'staff1@hotel.com', '0912345678'),
('ND003', 'staff2', '123456', N'Lê Văn Nhân Viên', 'staff2@hotel.com', '0923456789');

-- Hiển thị kết quả
SELECT * FROM NGUOIDUNG 