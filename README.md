# ☕ NỀN TẢNG ĐẶT ĐỒ UỐNG TRỰC TUYẾN CAFESHOP: ASP.NET CORE 8, MYSQL, REDIS & REACT
> **Học phần:** Phát triển phần mềm mã nguồn mở (**PTPMMNM**)  
> **Hình thức thực hiện:** Cá nhân  
> **Kiến trúc:** Clean Layered Architecture (Controller → Service → Repository / Unit of Work → EF Core) & SPA (React + Vite)  

---

## 🌟 TỔNG QUAN HỆ THỐNG

Dự án cung cấp hệ thống Fullstack hoàn chỉnh phục vụ nền tảng quản lý quán cà phê và đặt đồ uống trực tuyến với đầy đủ phân hệ cho Khách hàng, Nhân viên và Quản trị viên:
* **Xác thực & Phân quyền (Auth & RBAC):** Đăng ký/đăng nhập bảo mật bằng **BCrypt** (`BCrypt.Net-Next`), cấp phát **JWT Bearer Token**, phân quyền chi tiết theo vai trò (`ADMIN`, `STAFF`, `USER`) và 14 mã quyền (`Permissions`).
* **Thực đơn & Tùy biến đồ uống:** Quản lý 6 danh mục đồ uống, 30 sản phẩm, đa dạng kích cỡ (`S`, `M`, `L`) và 10 loại Topping kèm kiểm soát tồn kho đồng bộ.
* **Giỏ hàng, Voucher & Thanh toán:** Tùy biến món trong giỏ hàng, áp dụng mã giảm giá (`Voucher` / `UserVoucher`), tính cước phí giao hàng theo khoảng cách GPS (`Addresses` & `StoreProfiles`), hỗ trợ thanh toán **VNPay Sandbox** và tiền mặt.
* **Điều phối đơn hàng & Realtime (SignalR):** Nhân viên/Admin theo dõi và cập nhật trạng thái xử lý đơn hàng, lưu lịch sử trạng thái (`OrderStatusHistory`) và thông báo theo thời gian thực qua **SignalR**.
* **Tối ưu hiệu năng & Lưu trữ:** Tích hợp **Redis Distributed Cache** tăng tốc truy xuất dữ liệu, lưu trữ hình ảnh sản phẩm/topping/tin tức trên **Cloudinary** và thống kê doanh thu trên Dashboard quản trị.

---

## 🏗️ CÔNG NGHỆ ÁP DỤNG (TECH STACK)

