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
│   ├── Controllers/    AuthController, CategoriesController, CustomersController,
│   │                   ProductsController, UsersController, OrdersController
│   ├── Models/         User, Category, Product, Customer, Order, OrderDetail
│   ├── Helpers/        PasswordHelper (băm mật khẩu SHA-256)
│   ├── Data/           SupermarketDbContext (DbSet + Data Seeding 15 dòng/bảng)
│   ├── Migrations/     InitialCreateDatabase, UpdateUsersRoleBasedAccounts
│   └── Program.cs      Cấu hình JWT Bearer + Swagger + DbContext
└── MiniSupermarket.WinForms/
    ├── FormLogin                       Màn hình đăng nhập
    ├── FormMainShell                   Khung Shell: Sidebar + Top Header + Main Content (RBAC)
    ├── FormPOS                         Bán hàng quầy POS (quét mã vạch, giỏ hàng, thanh toán F9)
    ├── FormProductManagement           Quản lý sản phẩm & kho hàng
    ├── FormCategoryManagement          Quản lý nhóm hàng
    ├── FormCustomerManagement          Quản lý khách hàng & tích điểm
    ├── FormUserManagement              Quản trị tài khoản & phân quyền (Admin)
    ├── FormQuickReport                 Báo cáo doanh thu nhanh theo ngày (Admin)
    ├── Models/ApiDtos.cs               ProductDto, UserDto, QuickReportDto, ApiMessageDto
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
- **Phân quyền CustomersController**: cả lớp yêu cầu `Admin,Cashier` cho các API đọc (POS tra cứu tích điểm);
  các thao tác ghi `POST` / `PUT` / `DELETE` đều `[Authorize(Roles = "Admin")]` — `Cashier` nhận `403 Forbidden`.
- **FormLogin**: màn hình đăng nhập khởi chạy đầu tiên thay cho Form quản lý danh mục.
- **SessionManager**: lưu `JwtToken` và `CurrentRole` dùng chung toàn ứng dụng.
- **ApiClientService.CreateAuthenticatedClient()** và hàm `GetAuthenticatedClient()` trong mỗi Form:
  đính kèm Header `Authorization: Bearer <token>` vào mọi request gọi API được bảo vệ.
- **Phân quyền giao diện**: khi đăng nhập bằng `Cashier`, toàn bộ nút ghi trên Form khách hàng
  (**Thêm mới / Cập nhật / Xóa**) bị khóa và đổi nhãn thành "(Chỉ Admin)", các ô nhập liệu chuyển
  sang chỉ đọc — `Cashier` chỉ được xem và tra cứu khách hàng; tiêu đề Form hiển thị vai trò hiện tại.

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

### Buổi 4 — WinForms Shell (Sidebar & Main Workspace), nhúng Form động & phân quyền RBAC
- **`FormMainShell`** — kiến trúc Single-Form Shell gồm 3 vùng:
  - `panelSidebar` (Dock = Left, Width = 230, màu xanh đen `24,30,48`): logo MiniMart POS,
    6 nút chức năng (`btnPOS`, `btnCategory`, `btnProduct`, `btnCustomer`, `btnReports`,
    `btnUserManage`) và `panelUserFooter` chứa `btnLogout`.
  - `panelTopHeader` (Dock = Top, Height = 60): `lblTitle` đồng bộ tên nghiệp vụ và `lblUserInfo`
    hiển thị nhân viên + vai trò đang đăng nhập.
  - `panelMainContent` (Dock = Fill): vùng nhúng động các Form con.
- **Nhúng Form con động (`OpenChildForm`)**: đóng Form con cũ trước khi mở Form mới, đặt
  `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`, thêm vào `panelMainContent`
  và gọi `Show()` — không mở cửa sổ rời rạc.
- **Tô sáng nút đang chọn (`HighlightActiveButton`)**: nút menu đang mở đổi nền xanh `41,100,180`,
  các nút còn lại trả về màu gốc; tiêu đề `lblTitle` cập nhật theo từng nghiệp vụ.
