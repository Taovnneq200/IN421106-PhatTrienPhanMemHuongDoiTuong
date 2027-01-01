# Phân tích vi phạm SOLID trong `ClubManager` (Starter) và Hướng Refactor

Tài liệu thực hiện **Nhiệm vụ 1** của Bài tập Chương 2: rà soát lớp `ClubManager` ban đầu ("God class"), chỉ ra các vi phạm nguyên lý **SOLID** (dòng nào, nguyên lý nào, hậu quả gì) và đề xuất cấu trúc refactor trong `EduHub.Ch02`.

---

## 1. Mã nguồn minh họa `ClubManager` ban đầu (trước khi refactor)

```csharp
// ClubManager.cs (Starter — God class ôm nhiều trách nhiệm)
01: public class ClubManager
02: {
03:     private readonly InMemoryClubRepository _repo = new();
04:     private readonly IClubRepository _readOnlyRepo = new ReadOnlyClubRepository();
05: 
06:     public void CreateClub(string name, string presidentEmail)
07:     {
08:         if (string.IsNullOrWhiteSpace(name))
09:             throw new ArgumentException("Tên CLB trống");
10:         var club = new Club { Name = name };
11:         _repo.Add(club);
12:         File.AppendAllText("club-log.txt", $"Created: {name}\n");
13:         if (presidentEmail.Contains("@gmail.com"))
14:             Console.WriteLine($"Sending Gmail notification to {presidentEmail}");
15:         else if (presidentEmail.Contains("@yahoo.com"))
16:             Console.WriteLine($"Sending Yahoo notification to {presidentEmail}");
17:         else
18:             Console.WriteLine($"Sending generic email to {presidentEmail}");
19:     }
20: 
21:     public void ExportReport() => Console.WriteLine("...");
22: }
23: 
24: public interface IEventService
25: {
26:     Event CreateEvent(Guid clubId, string title, DateTime date);
27:     void Register(Guid eventId, Guid memberId);
28:     void CheckIn(Guid eventId, Guid memberId);
29:     string ExportReport();
30: }
31: 
32: public class KioskCheckIn : IEventService
33: {
34:     public Event CreateEvent(...) => throw new NotImplementedException();
35:     public void Register(...) => throw new NotImplementedException();
36:     public void CheckIn(Guid eventId, Guid memberId) { /* ... */ }
37:     public string ExportReport() => throw new NotImplementedException();
38: }
39: 
40: public class ReadOnlyClubRepository : IClubRepository
41: {
42:     public void Add(Club club) => throw new NotSupportedException();
43:     public IReadOnlyList<Club> GetAll() => ...;
44: }
```

---

## 2. Danh sách 5 vi phạm SOLID được phát hiện

### Vi phạm 1 — **S (Single Responsibility Principle - SRP)**
- **Dòng / Vị trí:** `ClubManager.CreateClub(...)` (dòng `06–19`) và toàn bộ lớp `ClubManager` (dòng `01–22`).
- **Phân tích:** Một method và một class duy nhất ôm tới 5 trách nhiệm: kiểm tra dữ liệu đầu vào (`08–09`), lưu dữ liệu CLB (`11`), ghi log ra file (`12`), gửi thông báo (`13–18`), và xuất báo cáo (`21`).
- **Hậu quả:** Class có ít nhất 4–5 lý do để thay đổi; sửa định dạng log hoặc thêm kênh thông báo đều phải mở file `ClubManager.cs` ra sửa, dễ gây lỗi dây chuyền và rất khó đọc/bảo trì.
- **Cách refactor:** Tách thành các thành phần đơn nhiệm:
  - `Club.Create(...)` tự kiểm tra luật nghiệp vụ Domain.
  - `ClubService` chỉ điều phối nghiệp vụ CLB.
  - `IAppLogger` (`ConsoleLogger`) phụ trách ghi log.
  - `INotificationService` phụ trách gửi thông báo.
  - `ReportService` phụ trách xuất báo cáo.

---

### Vi phạm 2 — **O (Open/Closed Principle - OCP)**
- **Dòng / Vị trí:** Chuỗi `if / else if / else` gửi thông báo theo loại email (dòng `13–18`) và hàm `ExportReport()` cố định định dạng Console (dòng `21`).
- **Phân tích:** Mỗi khi muốn thêm kênh thông báo mới (SMS, Slack) hoặc định dạng báo cáo mới (CSV, JSON), lập trình viên buộc phải mở hàm cũ ra chèn thêm nhánh `else if`.
- **Hậu quả:** Vi phạm nguyên tắc *"mở để mở rộng, đóng để sửa đổi"*; làm tăng rủi ro hỏng logic các nhánh hiện có.
- **Cách refactor:**
  - Dùng `INotificationService` (`EmailNotificationService`, `SmsNotificationService`, `SlackNotificationService`) kết hợp **Factory Pattern** (`NotificationServiceFactory`).
  - Dùng `IReportStrategy` (`ConsoleReportStrategy`, `CsvReportStrategy`) theo **Strategy Pattern** để thêm định dạng mới mà không sửa `ReportService`.
  - Dùng `IEventObserver` (**Observer Pattern**) để gắn thêm người nhận thông báo khi có sự kiện mới mà không sửa `EventService`.

