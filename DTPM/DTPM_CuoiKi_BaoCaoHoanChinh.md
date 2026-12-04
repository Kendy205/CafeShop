# TRƯỜNG ĐẠI HỌC GIAO THÔNG VẬN TẢI
## KHOA CÔNG NGHỆ THÔNG TIN - BỘ MÔN KHOA HỌC MÁY TÍNH
***

# BÁO CÁO ĐẶC TẢ PHẦN MỀM KẾT THÚC HỌC PHẦN
### ĐỀ TÀI: XÂY DỰNG WEBSITE ĐẶT ĐỒ UỐNG TRỰC TUYẾN CHO QUÁN CAFE (CafeShop)

- **Giảng viên hướng dẫn:** ThS. Trần Văn Dũng
- **Sinh viên thực hiện:** Bùi Thanh Tùng
- **Mã sinh viên:** 231230948
- **Ngành:** Công nghệ Thông tin

---

## QUY CHUẨN ĐỊNH DẠNG TÀI LIỆU (THEO QUY ĐỊNH)
- **Căn lề (Page Setup):** Lề trái: 3.0 cm; Lề phải: 2.0 cm; Lề trên: 2.5 cm; Lề dưới: 2.0 cm.
- **Font chữ:** Times New Roman, cỡ chữ nội dung: 13 pt, giãn dòng (Line Spacing): 1.3 lines.
- **Tiêu đề:** Tiêu đề chương viết IN HOA, đánh số mục theo chương (VD: 1.1, 1.2, 2.1...).
- **Đánh số trang:** Ở giữa phía trên mỗi trang.

---

# MỤC 1. TÊN ĐỀ TÀI

### 1.1. Tên đề tài
**XÂY DỰNG WEBSITE ĐẶT ĐỒ UỐNG TRỰC TUYẾN CHO QUÁN CAFE (CafeShop)**

### 1.2. Mục tiêu đề tài
- **Mục tiêu nghiệp vụ:** Tin học hóa và tự động hóa quy trình kinh doanh đồ uống của quán cafe; cho phép khách hàng chủ động khám phá menu, tùy biến đồ uống (chọn Size ly, thêm Topping, chỉnh mức đường/đá), đặt hàng giao tận nơi hoặc nhận tại quán, áp dụng mã giảm giá và thanh toán linh hoạt.
- **Mục tiêu quản lý:** Cung cấp cho nhân viên công cụ tiếp nhận và xử lý đơn hàng theo thời gian thực (hàng đợi đơn, cập nhật trạng thái pha chế, in hóa đơn); hỗ trợ ban quản trị theo dõi doanh thu, quản lý danh mục, kiểm soát tồn kho và phân quyền hệ thống.
- **Mục tiêu học thuật môn Đặc tả phần mềm:** 
  - Vận dụng phương pháp đặc tả yêu cầu chức năng và phi chức năng.
  - Phân tích thiết kế hệ thống hướng đối tượng thông qua Sơ đồ phân rã chức năng (BFD), Sơ đồ lớp (Class Diagram) và Mô hình quan hệ thực thể (ERD).
  - Cài đặt cơ sở dữ liệu vật lý với hệ thống ràng buộc toàn vẹn chặt chẽ (Primary Key, Identity, Foreign Key, Unique Keys, Check, Default, Restrict/Cascade).
  - Đặc tả và cài đặt 2 module giao diện nhập liệu: Form nhập vào 1 bảng và Form nhập vào nhiều bảng (Master - Detail), kết hợp ứng dụng các mẫu thiết kế phần mềm (Design Patterns) chuẩn mực.

### 1.3. Phạm vi đề tài
- Hệ thống tập trung giải quyết bài toán đặt và phục vụ đồ uống trực tuyến cho chuỗi/quán cafe vừa và nhỏ.
- Phục vụ 4 nhóm người dùng chính: Khách vãng lai (Guest), Khách hàng thành viên (Customer), Nhân viên cửa hàng (Staff), và Quản trị viên (Admin).

---

# MỤC 2. ĐẶC TẢ YÊU CẦU PHẦN MỀM

### 2.1. Các vai trò trong hệ thống (Actors)
1. **Khách vãng lai (Guest):** Người dùng chưa đăng nhập. Có quyền xem menu, tìm kiếm món, xem giá, kích cỡ, topping, xem tin tức/khuyến mãi và đăng ký tài khoản.
2. **Khách hàng thành viên (Customer):** Người dùng đã xác thực. Có quyền quản lý hồ sơ, lưu sổ địa chỉ giao hàng, quản lý giỏ hàng, áp dụng voucher, đặt hàng, chọn phương thức thanh toán, theo dõi tiến trình đơn hàng và viết đánh giá món đã mua.
3. **Nhân viên cửa hàng (Staff):** Nhân sự vận hành tại quầy. Có nhiệm vụ tiếp nhận đơn mới từ hàng đợi, bóc tách công thức/ghi chú khẩu vị để pha chế, cập nhật tiến trình đơn hàng (Chờ duyệt -> Đã xác nhận -> Đang pha chế -> Đang giao -> Hoàn tất), in bill thanh toán và bật/tắt nhanh tình trạng còn/hết món.
4. **Quản trị viên (Admin):** Người nắm toàn quyền kiểm soát dữ liệu: quản lý danh mục, đồ uống, size, topping, voucher, quản lý người dùng, duyệt bình luận và xem báo cáo thống kê doanh thu.

### 2.2. Đặc tả yêu cầu chức năng theo từng phân hệ
- **2.2.1. Phân hệ Quản lý Tài khoản & Định danh:**
  - *Đăng ký tài khoản:* Đăng ký bằng tên đăng nhập, email, số điện thoại, mật khẩu (mã hóa BCrypt). Kiểm tra tính duy nhất của Username và Email.
  - *Đăng nhập & Xác thực:* Xác thực thông tin, kiểm tra trạng thái hoạt động và cấp JWT token kèm phân quyền (Role-based).
  - *Đổi mật khẩu & Cập nhật hồ sơ:* Xác thực mật khẩu cũ trước khi đổi; cập nhật ảnh đại diện, số điện thoại, họ tên.
  - *Khóa tài khoản:* Admin có quyền khóa tài khoản vi phạm hoặc điều chỉnh vai trò.
- **2.2.2. Phân hệ Quản lý Địa chỉ & Giao hàng:**
  - *Sổ địa chỉ:* Lưu trữ nhiều địa chỉ kèm cờ `laMacDinh`.
  - *Định vị GPS:* Tự động tính khoảng cách từ quán đến địa chỉ giao hàng theo tọa độ GPS (km) để áp dụng bảng giá cước phí ship chính xác.
- **2.2.3. Phân hệ Thực đơn & Đồ uống:**
  - *Quản lý danh mục:* Thêm, sửa, xóa nhóm danh mục (Cà phê, Trà hoa quả, Trà sữa, Đá xay, Bánh ngọt).
  - *Quản lý sản phẩm:* Quản lý tên món, đơn giá cơ bản, ảnh minh họa, mô tả, số lượng tồn kho, trạng thái mở bán.
  - *Cấu hình Size & Topping:* Thiết lập phụ thu giá theo size (S, M, L) và danh mục topping kèm theo.
  - *Bật/Tắt món:* Cập nhật tức thời trạng thái còn/hết nguyên liệu tại quầy.