- **RBAC giao diện (`ApplyRolePermissions`) + màn hình mặc định (`OpenDefaultScreenByRole`)**:

  | Vai trò | Form khởi chạy mặc định | Các Form được cấp phép mở | Quyền hạn bị ngăn chặn tuyệt đối |
  |---|---|---|---|
  | Admin | `FormCategoryManagement` | `FormPOS`, `FormCategoryManagement`, `FormProductManagement`, `FormCustomerManagement`, `FormQuickReport`, `FormUserManagement` | Không bị chặn (toàn quyền hệ thống) |
  | Cashier | `FormPOS` | `FormPOS`, `FormCustomerManagement` (chỉ xem & tra cứu) | Quản lý kho, sửa giá sản phẩm, xem báo cáo doanh thu, quản lý tài khoản, **thêm/sửa/xóa khách hàng** (chỉ được tính tiền ở POS) |
  | Warehouse | `FormProductManagement` | `FormProductManagement`, `FormCategoryManagement` | Bán hàng POS, xem doanh thu, tạo tài khoản, quản lý khách hàng |

- **Phân quyền hai lớp (Defense-in-Depth)**: ngoài việc ẩn nút trên Sidebar, mọi sự kiện
  `btn*_Click` đều kiểm tra lại `SessionManager.CurrentRole` (`HasRole`) trước khi mở Form con;
  riêng `btnReports_Click` hiển thị thông báo *"Bạn không có quyền xem dữ liệu tài chính của siêu thị!"*
  khi không phải Admin. Backend cũng chặn bằng `[Authorize(Roles = "...")]`.
- **Các Form con nghiệp vụ động**:
  - `FormPOS`: quét mã vạch + Enter để tra cứu sản phẩm và thêm vào giỏ, chọn khách hàng thân thiết
    theo SĐT để tích điểm, tính tiền thừa, thanh toán bằng nút **THANH TOÁN (F9)** hoặc phím **F9**,
    hủy giỏ hàng.
  - `FormPOS` — **tra cứu sản phẩm khi mã vạch bị mất**: ô `Tên sản phẩm` (`txtSearchProductName`,
    nhấn Enter để tìm) + `ComboBox` `Loại hàng` (`cboCategoryFilter`, chọn là lọc ngay) + nút
    **🔍 Tìm hàng**, kết quả đổ vào lưới `dgvProductLookup` (Mã vạch, Tên sản phẩm, Đơn giá, Tồn, Loại hàng)
    qua API `GET /api/products/search?keyword=&categoryId=`; nhấn đúp vào sản phẩm hoặc chọn dòng rồi bấm
    **THÊM VÀO GIỎ** để thêm vào giỏ hàng (dùng chung logic kiểm tra tồn kho với quét mã vạch); sau khi
    thanh toán thành công danh sách tra cứu được làm mới để cập nhật tồn kho.
  - `FormProductManagement`: tìm theo mã vạch, lọc theo nhóm hàng, xem danh sách sản phẩm kèm tồn kho,
    thêm/sửa/xóa sản phẩm và chọn nhóm hàng bằng ComboBox.
  - `FormUserManagement`: danh sách tài khoản, tạo tài khoản mới (Admin/Cashier/Warehouse),
    đặt lại mật khẩu về `123456`, khóa/mở khóa tài khoản.
  - `FormQuickReport`: chọn ngày bằng `DateTimePicker`, xem 3 thẻ KPI **Tổng số hóa đơn**,
    **Tổng doanh thu**, **Mặt hàng bán chạy nhất**; chỉ Admin gọi được API báo cáo.