---

### Vi phạm 3 — **L (Liskov Substitution Principle - LSP)**
- **Dòng / Vị trí:** `ReadOnlyClubRepository : IClubRepository` với `Add(Club)` ném `NotSupportedException` (dòng `04`, `40–44`).
- **Phân tích:** `IClubRepository` hứa hỗ trợ `Add(Club)`, nhưng lớp con `ReadOnlyClubRepository` lại phá vỡ hợp đồng đó bằng cách ném ngoại lệ khi gọi `Add`.
- **Hậu quả:** Bất kỳ đoạn code nào nhận `IClubRepository` và gọi `repo.Add(club)` sẽ bị sập runtime nếu gặp `ReadOnlyClubRepository`.
- **Cách refactor:** Tách interface đọc riêng (`IClubReader` gồm `GetAll()`, `GetById(Guid)`) và `IClubRepository : IClubReader` bổ sung `Add(Club)`. Khi đó `ReadOnlyClubRepository` chỉ cài đặt `IClubReader`, không hứa điều nó không làm được.

---

### Vi phạm 4 — **I (Interface Segregation Principle - ISP)**
- **Dòng / Vị trí:** Interface `IEventService` ôm 4 hành vi khác nhau (dòng `24–30`) khiến `KioskCheckIn` (dòng `32–38`) phải ném `NotImplementedException()` cho 3 method không dùng tới.
- **Phân tích:** Một interface "béo" ép mọi class cài đặt nó phải triển khai những phương thức ngoài nhu cầu thực tế.
- **Hậu quả:** Code dư thừa nhiều hàm rỗng/ném lỗi, gây hiểu nhầm cho người gọi và phá vỡ tính an toàn kiểu.
- **Cách refactor:** Tách `IEventService` thành các interface nhỏ chuyên biệt:
  - `IEventPlanner` (`CreateEvent`)
  - `IEventRegistration` (`Register`)
  - `IEventCheckIn` (`CheckIn`)
  - `IEventReport` (`ExportReport`)
  Máy `KioskCheckIn` chỉ ký `IEventCheckIn`, còn `EventService` ký `IEventPlanner, IEventRegistration, IEventCheckIn`.

---

### Vi phạm 5 — **D (Dependency Inversion Principle - DIP)**
- **Dòng / Vị trí:** `private readonly InMemoryClubRepository _repo = new();` (dòng `03`) và gọi trực tiếp static I/O `File.AppendAllText(...)`, `Console.WriteLine(...)` (dòng `12`, `14–18`, `21`).
- **Phân tích:** Class cấp cao (`ClubManager`) tự `new` cài đặt cấp thấp cụ thể và dính cứng vào File/Console thay vì phụ thuộc vào abstraction (interface).
- **Hậu quả:** Không thể thay thế repository bằng EF Core/PostgreSQL ở Chương 3 hay mock repository/logger khi viết Unit Test xUnit; mỗi lần test đều ghi file thật ra đĩa.
- **Cách refactor:** Tiêm toàn bộ phụ thuộc (`IClubRepository`, `IMemberRepository`, `IAppLogger`, `INotificationService`) qua **constructor injection**. Chỉ `Program.cs` (Composition Root) là nơi duy nhất dùng `new` để lắp ráp các class cụ thể.

---

## 3. Bảng đối chiếu Trước và Sau Refactor

| Nguyên lý | Vi phạm trong `ClubManager` | Cách giải quyết trong `EduHub.Ch02` |
| :--- | :--- | :--- |
| **S** (SRP) | `CreateClub` kiểm tra, lưu, log, báo tin, in báo cáo | Tách thành `Club.Create`, `ClubService`, `IAppLogger`, `INotificationService`, `ReportService` |
| **O** (OCP) | `if/else` theo `@gmail.com`, `@yahoo.com`; báo cáo cứng | Áp dụng `NotificationServiceFactory`, `IReportStrategy`, `IEventObserver` |
| **L** (LSP) | `ReadOnlyClubRepository.Add()` ném `NotSupportedException` | Tách `IClubReader` (chỉ đọc) và `IClubRepository : IClubReader` (đọc + ghi) |
| **I** (ISP) | `IEventService` ép `KioskCheckIn` cài 3 hàm không dùng | Chia nhỏ `IEventPlanner`, `IEventRegistration`, `IEventCheckIn`, `IEventReport` |
| **D** (DIP) | Tự `new InMemoryClubRepository()`, gọi thẳng `File`/`Console` | Tiêm interface qua constructor; chỉ `Program.cs` đóng vai trò Composition Root |