- **2.2.4. Phân hệ Giỏ hàng trực tuyến:**
  - *Thêm món vào giỏ:* Chọn món kèm size và danh sách topping mong muốn.
  - *Lưu giá tại thời điểm thêm:* Snapshot đơn giá tại thời điểm đưa vào giỏ để tránh xung đột khi quán đổi giá menu.
  - *Cộng dồn thông minh:* Tự động gộp số lượng nếu trùng cả sản phẩm, size và tập topping.
  - *Tính toán tiền giỏ hàng:* Cập nhật tạm tính theo thời gian thực.
- **2.2.5. Phân hệ Đặt hàng, Khuyến mãi & Thanh toán:**
  - *Tạo đơn hàng:* Khách hàng chốt địa chỉ, phương thức thanh toán, ghi chú khẩu vị.
  - *Áp dụng voucher:* Kiểm tra điều kiện đơn tối thiểu, hạn dùng, số lượt còn lại để khấu trừ tiền hàng hoặc phí ship.
  - *Thanh toán:* Hỗ trợ thanh toán tiền mặt khi nhận hàng (COD) hoặc thanh toán online qua cổng VNPAY.
  - *Trừ tồn kho:* Đảm bảo tính toán an toàn, trừ tồn kho và tăng lượt dùng voucher ngay khi đơn tạo thành công.
- **2.2.6. Phân hệ Tiếp nhận & Xử lý Đơn hàng:**
  - *Hàng đợi đơn hàng:* Màn hình nhân viên hiển thị đơn mới liên tục.
  - *Cập nhật tiến trình:* Tuần tự qua các trạng thái: Pending -> Confirmed -> Preparing -> Delivering -> Completed (hoặc Cancelled).
  - *In bill:* Kết xuất phiếu thanh toán kèm chi tiết khẩu vị cho shipper và pha chế.
- **2.2.7. Phân hệ Đánh giá & Tin tức:**
  - *Đánh giá sản phẩm:* Khách hàng đã nhận đơn được chấm 1-5 sao và viết nhận xét (mỗi chi tiết đơn chỉ được đánh giá 1 lần).
  - *Kiểm duyệt & Tin tức:* Admin duyệt đánh giá và xuất bản các bài viết khuyến mãi, sự kiện.
- **2.2.8. Phân hệ Báo cáo Thống kê Doanh thu:**
  - Thống kê doanh thu theo ngày/tuần/tháng, top 5 đồ uống bán chạy nhất, tỷ trọng doanh thu theo kênh thanh toán.

---

# MỤC 3. ĐẶC TẢ THIẾT KẾ

### 3.1. Sơ đồ phân rã chức năng (BFD - Business Function Diagram)
```
                                 HỆ THỐNG QUẢN LÝ & ĐẶT CAFE ONLINE
                                                 |
       +--------------------+--------------------+--------------------+--------------------+
       |                    |                    |                    |                    |
1. QUẢN LÝ TÀI KHOẢN  2. QUẢN LÝ MENU     3. ĐẶT HÀNG & SHIP   4. XỬ LÝ ĐƠN HÀNG    5. BÁO CÁO THỐNG KÊ
       |                    |                    |                    |                    |
       |-- Đăng ký          |-- Quản lý danh mục |-- Giỏ hàng         |-- Tiếp nhận đơn    |-- Doanh thu ngày/tháng
       |-- Đăng nhập/JWT    |-- Cập nhật món     |-- Áp dụng voucher  |-- Pha chế & Giao   |-- Top món bán chạy
       |-- Cập nhật hồ sơ   |-- Định cấu hình    |-- Tính phí ship    |-- In hóa đơn       |-- Tỷ trọng thanh toán
       |-- Khóa tài khoản   |   Size & Topping   |-- Thanh toán       |-- Hủy & Hoàn kho   |-- Kiểm duyệt đánh giá
                            |-- Bật/tắt món quầy |   (COD / VNPAY)
```

### 3.2. Sơ đồ lớp (Class Diagram) và đặc tả các lớp
Hệ thống gồm 17 lớp nghiệp vụ kế thừa và liên kết chặt chẽ:
1. `NguoiDung`: Lớp cơ sở (maNguoiDung, tenDangNhap, matKhauMaHoa, hoVaTen, soDienThoai, email, anhDaiDien, trangThaiHoatDong, ngayTao).
2. `KhachHang` (kế thừa `NguoiDung`): diemTichLuy, hangThanhVien; các phương thức: `xemThucDon()`, `quanLyGioHang()`, `datHang()`, `vietDanhGia()`.
3. `NhanVien` (kế thừa `NguoiDung`): maNhanVien, caLamViec; các phương thức: `tiepNhanDon()`, `capNhatTrangThaiDon()`, `inHoaDon()`.
4. `QuanTriVien` (kế thừa `NguoiDung`): capBacQuanTri, ngayBoNhiem; các phương thức: `quanLyDanhMuc()`, `quanLySanPham()`, `quanLyVoucher()`, `xemBaoCaoDoanhThu()`.
5. `DiaChiGiaoHang`: maDiaChi, maNguoiDung, tenNguoiNhan, soDienThoai, diaChiChiTiet, laMacDinh, viDo, kinhDo.
6. `DanhMuc`: maDanhMuc, tenDanhMuc, moTa.
7. `SanPham`: maSanPham, maDanhMuc, tenSanPham, giaCoBan, anhSanPham, moTa, soLuongTon, conKinhDoanh.
8. `KichCo`: maKichCo, tenKichCo.
9. `Topping`: maTopping, tenTopping, giaTopping, donViTinh, soLuongTon, conHang.
10. `GioHang`: maGioHang, maNguoiDung, trangThai, ngayTao, ngayCapNhat.
11. `ChiTietGioHang`: maChiTietGio, maGioHang, maSanPham, maKichCo, soLuong, donGia.
12. `DonHang`: maDonHang, maNguoiDung, tenNguoiNhan, soDienThoaiNhan, diaChiNhan, ngayDat, tienHang, phiGiaoHang, giamGiaDon, giamGiaShip, tongThanhToan, phuongThucThanhToan, trangThaiThanhToan, trangThaiDonHang, ghiChu.
13. `ChiTietDonHang`: maChiTietDon, maDonHang, maSanPham, maKichCo, soLuong, donGia, ghiChu.
14. `ThanhToan`: maThanhToan, maDonHang, phuongThuc, nhaCungCap, maGiaoDich, soTien, trangThai, ngayThanhToan.
15. `MaGiamGia`: maVoucher, maCode, moTa, loaiApDung, loaiGiam, giaTriGiam, donToiThieu, giamToiDa, ngayBatDau, ngayKetThuc, gioiHanLuotDung, soLuotDaDung, kichHoat.
16. `DanhGia`: maDanhGia, maSanPham, maNguoiDung, maChiTietDon, soSao, noiDungBinhLuan, ngayTao, hienThi.
17. `TinTuc`: maTinTuc, maNguoiDung, tieuDe, duongDanSlug, tomTat, noiDung, anhBia, trangThai, luotXem, ngayXuatBan.

### 3.3. Mô hình quan hệ thực thể (ERD) và Từ điển dữ liệu (Data Dictionary)

