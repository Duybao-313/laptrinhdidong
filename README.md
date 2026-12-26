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
│   ├── Models/         User, Category, Product, Customer, Order, OrderDetail
│   ├── Data/           SupermarketDbContext (DbSet + Data Seeding 15 dòng/bảng)
│   ├── Migrations/     InitialCreateDatabase (EF Core Code-First)
│   └── Program.cs      Cấu hình JWT Bearer + Swagger + DbContext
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
- **ApiClientService.CreateAuthenticatedClient()** và hàm `GetAuthenticatedClient()` trong mỗi Form:
  đính kèm Header `Authorization: Bearer <token>` vào mọi request gọi API được bảo vệ.
- **Phân quyền giao diện**: khi đăng nhập bằng `Cashier`, nút **Xóa** trên Form khách hàng
  bị khóa và đổi nhãn thành "Xóa (Chỉ Admin)"; tiêu đề Form hiển thị vai trò hiện tại.

### Buổi 3 — Tích hợp SQL Server & Entity Framework Core Code-First
- Cài đặt các gói **EF Core 8.0.11**: `Microsoft.EntityFrameworkCore.SqlServer`, `.Tools`, `.Design`.
- Ánh xạ **6 bảng chuẩn của đồ án** bằng Data Annotations: `Users`, `Categories`, `Products`,
  `Customers`, `Orders`, `OrderDetails` (khóa chính Identity, khóa ngoại, `[StringLength]`, `[Range]`...).
- **`SupermarketDbContext`** (`Data/SupermarketDbContext.cs`) khai báo 6 `DbSet`, tạo unique index cho
  `Username`, `Barcode`, `PhoneNumber`, `OrderCode` và **Data Seeding 15 dòng cho mỗi bảng**:

  | Bảng | Số dòng mồi | Ghi chú |
  |---|---|---|
  | `Users` | 15 | 3 Admin + 12 Cashier, mật khẩu `123456` lưu dạng băm SHA-256 |
  | `Categories` | 15 | 5 nhóm hàng gốc của Buổi 3 + 10 nhóm mở rộng |
  | `Products` | 15 | Mỗi sản phẩm thuộc một nhóm hàng (khóa ngoại `CategoryId`) |
  | `Customers` | 15 | 3 khách hàng mẫu + 12 khách hàng, đủ 4 hạng thẻ |
  | `Orders` | 15 | Hóa đơn `HD0001` – `HD0015`, tham chiếu `CustomerId` và `UserId` |
  | `OrderDetails` | 15 | Mỗi hóa đơn 1 dòng chi tiết, `TotalAmount` khớp `Quantity × UnitPrice` |

- **Migration `InitialCreateDatabase`** sinh CSDL `PhungDamDuyBaoMiniSupermarketDb` trên SQL Server.
- `CategoriesController` và `CustomersController` đã bỏ dữ liệu In-Memory, chuyển sang **EF Core
  async/await** (`ToListAsync`, `FindAsync`, `AnyAsync`, `SaveChangesAsync`, `AsNoTracking`).
- Giữ nguyên toàn bộ phân quyền JWT của Buổi 2; bổ sung kiểm tra trùng số điện thoại khách hàng
  trước khi ghi CSDL (`409 Conflict`).
- `FormCategoryManagement` / `FormCustomerManagement` không đổi giao diện — dữ liệu vẫn đi qua API
  nhưng được lưu vĩnh viễn xuống SQL Server, tắt/mở lại ứng dụng không mất dữ liệu.

## 3. Tài khoản mẫu

| Tài khoản | Mật khẩu | Vai trò | Quyền hạn |
|---|---|---|---|
| `admin` | `123456` | Admin | Toàn quyền (thêm/sửa/xóa/xem) |
| `cashier` | `123456` | Cashier | Xem, thêm, sửa; **không được xóa khách hàng** |

> Bảng `Users` cũng được nạp 15 tài khoản mẫu (`admin`, `cashier`, `cashier02`…`cashier12`,
> `manager01`, `manager02`) với mật khẩu `123456` lưu dạng băm SHA-256. API đăng nhập hiện vẫn
> kiểm tra tài khoản cố định trong `AuthController` như Buổi 2; việc chuyển đăng nhập sang đọc
> bảng `Users` sẽ thực hiện ở buổi sau.

## 4. Hướng dẫn chạy

1. Mở `Mini-Supermarket-PhungDamDuyBao.slnx` bằng Visual Studio.
2. Chuột phải Solution → **Set Startup Projects...** → chọn **Multiple startup projects** →
   đặt `MiniSuperMarketAPI` và `MiniSupermarket.WinForms` là **Start**.
3. Nhấn **F5**:
   - Backend chạy tại `https://localhost:7102` (Swagger: `/swagger`).
   - Client mở màn hình `FormLogin`; đăng nhập bằng tài khoản mẫu ở trên.

> **Lần chạy đầu tiên:** mở **Package Manager Console** (Default project = `MiniSuperMarketAPI`)
> và chạy `Update-Database` để tạo CSDL `PhungDamDuyBaoMiniSupermarketDb` kèm 15 dòng dữ liệu mồi
> cho mỗi bảng. Nếu CSDL đã tồn tại, lệnh này không thay đổi dữ liệu hiện có.

Hoặc chạy riêng Backend bằng dòng lệnh:

```powershell
dotnet ef database update --project MiniSuperMarketAPI --startup-project MiniSuperMarketAPI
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
| `POST /api/customers` trùng số điện thoại đã có | `409 Conflict` |
| `DELETE /api/customers/{id khách hàng vừa tạo}` bằng Token `cashier` | `403 Forbidden` |
| `DELETE /api/customers/{id khách hàng vừa tạo}` bằng Token `admin` | `204 No Content` |
| `GET /api/categories` (có Token) | `200 OK` — 15 danh mục đọc từ SQL Server |
| `GET /api/customers` (có Token) | `200 OK` — 15 khách hàng đọc từ SQL Server |
| Dừng API rồi chạy lại, gọi `GET /api/categories` | Dữ liệu vẫn nguyên vẹn (đọc từ SQL Server) |

## 6. Cấu hình

`MiniSuperMarketAPI/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=PhungDamDuyBaoMiniSupermarketDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "SupermarketSecretKeyDoAnMonHoc2026SecureString!!"
  }
}
```

> Nếu máy dùng tài khoản `sa` của phòng máy, thay chuỗi kết nối bằng
> `Server=.;Database=PhungDamDuyBaoMiniSupermarketDb;User Id=sa;Password=123456;MultipleActiveResultSets=true;TrustServerCertificate=True`.
>
> Lưu ý: khóa bí mật JWT ở trên chỉ dùng cho môi trường học tập. Khi triển khai thực tế,
> phải lưu Secret trong User Secrets / biến môi trường / Azure Key Vault, không commit vào Git.

## 7. Định hướng Buổi 4

- Xây dựng `ProductsController` CRUD đầy đủ, liên kết khóa ngoại với `Categories`.
- Thiết kế màn hình quản lý sản phẩm trên WinForms: đổ nhóm hàng vào ComboBox,
  tra cứu theo `Barcode`, lọc theo nhóm hàng.
- Tối ưu truy vấn bảng quan hệ bằng Eager Loading (`.Include(...)`).
- Chuyển `AuthController` sang xác thực bằng bảng `Users` trong SQL Server.
