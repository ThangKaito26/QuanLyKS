# Hệ thống Đăng nhập - Hotel Management System

## Tổng quan
Hệ thống đăng nhập được tích hợp vào ứng dụng Quản lý Khách sạn với giao diện hiện đại và đồng bộ với thiết kế tổng thể của hệ thống.

## Tính năng

### 🔐 Đăng nhập
- **Xác thực người dùng**: Kiểm tra tên đăng nhập và mật khẩu từ cơ sở dữ liệu
- **Thông báo chào mừng**: Hiển thị tên người dùng sau khi đăng nhập thành công
- **Xử lý lỗi**: Thông báo rõ ràng khi thông tin đăng nhập không đúng

### 📝 Đăng ký
- **Tạo tài khoản mới**: Đăng ký người dùng mới với đầy đủ thông tin
- **Xác thực dữ liệu**: Kiểm tra tính hợp lệ của thông tin nhập vào
- **Kiểm tra trùng lặp**: Đảm bảo tên đăng nhập không bị trùng
- **Tạo mã người dùng tự động**: Tạo mã người dùng duy nhất

### 🎨 Giao diện
- **Thiết kế hiện đại**: Giao diện tối với màu xanh dương đặc trưng
- **Chuyển đổi mượt mà**: Chuyển đổi giữa chế độ đăng nhập và đăng ký
- **Responsive**: Tự động điều chỉnh kích thước form
- **UX thân thiện**: Các trường nhập liệu rõ ràng và dễ sử dụng

## Cấu trúc dữ liệu

### Bảng NGUOIDUNG
```sql
CREATE TABLE NGUOIDUNG (
    MaNguoiDung VARCHAR(10) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(50) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    Email VARCHAR(100),
    SDT VARCHAR(20)
)
```

### Dữ liệu mẫu
- **Admin**: `admin` / `123456`
- **Staff 1**: `staff1` / `123456`
- **Staff 2**: `staff2` / `123456`

## Cài đặt và sử dụng

### 1. Tạo bảng dữ liệu
Chạy script SQL `CreateNGUOIDUNGTable.sql` để tạo bảng và dữ liệu mẫu:

```sql
-- Tạo bảng NGUOIDUNG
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

-- Thêm dữ liệu mẫu
INSERT INTO NGUOIDUNG (MaNguoiDung, TenDangNhap, MatKhau, HoTen, Email, SDT) VALUES
('ND001', 'admin', '123456', N'Nguyễn Văn Admin', 'admin@hotel.com', '0901234567'),
('ND002', 'staff1', '123456', N'Trần Thị Nhân Viên', 'staff1@hotel.com', '0912345678'),
('ND003', 'staff2', '123456', N'Lê Văn Nhân Viên', 'staff2@hotel.com', '0923456789');
```

### 2. Chạy ứng dụng
- Ứng dụng sẽ khởi động với form đăng nhập
- Sử dụng tài khoản mẫu để đăng nhập
- Hoặc đăng ký tài khoản mới

### 3. Quy trình đăng nhập
1. Nhập tên đăng nhập và mật khẩu
2. Nhấn "Đăng nhập"
3. Nếu thành công, hệ thống sẽ mở form chính
4. Nếu thất bại, thông báo lỗi sẽ hiển thị

### 4. Quy trình đăng ký
1. Nhấn "Chưa có tài khoản? Đăng ký ngay"
2. Điền đầy đủ thông tin:
   - Tên đăng nhập (không được trùng)
   - Mật khẩu (tối thiểu 6 ký tự)
   - Xác nhận mật khẩu
   - Họ và tên
   - Email
   - Số điện thoại
3. Nhấn "Đăng ký"
4. Nếu thành công, chuyển về form đăng nhập

## Tính năng bảo mật

### ✅ Đã triển khai
- Xác thực dữ liệu đầu vào
- Kiểm tra trùng lặp tên đăng nhập
- Mật khẩu tối thiểu 6 ký tự
- Xác nhận mật khẩu
- Thông báo lỗi rõ ràng

### 🔄 Có thể cải thiện
- Mã hóa mật khẩu (hash)
- Giới hạn số lần đăng nhập sai
- Captcha cho đăng ký
- Xác thực email
- Phân quyền người dùng

## Màu sắc và thiết kế

### Bảng màu chính
- **Nền chính**: `#2D3748` (Dark Blue)
- **Nền form**: `#1A202C` (Darker Blue)
- **Nền input**: `#2A3242` (Medium Blue)
- **Màu chính**: `#3182CE` (Blue)
- **Màu lỗi**: `#E04F5F` (Red)
- **Màu chữ**: `#FFFFFF` (White)
- **Màu chữ phụ**: `#A0AEC0` (Gray)

### Typography
- **Tiêu đề**: 24px, Bold
- **Nhãn**: 10px, Bold
- **Input**: 12px, Regular
- **Nút**: 12px, Bold

## Xử lý lỗi

### Các loại lỗi được xử lý
1. **Lỗi kết nối database**: Hiển thị thông báo lỗi kết nối
2. **Thông tin không đầy đủ**: Yêu cầu nhập đầy đủ thông tin
3. **Mật khẩu không khớp**: Kiểm tra xác nhận mật khẩu
4. **Tên đăng nhập trùng**: Kiểm tra tên đăng nhập đã tồn tại
5. **Mật khẩu quá ngắn**: Yêu cầu mật khẩu tối thiểu 6 ký tự
6. **Đăng nhập sai**: Thông báo tên đăng nhập hoặc mật khẩu không đúng

## Tích hợp với hệ thống

### Luồng hoạt động
1. **Khởi động**: `Program.cs` → `FormLogin`
2. **Đăng nhập thành công**: `FormLogin` → `Form1` (Main Form)
3. **Thoát**: Đóng toàn bộ ứng dụng

### Kết nối dữ liệu
- Sử dụng `QLKSDataSet` và `NGUOIDUNGTableAdapter`
- Kết nối qua `Properties.Settings.Default.QLKSConnectionString`
- Tự động refresh dữ liệu khi cần thiết

## Hướng dẫn phát triển

### Thêm tính năng mới
1. Mở `FormLogin.cs`
2. Thêm logic xử lý trong các method tương ứng
3. Cập nhật giao diện trong `FormLogin.Designer.cs`
4. Test tính năng mới

### Tùy chỉnh giao diện
1. Chỉnh sửa màu sắc trong `FormLogin.Designer.cs`
2. Thay đổi font chữ và kích thước
3. Điều chỉnh layout và spacing

### Bảo mật nâng cao
1. Thêm mã hóa mật khẩu
2. Implement session management
3. Thêm logging cho hoạt động đăng nhập
4. Tích hợp với hệ thống phân quyền

## Kết luận

Hệ thống đăng nhập đã được tích hợp hoàn chỉnh với:
- ✅ Giao diện hiện đại và thân thiện
- ✅ Xử lý lỗi toàn diện
- ✅ Tích hợp với cơ sở dữ liệu
- ✅ Hỗ trợ đăng ký tài khoản mới
- ✅ Thiết kế đồng bộ với hệ thống chính

Hệ thống sẵn sàng để sử dụng và có thể mở rộng thêm các tính năng bảo mật nâng cao trong tương lai. 