- **Backend bổ sung cho Buổi 4**:
  - `AuthController`: xác thực trực tiếp từ bảng `Users` trong SQL Server (băm SHA-256), kiểm tra
    `IsActive`, trả về `token`, `role`, `username`, `fullName`.
  - `ProductsController`: CRUD sản phẩm + `GET /api/products/barcode/{barcode}` cho POS +
    `GET /api/products/search?keyword=&categoryId=`; ghi dữ liệu chỉ cho `Admin,Warehouse`.
  - `UsersController` (`[Authorize(Roles = "Admin")]`): `GET /api/users`, `POST /api/users`,
    `POST /api/users/{id}/reset-password`, `PUT /api/users/{id}/toggle-lock` (chặn tự khóa tài khoản
    đang đăng nhập và khóa Admin hoạt động cuối cùng).
  - `OrdersController`: `POST /api/orders/checkout` (Admin/Cashier — tạo hóa đơn + chi tiết, trừ tồn kho,
    cộng điểm tích lũy trong `SqlTransaction`/EF transaction, xử lý khách vãng lai) và
    `GET /api/orders/report?date=yyyy-MM-dd` (chỉ Admin — thống kê theo ngày).
  - `CustomersController`: bổ sung `GET /api/customers/phone/{phone}` để POS tra cứu khách hàng;
    các API đọc mở cho `Admin,Cashier`, còn `POST /api/customers`, `PUT /api/customers/{id}`,
    `DELETE /api/customers/{id}` chỉ `Admin` — `Cashier` chỉ được tính tiền, không được cập nhật khách hàng.
  - `FormCustomerManagement`: phân quyền hai lớp — với `Cashier` thì khóa nút Thêm mới/Cập nhật/Xóa,
    chuyển ô nhập sang chỉ đọc (`ApplyRolePermissions`), đồng thời mọi handler `btnAdd_Click`,
    `btnUpdate_Click`, `btnDelete_Click` đều gọi `EnsureAdminPermission()` trước khi gọi API.
  - Migration `UpdateUsersRoleBasedAccounts`: cập nhật 15 tài khoản mẫu phân quyền đúng bảng bên dưới.
- **Đăng xuất**: `btnLogout` xóa sạch `SessionManager` (token, username, vai trò, header Bearer),
  quay về `FormLogin`.

## 3. Tài khoản mẫu (15 dòng kiểm thử phân quyền)

Mật khẩu ban đầu của cả 15 tài khoản là `123456` (lưu dạng băm SHA-256 trong bảng `Users`).

| STT | Username | Họ và tên | Vai trò | Phạm vi chức năng |
|---|---|---|---|---|
| 1 | `admin01` | Nguyễn Quản Trị | Admin | Toàn quyền toàn bộ hệ thống |
| 2 | `admin02` | Trần Giám Đốc | Admin | Toàn quyền toàn bộ hệ thống |
| 3 | `cashier01` | Lê Thu Ngân | Cashier | Màn hình POS, Khách hàng thành viên |
| 4 | `cashier02` | Phạm Bán Hàng | Cashier | Màn hình POS, Khách hàng thành viên |
| 5 | `cashier03` | Hoàng Thu Ngân | Cashier | Màn hình POS, Khách hàng thành viên |
| 6 | `cashier04` | Vũ Thị Quầy | Cashier | Màn hình POS, Khách hàng thành viên |
| 7 | `cashier05` | Đỗ Bán Lẻ | Cashier | Màn hình POS, Khách hàng thành viên |
| 8 | `ware01` | Ngô Quản Kho | Warehouse | Sản phẩm, Nhóm hàng, Nhập xuất kho |
| 9 | `ware02` | Bùi Kiểm Kê | Warehouse | Sản phẩm, Nhóm hàng, Nhập xuất kho |
| 10 | `ware03` | Dương Thủ Kho | Warehouse | Sản phẩm, Nhóm hàng, Nhập xuất kho |
| 11 | `ware04` | Lý Nhập Hàng | Warehouse | Sản phẩm, Nhóm hàng, Nhập xuất kho |
| 12 | `admin_backup` | Đặng Hỗ Trợ | Admin | Toàn quyền toàn bộ hệ thống |
| 13 | `cashier06` | Hồ Ca Chiều | Cashier | Màn hình POS, Khách hàng thành viên |
| 14 | `ware05` | Trương Vận Chuyển | Warehouse | Sản phẩm, Nhóm hàng, Nhập xuất kho |
| 15 | `supervisor` | Mai Giám Sát | Admin | Toàn quyền toàn bộ hệ thống |

> Các tài khoản cũ (`admin`, `cashier`, `manager01`…) đã được thay bằng bộ 15 tài khoản trên
> thông qua migration `UpdateUsersRoleBasedAccounts`.

## 4. Hướng dẫn chạy

1. Mở `Mini-Supermarket-PhungDamDuyBao.slnx` bằng Visual Studio.
2. Chuột phải Solution → **Set Startup Projects...** → chọn **Multiple startup projects** →
   đặt `MiniSuperMarketAPI` và `MiniSupermarket.WinForms` là **Start**.
