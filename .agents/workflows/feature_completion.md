---
description: Workflow để hoàn thiện full tính năng Travel Management App (ASP.NET Core MVC + PostgreSQL)
---

# Workflow: Feature Completion - Travel Management App

## Bước 1: Phân tích codebase
1. List toàn bộ Controllers, Services, Repositories, Views
2. Đọc `Program.cs` để hiểu DI và middleware
3. Đọc `_Layout.cshtml` để hiểu navigation hiện tại
4. Ghi chú các tính năng còn thiếu

## Bước 2: Tạo DTOs mới
Tạo các file DTO trong thư mục `DTOs/`:
- `RegisterDTO.cs` – Code, Fullname, Email, Age, Password, ConfirmPassword
- `ChangePasswordDTO.cs` – OldPassword, NewPassword, ConfirmPassword
- `UpdateProfileDTO.cs` – Fullname, Email, Age

## Bước 3: Mở rộng Service/Repository
1. Thêm interface method vào `ICustomerService.cs` và `ILoginService.cs`
2. Implement trong `CustomerService.cs` và `LoginService.cs`
3. Thêm method vào `ICustomerRepository.cs` và `CustomerRepository.cs` nếu cần truy vấn mới

## Bước 4: Tạo/Cập nhật Controllers
1. Thêm `Register` (GET/POST) vào `LoginController.cs`
2. Tạo `ProfileController.cs` với các actions:
   - `Index` – xem thông tin profile
   - `Edit` (GET/POST) – chỉnh sửa profile
   - `ChangePassword` (GET/POST) – đổi mật khẩu
   - `Settings` (GET/POST) – cài đặt tài khoản

## Bước 5: Tạo Views
Tạo các views trong thư mục tương ứng với thiết kế đồng bộ layout hiện có:
- `Views/Login/Register.cshtml`
- `Views/Profile/Index.cshtml`
- `Views/Profile/Edit.cshtml`
- `Views/Profile/ChangePassword.cshtml`
- `Views/Profile/Settings.cshtml`

## Bước 6: Cập nhật Navigation (_Layout.cshtml)
- Thêm dropdown user menu với: Profile, Settings, Change Password, Logout
- Thêm link "Register" trên trang Login

## Bước 7: Bonus Features
- Landing page public đẹp
- Search/Filter nâng cao
- Toast notifications

## Bước 8: Build & Test
// turbo
```powershell
cd d:\Users\huynpde180519\fpt\PRN222\TravelManagementApp
dotnet build
```

## Bước 9: Kiểm tra thủ công
1. Mở `http://localhost:5000` (hoặc port app đang chạy)
2. Test đăng ký tài khoản mới
3. Test đăng nhập với user mới
4. Test xem và sửa profile
5. Test đổi mật khẩu
6. Test dropdown user menu