#### Bảng 1: SANPHAM (Quản lý đồ uống)
| Tên cột | Kiểu dữ liệu | Độ dài | Khóa | Null | Giá trị mặc định | Ràng buộc / Mô tả |
| :--- | :--- | :--- | :---: | :---: | :---: | :--- |
| `maSanPham` | INT | 4 | **PK** | No | IDENTITY(1,1) | Mã định danh duy nhất đồ uống |
| `maDanhMuc` | INT | 4 | **FK** | No | | Tham chiếu `DanhMuc(maDanhMuc)` |
| `tenSanPham`| NVARCHAR | 100 | | No | | **UNIQUE**, Tên món nước |
| `giaCoBan` | DECIMAL | 18,2 | | No | 25000.00 | **CHECK (giaCoBan > 0)** |
| `anhSanPham`| VARCHAR | 500 | | Yes | | URL hình ảnh |
| `moTa` | NVARCHAR | MAX | | Yes | | Mô tả thành phần, hương vị |
| `soLuongTon`| INT | 4 | | No | 0 | **CHECK (soLuongTon >= 0)** |
| `conKinhDoanh`| BIT | 1 | | No | 1 (True) | Trạng thái mở bán |
| `daXoa` | BIT | 1 | | No | 0 (False) | Cờ xóa mềm (Soft delete) |
| `ngayTao` | DATETIME | 8 | | No | GETDATE() | Thời điểm tạo bản ghi |

#### Bảng 2: DONHANG (Bảng Master - Đơn đặt hàng)
| Tên cột | Kiểu dữ liệu | Độ dài | Khóa | Null | Giá trị mặc định | Ràng buộc / Mô tả |
| :--- | :--- | :--- | :---: | :---: | :---: | :--- |
| `maDonHang` | INT | 4 | **PK** | No | IDENTITY(1,1) | Mã đơn hàng tự sinh |
| `maNguoiDung`| INT | 4 | **FK** | Yes | | Tham chiếu `NguoiDung(maNguoiDung)` |
| `tenNguoiNhan`| NVARCHAR | 100 | | No | | Snapshot tên người nhận |
| `soDienThoaiNhan`| VARCHAR | 15 | | No | | Số ĐT liên lạc nhận hàng |
| `diaChiNhan` | NVARCHAR | 255 | | No | | Địa chỉ giao hàng chi tiết |
| `ngayDat` | DATETIME | 8 | | No | GETDATE() | Thời điểm chốt đơn |
| `tienHang` | DECIMAL | 18,2 | | No | 0 | Tổng tiền đồ uống tạm tính |
| `phiGiaoHang`| DECIMAL | 18,2 | | No | 0 | Cước phí vận chuyển GPS |
| `giamGiaDon` | DECIMAL | 18,2 | | No | 0 | Số tiền chiết khấu voucher |
| `tongThanhToan`| DECIMAL| 18,2 | | No | 0 | **CHECK (tongThanhToan >= 0)** |
| `phuongThucTT`| NVARCHAR| 30 | | No | 'COD' | COD / VNPAY |
| `trangThaiTT` | NVARCHAR| 30 | | No | 'UNPAID' | UNPAID / PAID / REFUNDED |
| `trangThaiDon`| NVARCHAR| 30 | | No | 'PENDING' | PENDING/CONFIRMED/PREPARING/COMPLETED |

#### Bảng 3: CHITIETDONHANG (Bảng Detail - Dòng sản phẩm trong đơn)
| Tên cột | Kiểu dữ liệu | Độ dài | Khóa | Null | Giá trị mặc định | Ràng buộc / Mô tả |
| :--- | :--- | :--- | :---: | :---: | :---: | :--- |
| `maChiTietDon`| INT | 4 | **PK** | No | IDENTITY(1,1) | Mã dòng chi tiết đơn |
| `maDonHang` | INT | 4 | **FK** | No | | Tham chiếu `DonHang(maDonHang)` |
| `maSanPham` | INT | 4 | **FK** | No | | Tham chiếu `SanPham(maSanPham)` |
| `maKichCo` | INT | 4 | **FK** | Yes | | Tham chiếu `KichCo(maKichCo)` |
| `soLuong` | INT | 4 | | No | 1 | **CHECK (soLuong > 0)** |
| `donGia` | DECIMAL | 18,2 | | No | | Đơn giá chốt tại thời điểm đặt |
| `ghiChu` | NVARCHAR | 255 | | Yes | | Yêu cầu riêng (ít đường, nhiều đá) |

### 3.4. Ràng buộc toàn vẹn dữ liệu
1. **Ràng buộc khóa duy nhất (Unique Constraints):**
   - Đơn lẻ: `NguoiDung.tenDangNhap`, `NguoiDung.email`, `MaGiamGia.maCode`, `TinTuc.duongDanSlug`, `DanhGia.maChiTietDon`.
   - Kết hợp (Composite Unique): `SanPham_KichCo(maSanPham, maKichCo)`, `SanPham_Topping(maSanPham, maTopping)`.
2. **Ràng buộc tham chiếu và Hành vi khi xóa (Foreign Key Actions):**
   - **Cấm xóa (RESTRICT / NO ACTION):** Không cho xóa `NguoiDung` nếu đã phát sinh `DonHang`; không xóa `SanPham` nếu đã có trong `ChiTietDonHang` (xử lý bằng Soft Delete `daXoa = 1`); không xóa `DanhMuc` nếu đang chứa `SanPham`.
   - **Xóa dây chuyền (CASCADE):** Khi xóa `DonHang` ở trạng thái nháp/hủy sơ khởi thì tự động xóa toàn bộ `ChiTietDonHang` tương ứng; khi xóa `GioHang` thì tự động xóa toàn bộ `ChiTietGioHang`.

---

# MỤC 4. CÀI ĐẶT CƠ SỞ DỮ LIỆU VẬT LÝ VỚI CÁC RÀNG BUỘC

