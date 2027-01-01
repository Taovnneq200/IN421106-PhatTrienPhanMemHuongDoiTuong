using System.Text;
using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Infrastructure.Logging;
using EduHub.Ch02.Infrastructure.Notifications;
using EduHub.Ch02.Infrastructure.Observers;
using EduHub.Ch02.Infrastructure.Reporting;
using EduHub.Ch02.Infrastructure.Repositories;
using EduHub.Ch02.Services;

Console.OutputEncoding = Encoding.UTF8;

const string ClubName = "Tech Club";
const string ClubDescription = "Câu lạc bộ Công nghệ & Kỹ thuật phần mềm ĐHĐT";
const string PresidentEmail = "president@dthu.edu.vn";
const string WorkshopTitle = "Workshop SOLID";
const int WorkshopLeadDays = 7;

// ============================================================================
// COMPOSITION ROOT: nơi duy nhất dùng `new` để lắp ráp các phụ thuộc
// ============================================================================
IAppLogger logger = new ConsoleLogger();
INotificationServiceFactory notificationFactory = new NotificationServiceFactory();
INotificationService emailService = notificationFactory.Create(NotificationChannel.Email);

IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
IMemberRepository memberRepo = new InMemoryMemberRepository();
IEventRepository eventRepo = new InMemoryEventRepository();

IClubService clubService = new ClubService(clubRepo, memberRepo, emailService, logger);
IEventService eventService = new EventService(clubRepo, eventRepo, logger);
IEventCheckIn kioskCheckIn = new KioskCheckIn(eventRepo, logger);
IReportService reportService = new ReportService(clubRepo, eventRepo);

// ============================================================================
// 1. Tạo CLB & thêm thành viên (Decorator LoggingClubRepository ghi [repo])
// ============================================================================
Console.WriteLine("== 1. SOLID + Decorator: tạo CLB & thêm thành viên ==");
Club techClub = clubService.CreateClub(ClubName, ClubDescription, PresidentEmail);
Member khang = clubService.AddMember(techClub.Id, "Nguyễn Minh Khang", "khang.nm@student.dthu.edu.vn", "0024418955");
Member vy = clubService.AddMember(techClub.Id, "Trần Thị Thảo Vy", "vy.ttt@student.dthu.edu.vn", "0024418956");

// ============================================================================
// 2. Observer: tạo sự kiện -> tự động báo cho LogNotifier & EmailNotifier
// ============================================================================
Console.WriteLine();
Console.WriteLine("== 2. Observer: tạo sự kiện -> 2 observer được báo ==");
eventService.Subscribe(new LogNotifier(logger));
eventService.Subscribe(new EmailNotifier(emailService));

Event workshop = eventService.CreateEvent(
    techClub.Id,
    WorkshopTitle,
    DateTime.Now.AddDays(WorkshopLeadDays),
    Event.DefaultCapacity,
    isOnline: false);

eventService.Register(workshop.Id, khang.Id);
eventService.Register(workshop.Id, vy.Id);
kioskCheckIn.CheckIn(workshop.Id, khang.Id, CheckInMethod.QrCode);

// ============================================================================
// 3. Strategy: xuất báo cáo theo nhiều định dạng mà không sửa ReportService
// ============================================================================
Console.WriteLine();
Console.WriteLine("== 3. Strategy: báo cáo Console và CSV ==");
Console.WriteLine("-- Định dạng Console --");
Console.WriteLine(reportService.Generate(new ConsoleReportStrategy()));
Console.WriteLine("-- Định dạng CSV --");
Console.WriteLine(reportService.Generate(new CsvReportStrategy()));

// ============================================================================
// 4. Factory: tạo kênh thông báo theo yêu cầu lúc chạy
// ============================================================================
Console.WriteLine();
Console.WriteLine("== 4. Factory: tạo kênh thông báo theo yêu cầu ==");
foreach (NotificationChannel channel in Enum.GetValues<NotificationChannel>())
{
    notificationFactory.Create(channel).Send("a@student.dthu.edu.vn", $"Thử kênh {channel}");
}

// ============================================================================
// 5. Kiểm tra dữ liệu sai & vi phạm luật nghiệp vụ (Domain Invariants)
// ============================================================================
Console.WriteLine();
Console.WriteLine("== 5. Kiểm tra dữ liệu sai & luật nghiệp vụ ==");
try
{
    _ = Club.Create("   ", ClubDescription);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"  [Bắt lỗi tên rỗng] {ex.Message}");
}

try
{
    _ = Club.Create(new string('A', Club.MaxNameLength + 1), ClubDescription);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"  [Bắt lỗi tên quá 100 ký tự] {ex.Message}");
}

try
{
    kioskCheckIn.CheckIn(workshop.Id, Guid.NewGuid());
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  [Bắt lỗi check-in chưa đăng ký] {ex.Message}");
}