| Tầng hệ thống | Công nghệ sử dụng | Vai trò & Đặc tính |
| :--- | :--- | :--- |
| **Backend Framework** | **ASP.NET Core 8 Web API (C#)** | RESTful API hiệu năng cao, Dependency Injection, Middleware Pipeline chuẩn hóa |
| **Frontend Framework** | **React 19 + Vite 8** | Giao diện SPA hiện đại, tốc độ build nhanh |
| **UI & Styling** | **Ant Design 6 + Tailwind CSS 4** | Hệ thống component quản trị và giao diện người dùng responsive |
| **State & Form** | **Redux Toolkit + Formik + Yup** | Quản lý trạng thái toàn cục, giỏ hàng, xác thực và validate form |
| **Cơ sở dữ liệu** | **MySQL 8.0** | Hệ quản trị CSDL quan hệ (29 bảng, `utf8mb4_unicode_ci`) |
| **ORM & Data Access** | **Entity Framework Core 8 + Pomelo** | Ánh xạ đối tượng CSDL theo mẫu **Repository Pattern** & **Unit of Work** |
| **Caching** | **Redis 7 (StackExchange.Redis)** | Distributed Cache (`IDistributedCache` & `IRedisCacheService`) |
| **Realtime & Map** | **SignalR + Mapbox GL** | Cập nhật thông báo đơn hàng thời gian thực và định vị bản đồ giao hàng |
| **Security & Auth** | **JWT Bearer + BCrypt.Net-Next** | Băm mật khẩu an toàn, ký số và xác thực Token |
| **Media & Mapping** | **CloudinaryDotNet + AutoMapper** | Upload/quản lý ảnh trên Cloud và ánh xạ Entity ↔ DTO |
| **Payment Gateway** | **VNPay Sandbox** | Tích hợp cổng thanh toán trực tuyến VNPay |
| **Containerization** | **Docker & Docker Compose + Nginx** | Đóng gói đồng bộ MySQL, Redis, Backend (.NET 8) và Frontend (Nginx) |
| **Testing** | **xUnit + Moq** | Kiểm thử đơn vị (Unit Test) cho tầng Service |

---

## 📂 CẤU TRÚC THƯ MỤC DỰ ÁN

```text
PTPMMNM/
├── BE_2/CafeShop/                      # BACKEND SOLUTION (.NET 8)
│   ├── CafeShop/                       # PRESENTATION LAYER: Web API Host
│   │   ├── Controllers/                # REST API Endpoints (Auth, User/, Admin/, Public)
│   │   ├── Filters/                    # Action Filters & Permission Filters
│   │   ├── Hubs/                       # SignalR Hubs (NotificationHub)
│   │   ├── Mapper/                     # AutoMapper Profiles
│   │   ├── Realtime/                   # SignalR Service Implementation
│   │   ├── appsettings.json            # Cấu hình DB, JWT, Redis, Cloudinary, VNPay
│   │   └── Program.cs                  # Điểm khởi chạy, DI Container & Middleware Pipeline
│   ├── CafeShop.Service/               # BUSINESS LAYER: Xử lý nghiệp vụ & Caching
│   │   ├── IService/                   # Service Interfaces (User, Admin, Public, Notification)
│   │   ├── Service/                    # Service Implementations
│   │   └── Helpers/                    # Tiện ích hỗ trợ nghiệp vụ
│   ├── CafeShop.Data/                  # DATA ACCESS LAYER: EF Core & Repository
│   │   ├── ApplicationDbContext.cs     # DbContext ánh xạ CSDL MySQL
│   │   └── Repository/                 # Generic Repository & UnitOfWork
│   ├── CafeShop.Model/                 # DOMAIN LAYER: Entities (Models)
│   ├── CafeShop.DTO/                   # CONTRACT LAYER: Request/Response DTOs
│   ├── CafeShop.Uitls/                 # SHARED LAYER: Constants, Enums, Helpers
│   ├── CafeShop.Test/                  # UNIT TESTS (xUnit + Moq)
│   │   └── Services/                   # Test cho News, Voucher, Feedback, OrderRealtime...
│   ├── CafeShop.sln                    # Visual Studio Solution
│   └── Dockerfile                      # Dockerfile build Backend .NET 8
├── FE/Cafe/                            # FRONTEND APPLICATION (React 19 + Vite)
│   ├── src/
│   │   ├── components/                 # UI Components theo từng phân hệ
│   │   ├── pages/                      # Các trang (Home, Product, Cart, Checkout, Admin, Staff...)
│   │   ├── redux/                      # Store, Slices & Actions
│   │   ├── services/                   # Axios BaseService, SignalR Service, API Services
│   │   ├── templates/                  # Layout Templates (User, Staff, Admin)
│   │   └── utils/                      # Auth, Constants, Helpers, Route Guards
│   ├── Dockerfile                      # Multi-stage build Node -> Nginx
│   ├── nginx.conf                      # Cấu hình Nginx phục vụ SPA
│   └── package.json                    # Danh mục thư viện Frontend
├── db-init/                            # KHỞI TẠO CSDL MYSQL TỰ ĐỘNG
│   ├── 01_schema.sql                   # Script DDL tạo 29 bảng & ràng buộc toàn vẹn
│   └── 02_seed_data_only.sql           # Script nạp dữ liệu mẫu (Users, Menu, 150 Orders...)
├── DTPM/                               # Tài liệu đặc tả & báo cáo phân tích thiết kế
├── .env                                # Biến môi trường dùng cho Docker Compose
└── docker-compose.yml                  # Điều phối 4 containers: MySQL, Redis, Backend, Frontend
```

---

## 🚀 HƯỚNG DẪN CẤU HÌNH & KHỞI CHẠY HỆ THỐNG

### 1. Yêu cầu môi trường
* **Nếu chạy qua Docker (Khuyên dùng):** Docker Desktop & Docker Compose.
* **Nếu chạy cục bộ (Local):**
  * **.NET SDK:** Phiên bản `8.0` trở lên (khuyên dùng `.NET 8/9 SDK` để chạy cả Backend và `CafeShop.Test`).
  * **Node.js:** Phiên bản `18+` hoặc `20+`.
  * **Database & Cache:** `MySQL 8.0+` và `Redis 7+`.

---

### 2. Cấu hình biến môi trường (`.env`)
File `.env` tại thư mục gốc đang cấu hình sẵn các thông số cho Docker Compose:
```ini
# MySQL Configuration
MYSQL_ROOT_PASSWORD=KxdqP_92#vX_Root_Secure_2026
MYSQL_DATABASE=CafeShopDB
MYSQL_USER=cafeshop_user
MYSQL_PASSWORD=SecurePassword_123!

# Frontend Configuration
VITE_API_URL=http://localhost:8080
```
*(Nếu chạy cục bộ không qua Docker, kiểm tra lại chuỗi kết nối `ConnectionStrings:DefaultConnection` và `Redis:ConnectionString` trong [appsettings.json](BE_2/CafeShop/CafeShop/appsettings.json)).*

---

### 3. Khởi chạy hệ thống (Chọn 1 trong 2 cách)

#### 🌟 CÁCH 1: Khởi chạy toàn bộ bằng Docker Compose (Khuyên dùng — Nhanh nhất)
Mở Terminal tại thư mục gốc `PTPMMNM/` và chạy:
```bash
docker compose up -d --build
```
Docker Compose sẽ tự động:
1. Khởi chạy **MySQL 8.0** tại cổng `3306` và tự động thực thi `db-init/01_schema.sql` + `db-init/02_seed_data_only.sql` để tạo bảng và nạp dữ liệu mẫu.
2. Khởi chạy **Redis 7** tại cổng `6379`.
3. Build & chạy **ASP.NET Core Backend** tại cổng `8080`.
4. Build & chạy **React Frontend (Nginx)** tại cổng `5173`.

---

#### 💻 CÁCH 2: Khởi chạy cục bộ (Local Development)

1. **Khởi tạo Database & Redis:**
   * Đảm bảo MySQL 8.0 (`3306`) và Redis (`6379`) đang chạy.
   * Tạo database `CafeShopDB` và chạy lần lượt 2 file SQL trong thư mục `db-init/`:
     1. `db-init/01_schema.sql`
     2. `db-init/02_seed_data_only.sql`

2. **Chạy Backend (.NET 8 Web API):**
   ```bash
   cd BE_2/CafeShop/CafeShop
   dotnet restore
   dotnet run
   ```
   *(Backend mặc định lắng nghe theo cấu hình launchSettings / cổng `8080` hoặc HTTPS tương ứng).*

3. **Chạy Frontend (React + Vite):**
   Mở một Terminal mới:
   ```bash
   cd FE/Cafe
   npm install
   npm run dev
   ```
   Frontend sẽ chạy tại `http://localhost:5173`.

---

## 🔑 TÀI KHOẢN MẪU ĐỂ ĐĂNG NHẬP & TEST NGAY (SEED DATA)

Sau khi nạp `db-init/02_seed_data_only.sql`, hệ thống có sẵn các tài khoản thử nghiệm (mật khẩu chung: `String123!`):

| Vai trò (Role) | Tên đăng nhập | Email đăng nhập | Mật khẩu | Thông tin chi tiết |
| :--- | :--- | :--- | :--- | :--- |
| **Quản trị viên (ADMIN)** | `admin1` | `admin1@cafeshop.vn` | `string123` | Nguyễn Quốc Bảo — Toàn quyền hệ thống (14 Permissions) |
| **Quản trị viên (ADMIN)** | `admin2` | `admin2@cafeshop.vn` | `string123` | Trần Thị Thu Hà — Quản trị viên |
| **Nhân viên (STAFF)** | `staff1` | `staff1@cafeshop.vn` | `string123` | Lê Minh Tuấn — Xử lý đơn hàng, xem sản phẩm, kiểm duyệt đánh giá |
| **Khách hàng (USER)** | `khach01` | `ngocanh@gmail.com` | `string123` | Phạm Ngọc Anh (cùng các tài khoản `khach02` → `khach07`) |

*Ngoài ra, dữ liệu mẫu đã bao gồm sẵn **6 danh mục đồ uống**, **30 sản phẩm** (đủ 3 size S/M/L), **10 toppings**, **150 đơn hàng COMPLETED** và các đánh giá (Feedbacks) thực tế.*

---

## 📖 TRUY CẬP ỨNG DỤNG & TÀI LIỆU API SWAGGER UI

Khi hệ thống đang chạy (qua Docker Compose):
* 🌐 **Giao diện người dùng (Frontend):** [http://localhost:5173](http://localhost:5173)
* 📘 **Swagger UI (Interactive API Docs):** [http://localhost:8080/swagger](http://localhost:8080/swagger) *(bật mặc định ở môi trường Development)*

---

## 🧪 KIỂM THỬ TỰ ĐỘNG (UNIT TESTING)

Dự án sử dụng **xUnit** và **Moq** cho các bài kiểm thử tầng Service tại `BE_2/CafeShop/CafeShop.Test`. Chạy toàn bộ test bằng lệnh:

```bash
cd BE_2/CafeShop
dotnet test
```

Các bộ kiểm thử hiện có trong `CafeShop.Test/Services/`:
* `AdminNewsServiceTests.cs` — Kiểm thử nghiệp vụ quản lý tin tức
* `AdminVoucherServiceTests.cs` — Kiểm thử nghiệp vụ quản lý voucher
* `FeedbackAndProductDetailTests.cs` — Kiểm thử đánh giá & chi tiết sản phẩm
* `NewsServiceTests.cs` — Kiểm thử dịch vụ tin tức phía người dùng
* `OrderRealtimeNotificationTests.cs` — Kiểm thử thông báo đơn hàng realtime qua SignalR

---

## 📚 DANH MỤC TÀI LIỆU KỸ THUẬT NỘI BỘ

* 📄 [**ARCHITECTURE.md**](BE_2/CafeShop/.agents/workflows/ARCHITECTURE.md) — Kiến trúc phân tầng Backend, quy chuẩn Controller/Service/Repository/UnitOfWork, Redis, SignalR và Authorization.
* 📄 [**MODEL_SPECIFICATION.md**](BE_2/CafeShop/MODEL_SPECIFICATION.md) — Đặc tả mô hình dữ liệu và các thực thể hệ thống.
* 📄 [**MODELS_DOCUMENTATION.md**](BE_2/CafeShop/MODELS_DOCUMENTATION.md) — Tài liệu chi tiết các Models và quan hệ CSDL.
* 📄 [**MODELS_PROPERTIES.md**](BE_2/CafeShop/MODELS_PROPERTIES.md) — Bảng thuộc tính chi tiết của từng Model.
* 📄 [**guidelines.md**](BE_2/CafeShop/guidelines.md) — Quy chuẩn phát triển mã nguồn Backend.
* 📄 [**DTPM_CuoiKi_BaoCaoHoanChinh.md**](DTPM/DTPM_CuoiKi_BaoCaoHoanChinh.md) — Báo cáo đặc tả yêu cầu phần mềm, phân tích thiết kế và CSDL vật lý.

---

## 👤 THÔNG TIN TÁC GIẢ

| Họ và tên | Mã sinh viên | Học phần | Vai trò |
| :--- | :---: | :---: | :--- |
| **Bùi Thanh Tùng** | 231230948 | **PTPMMNM** | **Fullstack Developer** — Thiết kế CSDL, Backend ASP.NET Core 8, Frontend React & Docker |

---
*© 2026 CafeShop — Học phần Phát triển phần mềm mã nguồn mở (PTPMMNM).*