### 4.1. Tập lệnh SQL DDL Tạo bảng với đầy đủ ràng buộc
```sql
-- 1. BẢNG DANH MỤC
CREATE TABLE DanhMuc (
    maDanhMuc INT IDENTITY(1,1) PRIMARY KEY,
    tenDanhMuc NVARCHAR(100) NOT NULL CONSTRAINT UQ_DanhMuc_Ten UNIQUE,
    moTa NVARCHAR(255) NULL
);

-- 2. BẢNG SẢN PHẨM (Form 1 bảng)
CREATE TABLE SanPham (
    maSanPham INT IDENTITY(1,1) PRIMARY KEY,
    maDanhMuc INT NOT NULL,
    tenSanPham NVARCHAR(100) NOT NULL CONSTRAINT UQ_SanPham_Ten UNIQUE,
    giaCoBan DECIMAL(18,2) NOT NULL CONSTRAINT CK_SanPham_Gia CHECK (giaCoBan > 0),
    anhSanPham VARCHAR(500) NULL,
    moTa NVARCHAR(MAX) NULL,
    soLuongTon INT NOT NULL DEFAULT(0) CONSTRAINT CK_SanPham_Ton CHECK (soLuongTon >= 0),
    conKinhDoanh BIT NOT NULL DEFAULT(1),
    daXoa BIT NOT NULL DEFAULT(0),
    ngayTao DATETIME NOT NULL DEFAULT(GETDATE()),
    CONSTRAINT FK_SanPham_DanhMuc FOREIGN KEY (maDanhMuc) 
        REFERENCES DanhMuc(maDanhMuc) ON DELETE NO ACTION
);

-- 3. BẢNG KÍCH CỠ (SIZE)
CREATE TABLE KichCo (
    maKichCo INT IDENTITY(1,1) PRIMARY KEY,
    tenKichCo NVARCHAR(20) NOT NULL CONSTRAINT UQ_KichCo_Ten UNIQUE
);

-- 4. BẢNG TOPPING
CREATE TABLE Topping (
    maTopping INT IDENTITY(1,1) PRIMARY KEY,
    tenTopping NVARCHAR(100) NOT NULL CONSTRAINT UQ_Topping_Ten UNIQUE,
    giaTopping DECIMAL(18,2) NOT NULL CONSTRAINT CK_Topping_Gia CHECK (giaTopping >= 0),
    donViTinh NVARCHAR(20) NOT NULL DEFAULT(N'Phần'),
    soLuongTon INT NOT NULL DEFAULT(0) CONSTRAINT CK_Topping_Ton CHECK (soLuongTon >= 0),
    conHang BIT NOT NULL DEFAULT(1)
);

-- 5. BẢNG NGƯỜI DÙNG
CREATE TABLE NguoiDung (
    maNguoiDung INT IDENTITY(1,1) PRIMARY KEY,
    tenDangNhap NVARCHAR(50) NOT NULL CONSTRAINT UQ_NguoiDung_User UNIQUE,
    matKhauMaHoa VARCHAR(255) NOT NULL,
    hoVaTen NVARCHAR(100) NOT NULL,
    soDienThoai VARCHAR(15) NULL,
    email VARCHAR(100) NOT NULL CONSTRAINT UQ_NguoiDung_Email UNIQUE,
    vaiTro NVARCHAR(20) NOT NULL DEFAULT('CUSTOMER'), -- ADMIN, STAFF, CUSTOMER
    trangThaiHoatDong BIT NOT NULL DEFAULT(1),
    ngayTao DATETIME NOT NULL DEFAULT(GETDATE())
);

-- 6. BẢNG MÃ GIẢM GIÁ
CREATE TABLE MaGiamGia (
    maVoucher INT IDENTITY(1,1) PRIMARY KEY,
    maCode VARCHAR(30) NOT NULL CONSTRAINT UQ_Voucher_Code UNIQUE,
    moTa NVARCHAR(255) NULL,
    loaiGiam VARCHAR(20) NOT NULL DEFAULT('PERCENT'), -- PERCENT hoặc FIXED
    giaTriGiam DECIMAL(18,2) NOT NULL CONSTRAINT CK_Voucher_GiaTri CHECK (giaTriGiam > 0),
    donToiThieu DECIMAL(18,2) NOT NULL DEFAULT(0),
    giamToiDa DECIMAL(18,2) NULL,
    ngayBatDau DATETIME NOT NULL,
    ngayKetThuc DATETIME NOT NULL,
    gioiHanLuotDung INT NOT NULL DEFAULT(100),
    soLuotDaDung INT NOT NULL DEFAULT(0),
    kichHoat BIT NOT NULL DEFAULT(1),
    CONSTRAINT CK_Voucher_Ngay CHECK (ngayKetThuc >= ngayBatDau)
);

-- 7. BẢNG ĐƠN HÀNG (Master Table)
CREATE TABLE DonHang (
    maDonHang INT IDENTITY(1,1) PRIMARY KEY,
    maNguoiDung INT NULL,
    tenNguoiNhan NVARCHAR(100) NOT NULL,
    soDienThoaiNhan VARCHAR(15) NOT NULL,
    diaChiNhan NVARCHAR(255) NOT NULL,
    ngayDat DATETIME NOT NULL DEFAULT(GETDATE()),
    tienHang DECIMAL(18,2) NOT NULL DEFAULT(0),
    phiGiaoHang DECIMAL(18,2) NOT NULL DEFAULT(0),
    giamGiaDon DECIMAL(18,2) NOT NULL DEFAULT(0),
    tongThanhToan DECIMAL(18,2) NOT NULL CONSTRAINT CK_DonHang_Tong CHECK (tongThanhToan >= 0),
    phuongThucTT NVARCHAR(30) NOT NULL DEFAULT('COD'),
    trangThaiTT NVARCHAR(30) NOT NULL DEFAULT('UNPAID'),
    trangThaiDon NVARCHAR(30) NOT NULL DEFAULT('PENDING'),
    ghiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_DonHang_NguoiDung FOREIGN KEY (maNguoiDung) 
        REFERENCES NguoiDung(maNguoiDung) ON DELETE NO ACTION
);

-- 8. BẢNG CHI TIẾT ĐƠN HÀNG (Detail Table - ON DELETE CASCADE với DonHang)
CREATE TABLE ChiTietDonHang (
    maChiTietDon INT IDENTITY(1,1) PRIMARY KEY,
    maDonHang INT NOT NULL,
    maSanPham INT NOT NULL,
    maKichCo INT NULL,
    soLuong INT NOT NULL DEFAULT(1) CONSTRAINT CK_CTDH_SoLuong CHECK (soLuong > 0),
    donGia DECIMAL(18,2) NOT NULL CONSTRAINT CK_CTDH_DonGia CHECK (donGia >= 0),
    ghiChu NVARCHAR(255) NULL,
    CONSTRAINT FK_CTDH_DonHang FOREIGN KEY (maDonHang) 
        REFERENCES DonHang(maDonHang) ON DELETE CASCADE,
    CONSTRAINT FK_CTDH_SanPham FOREIGN KEY (maSanPham) 
        REFERENCES SanPham(maSanPham) ON DELETE NO ACTION,
    CONSTRAINT FK_CTDH_KichCo FOREIGN KEY (maKichCo) 
        REFERENCES KichCo(maKichCo) ON DELETE NO ACTION
);
```

