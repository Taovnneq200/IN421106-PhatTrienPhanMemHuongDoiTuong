# EduHub.Ch01 — Phân tích yêu cầu & Domain Modeling

Bài tập Chương 1 môn **IN4211 — Phát triển phần mềm hướng đối tượng** (Trường Đại học Đồng Tháp).
Ứng dụng mô hình hóa domain hệ thống quản lý Câu lạc bộ & Sự kiện sinh viên (**EduHub**) bằng C# (.NET 10) tuân thủ nguyên tắc đóng gói (encapsulation), kiểm tra hợp lệ dữ liệu đầu vào (validation) và tách biệt lớp hằng số nghiệp vụ.

---

## 1. Thiết kế Domain

Hệ thống gồm 5 domain entity chính trong namespace `EduHub.Ch01.Domain`:

| Class | Vai trò | Quan hệ chính | Hành vi nổi bật |
| :--- | :--- | :--- | :--- |
| `Member` | Thành viên sinh viên | Tham gia nhiều `Club`, đăng ký nhiều `Event` | `Create(...)`, `IsActive()`, `Activate()`, `Deactivate()` |
| `Club` | Câu lạc bộ sinh viên | Có nhiều `Member` (`IReadOnlyList<Member>`), tổ chức nhiều `Event` | `Create(...)`, `AddMember(Member)`, `MemberCount()` |
| `Event` | Sự kiện do CLB tổ chức | Thuộc 1 `Club` (`ClubId`), có nhiều `Registration` | `Create(...)`, `HasCapacity(int)` |
| `Registration` | Phiếu đăng ký tham dự sự kiện | Liên kết `Member` ↔ `Event` (`MemberId`, `EventId`) | `Create(...)`, `Confirm()`, `Cancel()` |
| `CheckIn` | Bản ghi điểm danh tại sự kiện | Thuộc `1` `Registration` (`0..1`) | `Create(...)`, `Summary()` |

### Nguyên tắc kỹ thuật áp dụng
- **Encapsulation**: Tất cả property đều dùng `private set`; danh sách `Club.Members` trả về `IReadOnlyList<Member>` (`AsReadOnly()`); constructor để `private`.
- **Factory Method & Validation**: Khởi tạo qua `static Create(...)` để kiểm tra tên/mô tả rỗng, email thiếu `@`, `Capacity <= 0`, `Guid.Empty`, và hình thức check-in hợp lệ.
- **Không dùng magic string/number**: Tách các hằng số trạng thái (`RegistrationStatus`: `Pending`, `Confirmed`, `Cancelled`) và hình thức điểm danh (`CheckInMethod`: `QR`, `Manual`, `StudentCard`).
- **Nullability & XML Docs**: Bật `<Nullable>enable</Nullable>` và `<GenerateDocumentationFile>true</GenerateDocumentationFile>`, đầy đủ `/// <summary>` cho tất cả public API.

---

## 2. Cấu trúc thư mục

```text
Chuong1/
├── Chuong1.sln
└── EduHub.Ch01/
    ├── Domain/
    │   ├── Member.cs
    │   ├── Club.cs
    │   ├── Event.cs
    │   ├── Registration.cs
    │   └── CheckIn.cs
    ├── docs/
    │   ├── user-stories.md
    │   └── class-diagram.md
    ├── Program.cs
    ├── EduHub.Ch01.csproj
    └── README.md
```

---

## 3. Cách build và chạy ứng dụng

Mở terminal tại thư mục `Chuong1/EduHub.Ch01` (hoặc `Chuong1/`):

```powershell
# Kiểm tra build (0 warnings, 0 errors)
dotnet build ..\Chuong1.sln

# Chạy chương trình demo
dotnet run --project .\EduHub.Ch01.csproj
```

Hoặc mở file `Chuong1.sln` bằng Visual Studio / VS Code và nhấn Run (`F5`).

---

## 4. Kết quả chạy thực tế

![Kết quả chạy ứng dụng](docs/1798535176771_210410069207320869_265037759549197923_951b361b232ff8e7d54a371dd97c59f2.jpg)

```text
============================================================
BƯỚC 1: Tạo Câu lạc bộ
============================================================
Đã tạo CLB: Tech Club — Câu lạc bộ Công nghệ & Trí tuệ nhân tạo Trường Đại học Đồng Tháp. (0 thành viên)
Mã CLB (Id): 2827794c-200f-478c-8ca4-19cb2ffff2b1

============================================================
BƯỚC 2: Thêm 3 thành viên vào CLB
============================================================
  + Đã thêm: Nguyễn Minh Khang (0023410001) - khang.nm@dthu.edu.vn [Active]
  + Đã thêm: Trần Thị Thảo Vy (0023410002) - vy.ttt@dthu.edu.vn [Active]
  + Đã thêm: Lê Hoàng Phúc (0023410003) - phuc.lh@dthu.edu.vn [Active]
Tổng số thành viên hiện tại của Tech Club: 3

============================================================
BƯỚC 3: Tạo sự kiện cho CLB
============================================================
Đã tạo sự kiện: Workshop AI | Ngày: 05/01/2027 16:03 | Sức chứa: 50 | Hình thức: Offline
Mã sự kiện (Id): c88e5a40-eb73-449c-bd26-d3f46543ee9d | Thuộc CLB: Tech Club

============================================================
BƯỚC 4: Đăng ký tham dự sự kiện và xác nhận (Confirm)
============================================================
  [Đăng ký mới] Nguyễn Minh Khang -> Trạng thái ban đầu: Pending
  [Đã xác nhận] Nguyễn Minh Khang -> Trạng thái hiện tại: Confirmed
  [Đăng ký mới] Trần Thị Thảo Vy -> Trạng thái ban đầu: Pending
  [Đã xác nhận] Trần Thị Thảo Vy -> Trạng thái hiện tại: Confirmed

============================================================
BƯỚC 5: Thực hiện Check-in tại sự kiện
============================================================
Thành viên check-in: Nguyễn Minh Khang (0023410001)
Chi tiết: CheckIn #1a4a0796 | Phiếu: 89f788b2 | Hình thức: QR | Lúc: 29/12/2026 16:03:51

============================================================
BƯỚC 6: Báo cáo tham dự — Workshop AI
============================================================
CLB tổ chức       : Tech Club
Sự kiện           : Workshop AI (Sức chứa: 50)
Số lượt đăng ký   : 2
Đã xác nhận       : 2
Số lượt check-in  : 1
------------------------------------------------------------
Danh sách sinh viên đăng ký:
  1. Nguyễn Minh Khang (0023410001) | Trạng thái: Confirmed | Điểm danh: Đã check-in
  2. Trần Thị Thảo Vy (0023410002) | Trạng thái: Confirmed | Điểm danh: Chưa check-in

============================================================
BƯỚC 7: Kiểm tra luật nghiệp vụ (Confirm phiếu đã huỷ)
============================================================
Tạo phiếu đăng ký cho Lê Hoàng Phúc -> Trạng thái: Pending
Huỷ phiếu đăng ký -> Trạng thái hiện tại: Cancelled
Thử gọi Confirm() trên phiếu đã huỷ...
[Bắt lỗi thành công - InvalidOperationException] Không thể xác nhận phiếu đăng ký đã bị huỷ.

============================================================
Hoàn tất demo luồng nghiệp vụ EduHub Ch01.
============================================================
```
