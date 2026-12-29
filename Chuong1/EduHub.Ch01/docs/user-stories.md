# User Stories — Hệ thống EduHub

Tài liệu đặc tả các **User Story** cho hệ thống quản lý Câu lạc bộ & Sự kiện sinh viên **EduHub** (Trường Đại học Đồng Tháp), phân loại theo 3 nhóm Actor chính: **Sinh viên**, **Ban CLB**, và **Admin**.

---

## 1. Sinh viên (Student)

### US-01: Đăng ký tham gia Câu lạc bộ
> "As a **Sinh viên**, I want **to apply to join a student club**, so that **I can participate in club activities and receive event notifications**."

**Acceptance Criteria:**
- **Given** sinh viên có đầy đủ thông tin hợp lệ (tên, email chứa `@`, mã số sinh viên không rỗng) và chưa thuộc CLB,
  **When** sinh viên gửi yêu cầu tham gia CLB,
  **Then** hệ thống ghi nhận sinh viên vào danh sách thành viên của CLB với ngày tham gia (`JoinedAt`) và tăng tổng số thành viên lên 1.
- **Given** sinh viên nhập email thiếu ký tự `@` hoặc để trống tên/MSSV,
  **When** hệ thống kiểm tra dữ liệu đầu vào,
  **Then** hệ thống từ chối tạo hồ sơ thành viên và thông báo lỗi dữ liệu không hợp lệ (`ArgumentException`).
- **Given** sinh viên đã có trong danh sách thành viên của CLB,
  **When** thực hiện thêm lại cùng sinh viên đó vào CLB,
  **Then** hệ thống từ chối thao tác trùng lặp và ném `InvalidOperationException`.

---

### US-02: Đăng ký tham dự Sự kiện của CLB
> "As a **Sinh viên**, I want **to register for an upcoming club event**, so that **I can reserve a seat before the event reaches full capacity**."

**Acceptance Criteria:**
- **Given** sự kiện vẫn còn chỗ trống (`HasCapacity(registeredCount) == true`) và thông tin thành viên, sự kiện hợp lệ,
  **When** sinh viên thực hiện đăng ký tham dự sự kiện,
  **Then** hệ thống tạo phiếu `Registration` mới với trạng thái ban đầu là `"Pending"` và lưu thời điểm đăng ký (`RegisteredAt`).
- **Given** sự kiện đã đạt hoặc vượt sức chứa tối đa (`HasCapacity(registeredCount) == false`),
  **When** sinh viên cố gắng đăng ký tham dự sự kiện,
  **Then** hệ thống từ chối nhận đăng ký mới và thông báo sự kiện đã hết chỗ.

---

### US-03: Điểm danh (Check-in) tại Sự kiện
> "As a **Sinh viên**, I want **to check in at the event using QR code, student card, or manual verification**, so that **my attendance is officially recorded by the club**."

**Acceptance Criteria:**
- **Given** phiếu đăng ký của sinh viên đang ở trạng thái `"Confirmed"` và hình thức check-in nằm trong danh sách hợp lệ (`QR`, `Manual`, `StudentCard`),
  **When** sinh viên thực hiện điểm danh tại sự kiện,
  **Then** hệ thống tạo bản ghi `CheckIn` gắn với `RegistrationId`, lưu thời gian `CheckedInAt` và trả về chuỗi tóm tắt qua `Summary()`.
- **Given** hình thức check-in không hợp lệ hoặc rỗng (ví dụ chuỗi lạ không thuộc `CheckInMethod`),
  **When** hệ thống tạo bản ghi `CheckIn`,
  **Then** hệ thống từ chối và báo lỗi `ArgumentException`.

---

## 2. Ban CLB (Club Committee)

### US-04: Tạo Sự kiện mới cho CLB
> "As a **Ban CLB**, I want **to create a new online or offline event with a defined capacity for my club**, so that **club members can view and register for the event**."

**Acceptance Criteria:**
- **Given** Ban CLB cung cấp `ClubId` hợp lệ, tiêu đề sự kiện không rỗng, ngày tổ chức và sức chứa `Capacity > 0`,
  **When** Ban CLB tạo sự kiện mới,
  **Then** hệ thống khởi tạo đối tượng `Event` gắn với CLB tương ứng và sẵn sàng tiếp nhận đăng ký.