### 4.2. Tập lệnh SQL DML Chèn 5 bản ghi mẫu cho mỗi bảng
```sql
-- Chèn Danh mục (5 bản ghi)
INSERT INTO DanhMuc (tenDanhMuc, moTa) VALUES
(N'Cà phê Truyền thống', N'Cà phê phin Robusta và Arabica nguyên chất'),
(N'Cà phê Pha máy', N'Espresso, Americano, Cappuccino thơm đậm đà'),
(N'Trà Hoa quả tươi', N'Các loại trà thanh nhiệt trái cây tự nhiên'),
(N'Trà sữa Đặc trưng', N'Trà sữa nấu thủ công, đậm đà vị trà béo ngậy'),
(N'Đá xay & Sinh tố', N'Đồ uống giải khát đá xay mát lạnh mùa hè');

-- Chèn Kích cỡ (3 bản ghi tiêu chuẩn)
INSERT INTO KichCo (tenKichCo) VALUES ('Size S'), ('Size M'), ('Size L');

-- Chèn Topping (5 bản ghi)
INSERT INTO Topping (tenTopping, giaTopping, donViTinh, soLuongTon, conHang) VALUES
(N'Trân châu đen đường đen', 5000, N'Vá', 200, 1),
(N'Trân châu trắng 3Q', 6000, N'Vá', 150, 1),
(N'Thạch đào giòn', 6000, N'Phần', 100, 1),
(N'Kem Cheese béo mặn', 10000, N'Phần', 80, 1),
(N'Pudding trứng', 8000, N'Phần', 90, 1);

-- Chèn Sản phẩm (5 bản ghi đại diện có đầy đủ kiểu dữ liệu)
INSERT INTO SanPham (maDanhMuc, tenSanPham, giaCoBan, anhSanPham, moTa, soLuongTon, conKinhDoanh, ngayTao) VALUES
(1, N'Cà phê Sữa đá Sài Gòn', 29000, 'https://res.cloudinary.com/cafe/cf_suada.png', N'Robusta đậm đà hòa quyện cùng sữa đặc béo ngậy', 500, 1, '2026-11-01'),
(1, N'Cà phê Muối Biển Biệt', 35000, 'https://res.cloudinary.com/cafe/cf_muoi.png', N'Lớp kem muối mặn béo nổi trên nền cà phê phin đậm', 350, 1, '2026-11-02'),
(2, N'Bạc xỉu 3 Tầng', 32000, 'https://res.cloudinary.com/cafe/bacxiu.png', N'Hòa quyện sữa tươi, sữa đặc và một chút cà phê phin', 400, 1, '2026-11-03'),
(3, N'Trà Đào Cam Sả', 42000, 'https://res.cloudinary.com/cafe/tra_dao.png', N'Hương thơm sả tự nhiên cùng vị đào giòn ngọt mát', 250, 1, '2026-11-04'),
(4, N'Trà Sữa Oolong Nướng', 45000, 'https://res.cloudinary.com/cafe/oolong_nuong.png', N'Lá trà oolong rang đậm hương caramel ngọt ngào', 300, 1, '2026-11-05');

-- Chèn Người dùng (5 bản ghi)
INSERT INTO NguoiDung (tenDangNhap, matKhauMaHoa, hoVaTen, soDienThoai, email, vaiTro) VALUES
('admin', '$2a$12$e80baba5adminhashencrypted', N'Bùi Thanh Tùng', '0904588833', 'admin@cafeshop.com', 'ADMIN'),
('nhanvien1', '$2a$12$e80baba5staff1hash', N'Nguyễn Văn Pha', '0912334455', 'staff1@cafeshop.com', 'STAFF'),
('khachhang1', '$2a$12$e80baba5cust1hash', N'Trần Thị Mai', '0988776655', 'maitt@gmail.com', 'CUSTOMER'),
('khachhang2', '$2a$12$e80baba5cust2hash', N'Lê Hoàng Long', '0977665544', 'longlh@gmail.com', 'CUSTOMER'),
('khachhang3', '$2a$12$e80baba5cust3hash', N'Phạm Thu Hà', '0966554433', 'hapt@gmail.com', 'CUSTOMER');

-- Chèn Mã giảm giá (5 bản ghi)
INSERT INTO MaGiamGia (maCode, moTa, loaiGiam, giaTriGiam, donToiThieu, giamToiDa, ngayBatDau, ngayKetThuc, gioiHanLuotDung) VALUES
('CHAOBANMOI', N'Giảm 20% cho đơn hàng đầu tiên', 'PERCENT', 20, 50000, 30000, '2026-11-01', '2026-12-31', 500),
('FREESHIP', N'Miễn phí vận chuyển tối đa 20k', 'FIXED', 20000, 80000, 20000, '2026-11-01', '2026-12-31', 300),
('CAFEDAY', N'Giảm 15k cho hóa đơn từ 60k', 'FIXED', 15000, 60000, 15000, '2026-11-10', '2026-11-20', 200),
('GIAM50K', N'Giảm 50.000 VNĐ cho đơn từ 200k', 'FIXED', 50000, 200000, 50000, '2026-11-01', '2026-12-31', 100),
('VIPMEMBER', N'Giảm 10% tối đa 40k cho khách VIP', 'PERCENT', 10, 100000, 40000, '2026-11-01', '2026-12-31', 1000);

-- Chèn Đơn hàng (Master - 5 bản ghi)
INSERT INTO DonHang (maNguoiDung, tenNguoiNhan, soDienThoaiNhan, diaChiNhan, ngayDat, tienHang, phiGiaoHang, giamGiaDon, tongThanhToan, phuongThucTT, trangThaiTT, trangThaiDon) VALUES
(3, N'Trần Thị Mai', '0988776655', N'Số 12 Chùa Láng, Đống Đa, Hà Nội', '2026-11-15 08:30', 58000, 15000, 0, 73000, 'COD', 'PAID', 'COMPLETED'),
(4, N'Lê Hoàng Long', '0977665544', N'Tòa nhà TNR, 54 Nguyễn Chí Thanh, HN', '2026-11-15 09:15', 77000, 20000, 15000, 82000, 'VNPAY', 'PAID', 'COMPLETED'),
(5, N'Phạm Thu Hà', '0966554433', N'Ký túc xá ĐH GTVT, Cầu Giấy, Hà Nội', '2026-11-16 14:00', 42000, 10000, 0, 52000, 'COD', 'UNPAID', 'PREPARING'),
(3, N'Trần Thị Mai', '0988776655', N'Số 12 Chùa Láng, Đống Đa, Hà Nội', '2026-11-17 10:00', 90000, 15000, 20000, 85000, 'VNPAY', 'PAID', 'CONFIRMED'),
(4, N'Lê Hoàng Long', '0977665544', N'Tòa nhà TNR, 54 Nguyễn Chí Thanh, HN', '2026-11-17 11:30', 35000, 20000, 0, 55000, 'COD', 'UNPAID', 'PENDING');

-- Chèn Chi tiết đơn hàng (Detail - 5 bản ghi liên kết khóa ngoại)
INSERT INTO ChiTietDonHang (maDonHang, maSanPham, maKichCo, soLuong, donGia, ghiChu) VALUES
(1, 1, 2, 2, 29000, N'Ít ngọt, nhiều đá'),
(2, 2, 2, 1, 35000, N'Kem muối riêng'),
(2, 4, 3, 1, 42000, N'50% đường, nhiều đào'),
(3, 4, 2, 1, 42000, N'Chuẩn vị'),
(4, 5, 3, 2, 45000, N'Trân châu đen đầy đủ');
```

---

# MỤC 5. ĐẶC TẢ 2 FORM DỰ KIẾN CÀI ĐẶT

### 5.1. Form 1: Cập nhật thông tin đồ uống (Nhập liệu trực tiếp vào 1 Bảng `SanPham`)
1. **Thông tin chung:**
   - *Tên Form:* `Form_CapNhatSanPham`.
   - *Bảng tác động:* `SanPham`.
   - *Tác nhân:* Quản trị viên (Admin) / Quản lý thực đơn.
   - *Mục đích:* Thêm mới món nước hoặc cập nhật thông tin giá, hình ảnh, trạng thái kinh doanh của món.
2. **Xử lý các kiểu dữ liệu và ràng buộc đặc thù:**
   - *Mã sản phẩm (`maSanPham`):* Kiểu `INT IDENTITY`, làm khóa chính tự tăng, chỉ hiển thị (Readonly), không cho người dùng sửa.
   - *Tên sản phẩm (`tenSanPham`):* Kiểu `NVARCHAR(100)`, bắt buộc nhập (`NOT NULL`), bộ thuộc tính **duy nhất (Unique)**. Nếu người dùng nhập tên đã có trong CSDL $\rightarrow$ Báo lỗi đỏ ngay trên giao diện: *"Tên đồ uống đã tồn tại trong hệ thống!"*.
   - *Giá cơ bản (`giaCoBan`):* Kiểu `DECIMAL(18,2)`, bắt buộc, phải là số $> 0$. Format hiển thị phân cách hàng nghìn (VD: 35,000 VNĐ).
   - *Số lượng tồn (`soLuongTon`):* Kiểu `INT`, bắt buộc $\ge 0$.
   - *Hình ảnh (`anhSanPham`):* Cho phép bấm nút "Chọn ảnh..." để mở hộp thoại duyệt file (`OpenFileDialog`), tải ảnh và hiển thị xem trước (Image Preview) trực tiếp trên Form.
   - *Ngày cập nhật (`ngayTao`):* Kiểu `DATETIME`, dùng điều khiển chọn lịch (`DatePicker`), mặc định lấy ngày hiện tại.
   - *Trạng thái kinh doanh (`conKinhDoanh`):* Kiểu `BIT / Boolean`, dùng ô đánh dấu Checkbox, giá trị mặc định là `Checked` (Đang mở bán).
   - *Mô tả chi tiết (`moTa`):* Kiểu `NVARCHAR(MAX)`, Textarea nhiều dòng để nhập giới thiệu hương vị.
