# EduHub.Ch02 — Refactoring theo SOLID, Design Patterns & Unit Test

Bài tập Chương 2 môn **IN4211 — Phát triển phần mềm hướng đối tượng** (Trường Đại học Đồng Tháp, MSSV: `0024418955`).
Dự án refactor kiến trúc EduHub từ God class `ClubManager` sang các lớp tuân thủ 5 nguyên lý **SOLID**, áp dụng 4 **Design Pattern** trọng tâm (**Factory**, **Decorator**, **Strategy**, **Observer**) và kiểm thử tự động bằng **xUnit**.

---

## 1. Tóm tắt kiến trúc & Refactoring

- **Phân tích 5 vi phạm SOLID**: Chi tiết tại [docs/solid-analysis.md](docs/solid-analysis.md) và sơ đồ lớp tại [docs/class-diagram.md](docs/class-diagram.md).
- **SRP & DIP**: Tách `ClubManager` thành `ClubService`, `EventService`, `KioskCheckIn`, `ReportService`; toàn bộ phụ thuộc (`IClubRepository`, `IMemberRepository`, `IEventRepository`, `IAppLogger`, `INotificationService`) được tiêm qua constructor. Chỉ `Program.cs` (Composition Root) sử dụng `new`.
- **LSP & ISP**: Tách `IClubReader` (chỉ đọc) khỏi `IClubRepository` (đọc + ghi); tách nhỏ `IEventService` thành `IEventPlanner`, `IEventRegistration`, `IEventCheckIn`, `IEventReport` (`KioskCheckIn` chỉ cài đặt `IEventCheckIn`).
- **4 Design Patterns**:
  1. **Factory** (`NotificationServiceFactory`): Tạo kênh `Email`, `Sms`, `Slack` theo `NotificationChannel`.
  2. **Decorator** (`LoggingClubRepository`): Bọc `IClubRepository` để ghi log `[repo]` mà không sửa `InMemoryClubRepository`.
  3. **Strategy** (`ConsoleReportStrategy`, `CsvReportStrategy`): Xuất báo cáo nhiều định dạng mà không sửa `ReportService`.
  4. **Observer** (`LogNotifier`, `EmailNotifier`): Tự động thông báo khi `EventService.CreateEvent` tạo sự kiện mới.

---

## 2. Cấu trúc thư mục

```text
Chuong2/
├── Chuong2.sln
├── EduHub.Ch02/
│   ├── Abstractions/
│   ├── Domain/
│   ├── Infrastructure/
│   │   ├── Logging/
│   │   ├── Notifications/
│   │   ├── Observers/
│   │   ├── Reporting/
│   │   └── Repositories/
│   ├── Services/
│   ├── docs/
│   │   ├── solid-analysis.md
│   │   └── class-diagram.md
│   ├── Program.cs
│   ├── EduHub.Ch02.csproj
│   └── README.md
└── EduHub.Ch02.Tests/
    ├── Domain/
    │   ├── ClubTests.cs
    │   ├── EventTests.cs
    │   ├── MemberTests.cs
    │   └── RegistrationTests.cs
    ├── Patterns/
    │   └── PatternsTests.cs
    └── EduHub.Ch02.Tests.csproj
```

---

## 3. Cách build, chạy và kiểm thử

Mở terminal tại thư mục `Chuong2/`:

```powershell
# Build toàn bộ solution (0 warnings, 0 errors)
dotnet build .\Chuong2.sln

# Chạy bộ unit test xUnit
dotnet test .\Chuong2.sln

# Chạy ứng dụng demo
dotnet run --project .\EduHub.Ch02\EduHub.Ch02.csproj
```

---

## 4. Kết quả kiểm thử & chạy thực tế

### Kết quả `dotnet test`
```text
Passed!  - Failed:     0, Passed:    32, Skipped:     0, Total:    32, Duration: 313 ms - EduHub.Ch02.Tests.dll (net10.0)
```

### Kết quả `dotnet run --project .\EduHub.Ch02\EduHub.Ch02.csproj`
```text
== 1. SOLID + Decorator: tạo CLB & thêm thành viên ==
  [INFO] [repo] Add club 'Tech Club'
  [INFO] Club created: Tech Club
  [EMAIL] to president@dthu.edu.vn: Club 'Tech Club' has been created.
  [INFO] [repo] GetById club 9836137e-fdb5-4c63-b963-0e5a7b1a9b2d
  [INFO] Member 'Nguyễn Minh Khang' (0024418955) added to 'Tech Club'.
  [INFO] [repo] GetById club 9836137e-fdb5-4c63-b963-0e5a7b1a9b2d
  [INFO] Member 'Trần Thị Thảo Vy' (0024418956) added to 'Tech Club'.

== 2. Observer: tạo sự kiện -> 2 observer được báo ==
  [INFO] [repo] GetById club 9836137e-fdb5-4c63-b963-0e5a7b1a9b2d
  [INFO] [LOG] Event created: 'Workshop SOLID' (Tech Club)
  [EMAIL] to khang.nm@student.dthu.edu.vn: New event 'Workshop SOLID' on 08/01/2027 (Tech Club)
  [EMAIL] to vy.ttt@student.dthu.edu.vn: New event 'Workshop SOLID' on 08/01/2027 (Tech Club)
  [INFO] Member 562ae4df registered for 'Workshop SOLID'.
  [INFO] Member 8ce9bc2c registered for 'Workshop SOLID'.
  [INFO] [Kiosk] CheckIn #368af75a | Phiếu: 57666cf3 | Hình thức: QR | Lúc: 01/01/2027 21:13:57

== 3. Strategy: báo cáo Console và CSV ==
-- Định dạng Console --
  [INFO] [repo] GetAll clubs
Club: Tech Club | Members: 2 | Events: 1 | Registered: 2 | CheckedIn: 1
-- Định dạng CSV --
  [INFO] [repo] GetAll clubs
Club,Members,Events,Registered,CheckedIn
"Tech Club",2,1,2,1

== 4. Factory: tạo kênh thông báo theo yêu cầu ==
  [EMAIL] to a@student.dthu.edu.vn: Thử kênh Email
  [SMS] to a@student.dthu.edu.vn: Thử kênh Sms
  [SLACK] to a@student.dthu.edu.vn: Thử kênh Slack

== 5. Kiểm tra dữ liệu sai & luật nghiệp vụ ==
  [Bắt lỗi tên rỗng] Tên câu lạc bộ không được để trống. (Parameter 'name')
  [Bắt lỗi tên quá 100 ký tự] Tên câu lạc bộ không được vượt quá 100 ký tự. (Parameter 'name')
  [Bắt lỗi check-in chưa đăng ký] Chỉ thành viên đã đăng ký và được xác nhận mới được phép check-in.
```