- **Given** tiêu đề sự kiện bị bỏ trống hoặc `Capacity <= 0`,
  **When** Ban CLB gửi yêu cầu tạo sự kiện,
  **Then** hệ thống từ chối khởi tạo và thông báo lỗi tham số (`ArgumentException` / `ArgumentOutOfRangeException`).

---

### US-05: Xác nhận hoặc Huỷ phiếu đăng ký Sự kiện
> "As a **Ban CLB**, I want **to confirm or cancel a member's event registration**, so that **I can manage actual seat allocations accurately**."

**Acceptance Criteria:**
- **Given** phiếu đăng ký đang ở trạng thái `"Pending"`,
  **When** Ban CLB gọi `Confirm()`,
  **Then** trạng thái phiếu đăng ký chuyển sang `"Confirmed"`.
- **Given** phiếu đăng ký đã bị huỷ (`Status == "Cancelled"`),
  **When** Ban CLB cố gắng gọi `Confirm()` trên phiếu đó,
  **Then** hệ thống ngăn chặn chuyển trạng thái sai luật nghiệp vụ và ném `InvalidOperationException`.
- **Given** phiếu đăng ký ở trạng thái `"Pending"` hoặc `"Confirmed"`,
  **When** Ban CLB gọi `Cancel()`,
  **Then** trạng thái phiếu chuyển sang `"Cancelled"`.

---

### US-06: Xem danh sách thành viên và xuất báo cáo tham dự
> "As a **Ban CLB**, I want **to view the club's member list and print an event attendance report**, so that **I can track registration numbers, check-in counts, and active participants**."

**Acceptance Criteria:**
- **Given** CLB đã có danh sách thành viên và sự kiện đã có các phiếu đăng ký, check-in,
  **When** Ban CLB yêu cầu xem thống kê và báo cáo tham dự,
  **Then** hệ thống hiển thị chính xác tổng số thành viên CLB (`MemberCount()`), tổng số đăng ký, số phiếu đã xác nhận, số lượt check-in và danh sách tên sinh viên kèm trạng thái.
- **Given** có thành viên chưa check-in hoặc phiếu đăng ký bị huỷ,
  **When** báo cáo được in ra,
  **Then** báo cáo phân biệt rõ trạng thái đăng ký (`Pending` / `Confirmed` / `Cancelled`) và trạng thái check-in của từng người.

---

## 3. Admin (Quản trị viên)

### US-07: Tạo và quản lý thông tin Câu lạc bộ
> "As an **Admin**, I want **to create and maintain official student clubs with a name and description**, so that **the university's clubs are structured consistently in EduHub**."

**Acceptance Criteria:**
- **Given** Admin nhập tên CLB và mô tả không rỗng,
  **When** Admin tạo mới một CLB bằng `Club.Create(...)`,
  **Then** hệ thống sinh `Id` duy nhất (`Guid`), ghi nhận `CreatedAt` và khởi tạo danh sách thành viên rỗng.
- **Given** tên CLB hoặc mô tả bị bỏ trống hoặc chỉ chứa khoảng trắng,
  **When** Admin tạo CLB,
  **Then** hệ thống từ chối tạo và báo lỗi `ArgumentException`.

---

### US-08: Phê duyệt và quản lý trạng thái hoạt động của Thành viên
> "As an **Admin**, I want **to activate or deactivate a member's status**, so that **inactive or unapproved accounts cannot be added to clubs**."

**Acceptance Criteria:**
- **Given** một hồ sơ `Member` đang ở trạng thái hoạt động (`IsActive() == true`),
  **When** Admin gọi `Deactivate()`,
  **Then** `IsActive()` trả về `false` và CLB không thể thêm thành viên này qua `AddMember(member)` (ném `InvalidOperationException`).
- **Given** một hồ sơ `Member` đang tạm ngưng (`IsActive() == false`),
  **When** Admin phê duyệt kích hoạt lại bằng `Activate()`,
  **Then** `IsActive()` trả về `true` và thành viên có thể được thêm vào CLB bình thường.