3. **Kịch bản xử lý ngoại lệ và cảnh báo vi phạm:**
   - Để trống ô bắt buộc $\rightarrow$ Báo lỗi: *"Vui lòng nhập đầy đủ các trường đánh dấu (*)"*.
   - Nhập giá âm hoặc nhập chữ vào ô giá $\rightarrow$ Báo lỗi: *"Giá đồ uống không hợp lệ"*.
   - Chọn file dung lượng $> 5MB$ hoặc không phải ảnh $\rightarrow$ Cảnh báo: *"Chỉ chấp nhận file hình ảnh (.jpg, .png, .webp) dưới 5MB"*.

---

### 5.2. Form 2: Lập hóa đơn đặt đồ uống (Nhập liệu đồng thời vào nhiều bảng Master - Detail)
1. **Thông tin chung:**
   - *Tên Form:* `Form_LapHoaDonDatHang`.
   - *Các bảng tác động đồng thời:*
     - `DonHang` (Bảng Master: Tiêu đề hóa đơn, thông tin người nhận, cước phí, tổng tiền).
     - `ChiTietDonHang` (Bảng Detail: Danh sách các ly nước, size, số lượng, đơn giá, ghi chú).
     - `SanPham` (Cập nhật dữ liệu: Tự động trừ `soLuongTon` của từng món).
     - `MaGiamGia` (Cập nhật dữ liệu: Tăng `soLuotDaDung` của mã voucher).
   - *Tác nhân:* Khách hàng đặt mua / Nhân viên thu ngân lập đơn tại quầy.
2. **Cấu trúc 2 cửa sổ / phân vùng của Form Master - Detail:**
   - **Cửa sổ Master (Tiêu đề đơn hàng):**
     - Mã đơn: `maDonHang` (Tự tăng, sinh mã hóa đơn).
     - Ngày lập: `ngayDat` (Tự động lấy thời gian thực).
     - Thông tin nhận: Họ tên, Số điện thoại, Địa chỉ nhận hàng.
     - Phương thức thanh toán: Combobox chọn `Tiền mặt (COD)` hoặc `Chuyển khoản VNPAY`.
     - Nhập mã voucher: Ô nhập mã kèm nút "Áp dụng".
     - Vùng tổng hợp: Hiển thị tự động *Tạm tính tiền hàng*, *Phí vận chuyển*, *Số tiền giảm*, và *Tổng tiền thanh toán*.
   - **Cửa sổ Detail (Lưới chi tiết các dòng món):**
     - Khu vực thêm dòng: Combobox chọn Món $\rightarrow$ Chọn Size $\rightarrow$ Chọn Topping $\rightarrow$ Ô nhập Số lượng $\rightarrow$ Ô ghi chú khẩu vị $\rightarrow$ Nút **"Thêm vào đơn"**.
     - Bảng lưới (DataGrid Table): Hiển thị từng dòng với các cột: STT, Tên món, Size, Topping, Số lượng, Đơn giá, Thành tiền, và nút [Xóa dòng].
     - Tự động cộng dồn: Khi thêm món mới vào lưới, hệ thống tự động tính:
       $$\text{Thành tiền dòng} = (\text{Đơn giá món} + \text{Giá size} + \sum \text{Giá topping}) \times \text{Số lượng}$$
       Đồng thời cập nhật tức thời ô *Tạm tính tiền hàng* ở cửa sổ Master.
3. **Quy trình thực thi Transaction (Đảm bảo toàn vẹn dữ liệu):**
   - Khi bấm nút **"LƯU HÓA ĐƠN"**:
     1. Khởi tạo `Database Transaction`.
     2. Kiểm tra tồn kho của tất cả sản phẩm trong lưới Detail. Nếu có món không đủ tồn kho $\rightarrow$ Thông báo hủy và Rollback.
     3. Insert bản ghi Master vào bảng `DonHang`, lấy về `maDonHang` vừa sinh tự động.
     4. Lặp qua từng dòng của lưới Detail $\rightarrow$ Insert vào bảng `ChiTietDonHang` với khóa ngoại `maDonHang`.
     5. Cập nhật giảm `soLuongTon` của các sản phẩm tương ứng trong bảng `SanPham`.
     6. Cập nhật tăng `soLuotDaDung` của `MaGiamGia` (nếu có áp dụng).
     7. Gọi lệnh `COMMIT TRANSACTION`. Nếu có bất kỳ lỗi nào xảy ra $\rightarrow$ Gọi `ROLLBACK TRANSACTION` để khôi phục toàn bộ trạng thái ban đầu, tránh sinh dữ liệu rác.

---

# MỤC 6. CÀI ĐẶT 2 MODULE VÀ ÁP DỤNG MẪU THIẾT KẾ (DESIGN PATTERN)

### 6.1. Áp dụng Mẫu thiết kế cho Module 1: Template Method Pattern & Singleton Pattern

