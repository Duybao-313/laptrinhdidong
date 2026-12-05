# Mini Supermarket System

Đồ án môn học **Lập trình ứng dụng .NET Core** — Hệ thống quản lý siêu thị mini gồm
Web API Backend (ASP.NET Core 8) và ứng dụng desktop Client (WinForms).

## 1. Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSuperMarketAPI` | Web API Backend (ASP.NET Core 8.0, Swagger UI) |
| `MiniSupermarket.WinForms` | Ứng dụng desktop Client (WinForms, .NET 8.0) |

```
Mini-Supermarket-PhungDamDuyBao.slnx
├── MiniSuperMarketAPI/
│   ├── Controllers/    AuthController, CategoriesController, CustomersController
│   ├── Models/         Category, Customer
│   └── Program.cs      Cấu hình JWT Bearer + Swagger
└── MiniSupermarket.WinForms/
    ├── FormLogin                       Màn hình đăng nhập
    ├── FormCategoryManagement          Quản lý nhóm hàng
    ├── FormCustomerManagement          Quản lý khách hàng
    └── SessionManager.cs               SessionManager + ApiClientService
```

## 2. Chức năng đã hoàn thành

### Buổi 1 — CRUD cơ bản
- CRUD `Categories` (nhóm hàng) và `Customers` (khách hàng) trên Web API, dữ liệu In-Memory.
- Giao diện WinForms: tải danh sách, thêm, cập nhật, xóa, tìm kiếm.

### Buổi 2 — Bảo mật JWT & Phân quyền
- **AuthController** (`POST /api/auth/login`): cấp phát JWT Token ký bằng thuật toán **HS256**,
  chứa Claims `Name` và `Role`, thời hạn 2 giờ.
- **Cấu hình JwtBearer** trong `Program.cs`: `AddAuthentication()` + `AddJwtBearer()`,
  middleware `UseAuthentication()` chạy **trước** `UseAuthorization()`.
- **Swagger UI** có nút **Authorize** để dán Bearer Token và kiểm thử phân quyền.
- **`[Authorize]`** bảo vệ toàn bộ `CategoriesController`; hai endpoint kiểm tra vai trò:
  - `GET /api/categories/admin-dashboard` — chỉ `Admin` (Cashier nhận `403 Forbidden`).
  - `GET /api/categories/staff-pos` — `Admin` và `Cashier`.
- **Data Annotations** trên `Customer`: `[Required]`, `[StringLength]`, `[RegularExpression]`,
  `[Range]`; dữ liệu sai bị chặn tự động với `400 Bad Request`.
- **Phân quyền CustomersController**: cả lớp yêu cầu `Admin,Cashier`, riêng `DELETE` chỉ `Admin`.
- **FormLogin**: màn hình đăng nhập khởi chạy đầu tiên thay cho Form quản lý danh mục.
- **SessionManager**: lưu `JwtToken` và `CurrentRole` dùng chung toàn ứng dụng.
- **ApiClientService / GetAuthenticatedClient()**: đính kèm Header `Authorization: Bearer <token>`
  vào mọi request gọi API được bảo vệ.
- **Phân quyền giao diện**: khi đăng nhập bằng `Cashier`, nút **Xóa** trên Form khách hàng
  bị khóa và đổi nhãn thành "Xóa (Chỉ Admin)"; tiêu đề Form hiển thị vai trò hiện tại.

## 3. Tài khoản mẫu

| Tài khoản | Mật khẩu | Vai trò | Quyền hạn |
|---|---|---|---|
| `admin` | `123456` | Admin | Toàn quyền (thêm/sửa/xóa/xem) |
| `cashier` | `123456` | Cashier | Xem, thêm, sửa; **không được xóa khách hàng** |

## 4. Hướng dẫn chạy

1. Mở `Mini-Supermarket-PhungDamDuyBao.slnx` bằng Visual Studio.
2. Chuột phải Solution → **Set Startup Projects...** → chọn **Multiple startup projects** →
   đặt `MiniSuperMarketAPI` và `MiniSupermarket.WinForms` là **Start**.
3. Nhấn **F5**:
   - Backend chạy tại `https://localhost:7102` (Swagger: `/swagger`).
   - Client mở màn hình `FormLogin`; đăng nhập bằng tài khoản mẫu ở trên.

Hoặc chạy riêng Backend bằng dòng lệnh:

```powershell
dotnet run --project MiniSuperMarketAPI --launch-profile https
```

## 5. Kiểm chứng bảo mật trên Swagger UI

| Kịch bản | Kết quả mong đợi |
|---|---|
| `GET /api/categories` không kèm Token | `401 Unauthorized` |
| Đăng nhập `cashier` + gọi `GET /api/categories/staff-pos` | `200 OK` |
| Đăng nhập `cashier` + gọi `GET /api/categories/admin-dashboard` | `403 Forbidden` |
| Đăng nhập `admin` + gọi `GET /api/categories/admin-dashboard` | `200 OK` |
| `POST /api/customers` với `PhoneNumber = "12345"` | `400 Bad Request` (báo lỗi định dạng SĐT) |
| `POST /api/customers` với `RewardPoints = -10` | `400 Bad Request` (báo lỗi điểm tích lũy) |
| `DELETE /api/customers/1` bằng Token `cashier` | `403 Forbidden` |
| `DELETE /api/customers/1` bằng Token `admin` | `204 No Content` |

## 6. Cấu hình

`MiniSuperMarketAPI/appsettings.json`:

```json
{
  "JwtSettings": {
    "Secret": "SupermarketSecretKeyDoAnMonHoc2026SecureString!!"
  }
}
```

> Lưu ý: khóa bí mật ở trên chỉ dùng cho môi trường học tập. Khi triển khai thực tế,
> phải lưu Secret trong User Secrets / biến môi trường / Azure Key Vault, không commit vào Git.

## 7. Định hướng Buổi 3

- Tích hợp SQL Server & Entity Framework Core (Code-First + Migrations).
- Các bảng: `Users`, `Categories`, `Products`, `Customers`, `Orders`, `OrderDetails`.
- Thay dữ liệu In-Memory bằng LINQ truy vấn cơ sở dữ liệu quan hệ.
