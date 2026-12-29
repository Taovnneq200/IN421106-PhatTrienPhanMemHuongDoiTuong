using System.Text;
using EduHub.Ch01.Domain;

Console.OutputEncoding = Encoding.UTF8;

const string SectionSeparator = "============================================================";
const string SubSeparator = "------------------------------------------------------------";
const string DefaultClubName = "Tech Club";
const string DefaultClubDescription = "Câu lạc bộ Công nghệ & Trí tuệ nhân tạo Trường Đại học Đồng Tháp.";
const string WorkshopTitle = "Workshop AI";
const int WorkshopCapacity = 50;
const int WorkshopLeadDays = 7;

void PrintStepHeader(int stepNumber, string title)
{
    Console.WriteLine();
    Console.WriteLine(SectionSeparator);
    Console.WriteLine($"BƯỚC {stepNumber}: {title}");
    Console.WriteLine(SectionSeparator);
}

// 1. Tạo CLB "Tech Club"
PrintStepHeader(1, "Tạo Câu lạc bộ");
Club techClub = Club.Create(DefaultClubName, DefaultClubDescription);
Console.WriteLine($"Đã tạo CLB: {techClub}");
Console.WriteLine($"Mã CLB (Id): {techClub.Id}");

// 2. Thêm 3 thành viên vào CLB
PrintStepHeader(2, "Thêm 3 thành viên vào CLB");
List<Member> sampleMembers =
[
    Member.Create("Nguyễn Minh Khang", "khang.nm@dthu.edu.vn", "0023410001"),
    Member.Create("Trần Thị Thảo Vy", "vy.ttt@dthu.edu.vn", "0023410002"),
    Member.Create("Lê Hoàng Phúc", "phuc.lh@dthu.edu.vn", "0023410003")
];

foreach (Member member in sampleMembers)
{
    techClub.AddMember(member);
    Console.WriteLine($"  + Đã thêm: {member}");
}
Console.WriteLine($"Tổng số thành viên hiện tại của {techClub.Name}: {techClub.MemberCount()}");

// 3. Tạo 1 sự kiện cho CLB (Workshop AI, capacity = 50)
PrintStepHeader(3, "Tạo sự kiện cho CLB");
Event workshopEvent = Event.Create(
    techClub.Id,
    WorkshopTitle,
    DateTime.Now.AddDays(WorkshopLeadDays),
    WorkshopCapacity,
    isOnline: false);

Console.WriteLine($"Đã tạo sự kiện: {workshopEvent}");
Console.WriteLine($"Mã sự kiện (Id): {workshopEvent.Id} | Thuộc CLB: {techClub.Name}");

// 4. 2 thành viên đăng ký tham dự sự kiện -> Status = Pending -> gọi Confirm()
PrintStepHeader(4, "Đăng ký tham dự sự kiện và xác nhận (Confirm)");
List<Registration> registrations = [];
Member[] attendeesToRegister = [sampleMembers[0], sampleMembers[1]];

foreach (Member member in attendeesToRegister)
{
    int activeRegistrations = registrations.Count(r => r.Status != RegistrationStatus.Cancelled);
    if (!workshopEvent.HasCapacity(activeRegistrations))
    {
        Console.WriteLine($"Sự kiện '{workshopEvent.Title}' đã hết chỗ.");
        continue;
    }

    Registration registration = Registration.Create(member.Id, workshopEvent.Id);
    registrations.Add(registration);
    Console.WriteLine($"  [Đăng ký mới] {member.Name} -> Trạng thái ban đầu: {registration.Status}");

    registration.Confirm();
    Console.WriteLine($"  [Đã xác nhận] {member.Name} -> Trạng thái hiện tại: {registration.Status}");
}

// 5. 1 thành viên thực hiện check-in -> tạo CheckIn record
PrintStepHeader(5, "Thực hiện Check-in tại sự kiện");
Member checkedInMember = sampleMembers[0];
Registration firstRegistration = registrations[0];
CheckIn checkInRecord = CheckIn.Create(firstRegistration.Id, CheckInMethod.QrCode);
List<CheckIn> checkIns = [checkInRecord];

Console.WriteLine($"Thành viên check-in: {checkedInMember.Name} ({checkedInMember.StudentCode})");
Console.WriteLine($"Chi tiết: {checkInRecord.Summary()}");

// 6. In báo cáo tham dự: số đăng ký, số check-in, danh sách tên
PrintStepHeader(6, $"Báo cáo tham dự — {workshopEvent.Title}");
int totalRegistrations = registrations.Count;
int confirmedCount = registrations.Count(r => r.Status == RegistrationStatus.Confirmed);
int totalCheckIns = checkIns.Count;

Console.WriteLine($"CLB tổ chức       : {techClub.Name}");
Console.WriteLine($"Sự kiện           : {workshopEvent.Title} (Sức chứa: {workshopEvent.Capacity})");
Console.WriteLine($"Số lượt đăng ký   : {totalRegistrations}");
Console.WriteLine($"Đã xác nhận       : {confirmedCount}");
Console.WriteLine($"Số lượt check-in  : {totalCheckIns}");
Console.WriteLine(SubSeparator);
Console.WriteLine("Danh sách sinh viên đăng ký:");

Dictionary<Guid, Member> memberLookup = techClub.Members.ToDictionary(m => m.Id);
HashSet<Guid> checkedInRegistrationIds = checkIns.Select(c => c.RegistrationId).ToHashSet();

for (int i = 0; i < registrations.Count; i++)
{
    Registration reg = registrations[i];
    Member member = memberLookup[reg.MemberId];
    string checkInState = checkedInRegistrationIds.Contains(reg.Id) ? "Đã check-in" : "Chưa check-in";
    Console.WriteLine($"  {i + 1}. {member.Name} ({member.StudentCode}) | Trạng thái: {reg.Status} | Điểm danh: {checkInState}");
}

// 7. Thử thao tác vi phạm luật nghiệp vụ (Confirm() phiếu đã huỷ) và bắt InvalidOperationException
PrintStepHeader(7, "Kiểm tra luật nghiệp vụ (Confirm phiếu đã huỷ)");
Member thirdMember = sampleMembers[2];
Registration cancelledRegistration = Registration.Create(thirdMember.Id, workshopEvent.Id);
Console.WriteLine($"Tạo phiếu đăng ký cho {thirdMember.Name} -> Trạng thái: {cancelledRegistration.Status}");

cancelledRegistration.Cancel();
Console.WriteLine($"Huỷ phiếu đăng ký -> Trạng thái hiện tại: {cancelledRegistration.Status}");

try
{
    Console.WriteLine("Thử gọi Confirm() trên phiếu đã huỷ...");
    cancelledRegistration.Confirm();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Bắt lỗi thành công - InvalidOperationException] {ex.Message}");
}

Console.WriteLine();
Console.WriteLine(SectionSeparator);
Console.WriteLine("Hoàn tất demo luồng nghiệp vụ EduHub Ch01.");
Console.WriteLine(SectionSeparator);