#### A. Mẫu Template Method (Behavioral Pattern):
- **Lý do lựa chọn:** Việc lưu một bản ghi dữ liệu vào CSDL cần tuân thủ nghiêm ngặt một chuỗi các bước chuẩn mực để tránh lỗi hệ thống. Mẫu Template Method giúp đóng gói thuật toán chung thành một khung phương thức cố định `SaveDataProcess()`, đồng thời cho phép lớp con tùy biến chi tiết nghiệp vụ (validation, kiểm tra trùng tên, lưu file ảnh).
- **Cấu trúc cài đặt (C# / Java):**
```csharp
// 1. Lớp trừu tượng định nghĩa khung quy trình
public abstract class BaseDataProcessor<T>
{
    // Template Method - Cố định các bước thực thi
    public bool ExecuteProcess(T entity)
    {
        if (!ValidateInput(entity)) return false;
        if (!CheckUniqueConstraints(entity)) return false;
        ProcessMedia(entity);
        if (!SaveToDatabase(entity)) return false;
        NotifySuccess();
        return true;
    }

    protected abstract bool ValidateInput(T entity);
    protected abstract bool CheckUniqueConstraints(T entity);
    protected virtual void ProcessMedia(T entity) { } // Hook
    protected abstract bool SaveToDatabase(T entity);
    protected virtual void NotifySuccess() 
    { 
        Console.WriteLine("Cập nhật dữ liệu thành công!"); 
    }
}

// 2. Lớp cài đặt cụ thể cho Form Cập nhật Sản phẩm
public class ProductDataProcessor : BaseDataProcessor<ProductDto>
{
    protected override bool ValidateInput(ProductDto product)
    {
        if (string.IsNullOrWhiteSpace(product.TenSanPham))
            throw new Exception("Tên sản phẩm không được để trống!");
        if (product.GiaCoBan <= 0)
            throw new Exception("Giá bán phải lớn hơn 0 VNĐ!");
        return true;
    }

    protected override bool CheckUniqueConstraints(ProductDto product)
    {
        // Kiểm tra xem tên sản phẩm đã có trong bảng SanPham chưa
        bool isExist = DatabaseHelper.GetInstance().CheckExists(
            "SELECT COUNT(1) FROM SanPham WHERE tenSanPham = @ten AND maSanPham != @id", 
            product.TenSanPham, product.MaSanPham);
        if (isExist)
            throw new Exception("Tên đồ uống đã tồn tại! Vui lòng chọn tên khác.");
        return true;
    }

    protected override void ProcessMedia(ProductDto product)
    {
        // Upload ảnh và nhận lại URL ảnh chuẩn
        if (!string.IsNullOrEmpty(product.LocalImagePath))
        {
            product.AnhSanPham = CloudStorageService.Upload(product.LocalImagePath);
        }
    }

    protected override bool SaveToDatabase(ProductDto product)
    {
        // Thực thi lệnh SQL Insert hoặc Update
        return DatabaseHelper.GetInstance().ExecuteNonQuery(
            "INSERT INTO SanPham (maDanhMuc, tenSanPham, giaCoBan, anhSanPham, moTa, soLuongTon, conKinhDoanh) " +
            "VALUES (@cat, @name, @price, @img, @desc, @stock, @status)", product);
    }
}
```

#### B. Mẫu Singleton (Creational Pattern):
- **Lý do lựa chọn:** Đảm bảo duy nhất một đối tượng kết nối `DatabaseHelper` hoặc `DbContext` được khởi tạo trong toàn bộ vòng đời ứng dụng, giúp tiết kiệm tài nguyên bộ nhớ và tránh xung đột đường truyền.

---

### 6.2. Áp dụng Mẫu thiết kế cho Module 2: Builder Pattern & Strategy Pattern

#### A. Mẫu Builder (Creational Pattern):
- **Lý do lựa chọn:** Đối tượng `DonHang` trong bài toán Master - Detail là một đối tượng rất phức tạp, được lắp ghép từ nhiều thành phần: thông tin khách hàng (Master), các dòng món chi tiết (Detail), áp dụng chính sách giảm giá (Voucher), và cộng cước phí vận chuyển. Mẫu Builder cho phép tạo dựng đơn hàng từng bước một cách trực quan, tách rời tiến trình xây dựng phức tạp ra khỏi biểu diễn thực tế của đối tượng.
- **Cấu trúc cài đặt (C# / Java):**
```csharp
// 1. Interface Builder
public interface IOrderBuilder
{
    IOrderBuilder SetCustomerInfo(string name, string phone, string address);
    IOrderBuilder AddOrderItem(int productId, string productName, int? sizeId, 
                             List<int> toppingIds, int quantity, decimal unitPrice, string note);
    IOrderBuilder SetShippingFee(decimal distanceKm);
    IOrderBuilder ApplyDiscount(IPromotionStrategy strategy, string voucherCode);
    Order Build();
}

// 2. Concrete Builder
public class OrderBuilder : IOrderBuilder
{
    private Order _order = new Order();

    public IOrderBuilder SetCustomerInfo(string name, string phone, string address)
    {
        _order.TenNguoiNhan = name;
        _order.SoDienThoaiNhan = phone;
        _order.DiaChiNhan = address;
        _order.NgayDat = DateTime.Now;
        return this;
    }

    public IOrderBuilder AddOrderItem(int productId, string productName, int? sizeId, 
                                      List<int> toppingIds, int quantity, decimal unitPrice, string note)
    {
        var item = new OrderDetail
        {
            MaSanPham = productId,
            MaKichCo = sizeId,
            SoLuong = quantity,
            DonGia = unitPrice,
            GhiChu = note,
            ThanhTien = unitPrice * quantity
        };
        _order.ChiTietDonHangs.Add(item);
        _order.TienHang += item.ThanhTien;
        return this;
    }

    public IOrderBuilder SetShippingFee(decimal distanceKm)
    {
        // 5.000 VNĐ / km, tối thiểu 10.000 VNĐ
        _order.PhiGiaoHang = Math.Max(10000, distanceKm * 5000);
        return this;
    }

    public IOrderBuilder ApplyDiscount(IPromotionStrategy strategy, string voucherCode)
    {
        if (strategy != null)
        {
            _order.GiamGiaDon = strategy.CalculateDiscount(_order.TienHang);
        }
        return this;
    }

    public Order Build()
    {
        _order.TongThanhToan = _order.TienHang + _order.PhiGiaoHang - _order.GiamGiaDon;
        if (_order.TongThanhToan < 0) _order.TongThanhToan = 0;
        return _order;
    }
}
```

#### B. Mẫu Strategy (Behavioral Pattern):
- **Lý do lựa chọn:** Nghiệp vụ tính giảm giá voucher của quán Cafe rất đa dạng: giảm theo phần trăm (có mức trần), giảm trừ tiền trực tiếp, miễn phí vận chuyển. Mẫu Strategy giúp cô lập từng thuật toán tính tiền thành các lớp độc lập, dễ dàng thay đổi linh hoạt trong lúc chạy (Runtime) mà không làm sửa đổi mã nguồn lớp `Order`.
```csharp
// Strategy Interface
public interface IPromotionStrategy
{
    decimal CalculateDiscount(decimal subtotal);
}

// Giảm theo % có trần tối đa
public class PercentageDiscountStrategy : IPromotionStrategy
{
    private decimal _percent;
    private decimal _maxDiscount;

    public PercentageDiscountStrategy(decimal percent, decimal maxDiscount)
    {
        _percent = percent;
        _maxDiscount = maxDiscount;
    }

    public decimal CalculateDiscount(decimal subtotal)
    {
        decimal discount = subtotal * (_percent / 100);
        return Math.Min(discount, _maxDiscount);
    }
}

// Giảm một số tiền cố định
public class FixedAmountDiscountStrategy : IPromotionStrategy
{
    private decimal _amount;
    public FixedAmountDiscountStrategy(decimal amount) => _amount = amount;
    public decimal CalculateDiscount(decimal subtotal) => Math.Min(_amount, subtotal);
}
```

---

# MỤC 7. CÀI ĐẶT 2 FORM TRÊN VÀ ĐƯA GIAO DIỆN CHƯƠNG TRÌNH VÀO BÁO CÁO

### 7.1. Thiết kế bản vẽ bố cục giao diện (Wireframe UI chi tiết)

#### A. Giao diện Form 1: Cập nhật đồ uống (1 Bảng `SanPham`)
*(Đáp ứng tiêu chuẩn: Đầy đủ điều khiển DatePicker, FileUpload, Checkbox, Textarea, Bắt lỗi trực quan)*
```
+----------------------------------------------------------------------------------------------------+
|  HỆ THỐNG QUẢN LÝ CAFESHOP - CẬP NHẬT THỰC ĐƠN                                                     |
+----------------------------------------------------------------------------------------------------+
|                                                                                                    |
|  [THÔNG TIN MÓN NƯỚC]                                       [HÌNH ẢNH MINH HỌA]                    |
|                                                                                                    |
|  Mã sản phẩm:    [ SP0005            ] (Tự tăng)            +----------------------------+         |
|                                                             |                            |         |
|  Tên đồ uống (*):[ Trà Sữa Oolong Nướng ]                   |     [ HÌNH ẢNH MÓN ]       |         |
|                  (*) Ràng buộc Unique: Không trùng          |     (Hiển thị Preview)     |         |
|                                                             |                            |         |
|  Danh mục (*):   [ Trà sữa Đặc trưng          |v]           +----------------------------+         |
|                                                             [ Chọn ảnh... ] [ Xóa ảnh ]            |
|  Giá niêm yết(*):[ 45,000            ] VNĐ                                                         |
|                                                             Trạng thái mở bán:                     |
|  Số lượng tồn:   [ 300               ] Ly                   [X] Đang kinh doanh (conKinhDoanh)     |
|                                                                                                    |
|  Ngày cập nhật:  [ 17/11/2026        ] [Lịch DatePicker]    Lưu ý: (*) Trường bắt buộc nhập        |
|                                                                                                    |
|  Mô tả hương vị & Công thức (Kiểu Text dài):                                                       |
|  +----------------------------------------------------------------------------------------------+  |
|  | Lá trà oolong rang đậm đà hòa quyện cùng sữa béo thơm nồng nàn hương vị caramel đặc trưng...  |  |
|  +----------------------------------------------------------------------------------------------+  |
|                                                                                                    |
|  [ LƯU THÔNG TIN ]            [ NHẬP LẠI (RESET) ]            [ XÓA MÓN ]            [ ĐÓNG ]      |
+----------------------------------------------------------------------------------------------------+
```

#### B. Giao diện Form 2: Lập hóa đơn đặt đồ uống (Master - Detail: 2 cửa sổ/vùng)
*(Đáp ứng tiêu chuẩn: 2 vùng Master & Detail rõ rệt, tính toán tiền tự động theo thời gian thực)*
```
+-------------------------------------------------------------------------------------------------------------+
|  LẬP ĐƠN ĐẶT HÀNG TRỰC TUYẾN / HÓA ĐƠN BÁN HÀNG (MASTER - DETAIL)                                           |
+-------------------------------------------------------------------------------------------------------------+
|  [CỬA SỔ MASTER: THÔNG TIN TIÊU ĐỀ ĐƠN HÀNG]                                                                |
|  Mã hóa đơn: [ DH20261117-001      ] (Tự sinh)          Ngày lập:   [ 17/11/2026 12:45 ] [Lịch]          |
|  Khách nhận: [ Bùi Thanh Tùng      ]                   Số ĐT (*):  [ 0987654321       ]                  |
|  Địa chỉ:    [ Số 12 Chùa Láng, Đống Đa, Hà Nội                                                           ] |
|  Thanh toán: [ Chuyển khoản VNPAY |v]                  Khoảng cách:[ 3.2 ] km -> Phí ship: [ 16,000 ] VNĐ   |
+-------------------------------------------------------------------------------------------------------------+
|  [CỬA SỔ DETAIL: NHẬP VÀ HIỂN THỊ CÁC DÒNG MÓN NƯỚC]                                                        |
|  Món nước:   [ Trà Sữa Oolong Nướng |v]  Size: [ Size L (+8k) |v]  Số lượng: [ 2 ]                             |
|  Topping:    [ [X] Trân châu đen (+5k)   [X] Kem Cheese (+10k) ]                                            |
|  Khẩu vị:    [ 50% đường, ít đá, trân châu riêng                  ]  --> [ + THÊM DÒNG VÀO HÓA ĐƠN ]        |
|                                                                                                             |
|  LƯỚI CHI TIẾT SẢN PHẨM TRONG ĐƠN (ORDER DETAIL GRID):                                                      |
|  +----+----------------------+------+-------------------------+-----+----------+-----------+-------------+  |
|  | STT| Tên đồ uống          | Size | Topping kèm             | SL  | Đơn giá  | Thành tiền| Thao tác    |  |
|  +----+----------------------+------+-------------------------+-----+----------+-----------+-------------+  |
|  | 1  | Trà Sữa Oolong Nướng | L    | Trân châu đen, Kem Ches | 2   | 68,000   | 136,000   | [Xóa]       |  |
|  | 2  | Cà phê Muối Biển     | M    | Không                   | 1   | 35,000   | 35,000    | [Xóa]       |  |
|  | 3  | Trà Đào Cam Sả       | L    | Thạch đào               | 1   | 48,000   | 48,000    | [Xóa]       |  |
|  +----+----------------------+------+-------------------------+-----+----------+-----------+-------------+  |
+-------------------------------------------------------------------------------------------------------------+
|  [TỔNG HỢP & THANH TOÁN]                                                                                    |
|  Tiền hàng tạm tính: 219,000 VNĐ       Voucher: [ CHAOBANMOI ] [ Áp dụng ] -> Giảm: -30,000 VNĐ (Strategy)  |
|  Phí vận chuyển:      16,000 VNĐ       (Giảm 20% tối đa 30k)                                                |
|                                                                                                             |
|  ===> TỔNG CỘNG THANH TOÁN: 205,000 VNĐ                                                                     |
|                                                                                                             |
|  [ LƯU ĐƠN HÀNG (COMMIT TRANSACTION) ]                             [ HỦY ĐƠN HÀNG ]                         |
+-------------------------------------------------------------------------------------------------------------+
```

### 7.2. Hướng dẫn chụp ảnh minh chứng đưa vào báo cáo bản in
Khi hoàn thiện báo cáo để nộp cho thầy Dũng, bạn cần dán 4 hình ảnh thực tế chụp từ chương trình:
1. **Ảnh 1 - Vận hành Form 1 thành công:** Chụp toàn bộ Form 1 khi nhập đầy đủ thông tin (có ảnh Preview hiển thị, ngày giờ đã chọn).
2. **Ảnh 2 - Test ràng buộc lỗi Form 1:** Chụp màn hình khi cố tình nhập trùng tên món nước hoặc nhập giá bán bằng $0$, giao diện bật thông báo lỗi vi phạm ràng buộc.
3. **Ảnh 3 - Vận hành Form 2 Master - Detail:** Chụp màn hình Form 2 có đủ thông tin Master (Người nhận, địa chỉ, phí ship), lưới Detail có ít nhất 2 - 3 dòng sản phẩm, voucher đã áp dụng và tổng tiền đã tính toán chính xác.
4. **Ảnh 4 - Kiểm tra dữ liệu trong CSDL:** Chụp màn hình kết quả chạy câu lệnh `SELECT * FROM DonHang` và `SELECT * FROM ChiTietDonHang` trong SQL Server Management Studio / DBeaver chứng minh 2 bảng đã được ghi nhận dữ liệu đồng thời theo đúng mã khóa ngoại.

---

### TÀI LIỆU THAM KHẢO
1. ThS. Trần Văn Dũng, *Bài giảng Đặc tả Phần mềm*, Trường Đại học Giao thông Vận tải.
2. Erich Gamma, Richard Helm, Ralph Johnson, John Vlissides, *Design Patterns: Elements of Reusable Object-Oriented Software*, Addison-Wesley.
3. Microsoft Docs, *Entity Framework Core & Transaction Management in ASP.NET Core*.
4. Robert C. Martin, *Clean Architecture: A Craftsman's Guide to Software Structure and Design*.
