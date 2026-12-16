# ☕ Highlands Coffee Management

**Ứng dụng quản lý cửa hàng Highlands Coffee** được xây dựng bằng C# Windows Forms và SQL Server, hỗ trợ quản lý các hoạt động cơ bản của cửa hàng thông qua giao diện desktop.

---

## 📌 Giới thiệu

Highlands Coffee Management là dự án quản lý cửa hàng cà phê, được phát triển nhằm hỗ trợ nhân viên quản lý sản phẩm, danh mục, bàn, đơn hàng, hóa đơn và thông tin nhân viên.

Dự án được xây dựng theo mô hình phân tầng, giúp tổ chức mã nguồn rõ ràng và thuận tiện cho việc bảo trì, phát triển.

## 🛠️ Công nghệ sử dụng

- **Ngôn ngữ:** C#
- **Giao diện:** Windows Forms (WinForms)
- **Nền tảng:** .NET
- **Cơ sở dữ liệu:** Microsoft SQL Server
- **Kết nối dữ liệu:** ADO.NET
- **IDE:** Visual Studio

## ✨ Chức năng chính

| Chức năng | Mô tả |
|---|---|
| Đăng nhập | Xác thực tài khoản người dùng |
| Dashboard | Hiển thị thông tin tổng quan |
| Bán hàng (POS) | Hỗ trợ tạo và xử lý đơn hàng |
| Quản lý danh mục | Thêm, sửa và quản lý danh mục sản phẩm |
| Quản lý sản phẩm | Quản lý thông tin sản phẩm |
| Quản lý bàn | Theo dõi và quản lý trạng thái bàn |
| Quản lý đơn hàng | Theo dõi thông tin đơn hàng |
| Quản lý nhân viên | Quản lý thông tin nhân viên |
| Quản lý hóa đơn | Theo dõi thông tin hóa đơn |

## 🖥️ Giao diện ứng dụng

### 1. Đăng nhập
<img width="836" height="596" alt="login" src="https://github.com/user-attachments/assets/c0dd51a7-8f05-4b03-b261-4c67e75e2edc" />

### 2. Dashboard
<img width="2560" height="1502" alt="dashboard" src="https://github.com/user-attachments/assets/4d989bfa-fb87-41fa-9388-80614870400c" />

### 3. Giao diện bán hàng (POS)
<img width="2560" height="1500" alt="pos" src="https://github.com/user-attachments/assets/e8c69bb1-fbda-4608-9a75-2207ce022d1f" />

### 4. Quản lý danh mục
<img width="2556" height="1502" alt="category" src="https://github.com/user-attachments/assets/e2760f32-5856-4567-b723-5de92fe01309" />

### 5. Quản lý sản phẩm
<img width="2560" height="1504" alt="product" src="https://github.com/user-attachments/assets/b4bc87e7-0f92-4644-944d-67ad2e17fe0e" />

### 6. Quản lý bàn
<img width="2560" height="1506" alt="table" src="https://github.com/user-attachments/assets/62b66488-aa5c-449b-bcdf-b564738ee3e1" />

### 7. Quản lý đơn hàng
<img width="2560" height="1504" alt="order" src="https://github.com/user-attachments/assets/9a911f4a-34b5-4745-af03-aa7c35d5db52" />

### 8. Quản lý nhân viên
<img width="2560" height="1502" alt="employee" src="https://github.com/user-attachments/assets/5dd680ef-3bc4-4bad-bbc9-b9e0657ef9f5" />

### 9. Quản lý hóa đơn
<img width="666" height="628" alt="invoice" src="https://github.com/user-attachments/assets/9b6927a1-392d-4bce-9129-dc5437bcf18f" />


## 🏗️ Cấu trúc dự án

```text
HighlandsCoffeeManagement/
│
├── HighlandsCoffee.DAL/       # Truy cập dữ liệu
├── HighlandsCoffee.BLL/       # Xử lý nghiệp vụ
├── HighlandsCoffee.Models/    # Các lớp dữ liệu
├── HighlandsCoffee.UI/        # Giao diện người dùng
│
├── docs/
│   └── screenshots/           # Ảnh giao diện ứng dụng
│
├── HighlandsCoffee.slnx
└── README.md
```

## ⚙️ Cài đặt và chạy chương trình

1. Cài đặt Visual Studio và SQL Server.
2. Clone repository về máy.
3. Mở file `HighlandsCoffee.slnx` bằng Visual Studio.
4. Chuẩn bị cơ sở dữ liệu theo cấu trúc của dự án.
5. Kiểm tra và cập nhật chuỗi kết nối trong `DatabaseHelper.cs` cho phù hợp với SQL Server trên máy.
6. Build solution và chạy dự án.

## 👨‍💻 Tác giả

**Highlands Coffee Management**

Dự án học tập thuộc lĩnh vực lập trình ứng dụng .NET.

---

⭐ *Thank you for visiting this repository!*