3. Nhấn **F5**:
   - Backend chạy tại `https://localhost:7102` (Swagger: `/swagger`).
   - Client mở màn hình `FormLogin`; đăng nhập bằng tài khoản mẫu ở trên.

> **Lần chạy đầu tiên / sau khi cập nhật Buổi 4:** mở **Package Manager Console**
> (Default project = `MiniSuperMarketAPI`) và chạy `Update-Database` để tạo CSDL
> `PhungDamDuyBaoMiniSupermarketDb` (nếu chưa có) và áp dụng migration
> `UpdateUsersRoleBasedAccounts` cập nhật bộ 15 tài khoản phân quyền của Buổi 4.
> Nếu CSDL đã ở bản mới nhất, lệnh này không thay đổi dữ liệu hiện có.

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

### Kiểm chứng Buổi 4 (RBAC & Shell)

| Kịch bản | Kết quả mong đợi |
|---|---|
| Đăng nhập `admin01 / 123456` | `200 OK`, `role = Admin`; FormMainShell hiện đủ 6 nút và mở mặc định `FormCategoryManagement` |
| Đăng nhập `cashier01 / 123456` | Sidebar chỉ hiện `btnPOS`, `btnCustomer`; mở mặc định `FormPOS` |
| Đăng nhập `ware01 / 123456` | Sidebar chỉ hiện `btnCategory`, `btnProduct`; mở mặc định `FormProductManagement` |
| `GET /api/users` bằng Token `cashier01` | `403 Forbidden` |
| `GET /api/orders/report?date=2026-11-01` bằng Token `cashier01` | `403 Forbidden` |
| `GET /api/orders/report?date=2026-11-01` bằng Token `admin01` | `200 OK` — tổng hợp số hóa đơn, doanh thu, mặt hàng bán chạy |
| `POST /api/products` bằng Token `cashier01` | `403 Forbidden` |
| `POST /api/products` bằng Token `ware01` | `201 Created` |
| `GET /api/products/barcode/8934563130021` | `200 OK` — trả về sản phẩm cho màn hình POS |
| `GET /api/products/search?keyword=Coca` bằng Token `cashier01` | `200 OK` — tìm theo tên sản phẩm (không cần mã vạch) |
| `GET /api/products/search?categoryId=2` bằng Token `cashier01` | `200 OK` — lọc sản phẩm theo loại hàng |
| POS: nhập tên/chọn loại hàng → nhấn đúp sản phẩm trong lưới tra cứu | Sản phẩm được thêm vào giỏ, tổng tiền cập nhật |
| `POST /api/orders/checkout` bằng Token `cashier01` | `200 OK` — tạo hóa đơn, trừ tồn kho, cộng điểm khách hàng |
| `GET /api/customers`, `GET /api/customers/phone/{phone}` bằng Token `cashier01` | `200 OK` — Cashier chỉ được xem & tra cứu khách hàng |
| `POST /api/customers` bằng Token `cashier01` | `403 Forbidden` |
| `PUT /api/customers/{id}` bằng Token `cashier01` | `403 Forbidden` — dữ liệu khách hàng không thay đổi |
| `DELETE /api/customers/{id}` bằng Token `cashier01` | `403 Forbidden` |
| `POST` / `PUT` / `DELETE /api/customers` bằng Token `admin01` | `201 Created` / `204 No Content` / `204 No Content` |
| Đăng nhập `cashier01`, mở `FormCustomerManagement` | Nút Thêm mới/Cập nhật/Xóa bị khóa, đổi nhãn "(Chỉ Admin)", ô nhập liệu chỉ đọc |
| Tắt/mở khóa tài khoản rồi đăng nhập lại | Tài khoản bị khóa nhận `401 Unauthorized` với thông báo tài khoản đang bị khóa |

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

## 7. Định hướng Buổi 5

- Hoàn thiện nghiệp vụ **ADO.NET nâng cao**, báo cáo thống kê bằng **Stored Procedure & SqlDataReader**.
- Giao dịch thanh toán quầy POS bằng **SqlTransaction chuẩn ACID** kết nối trực tiếp với
  `FormPOS` và `FormQuickReport`.
- Mở rộng báo cáo hiệu suất ca bán và các tiêu chí thống kê chuyên sâu.
