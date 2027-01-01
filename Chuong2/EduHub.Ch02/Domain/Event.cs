namespace EduHub.Ch02.Domain;

/// <summary>
/// Đại diện cho một sự kiện do Câu lạc bộ tổ chức trong hệ thống EduHub.
/// </summary>
public sealed class Event
{
    /// <summary>
    /// Sức chứa mặc định cho một sự kiện mới.
    /// </summary>
    public const int DefaultCapacity = 50;

    private readonly List<Registration> _registrations = [];
    private readonly List<CheckIn> _checkIns = [];

    /// <summary>
    /// Mã định danh duy nhất của sự kiện.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Mã câu lạc bộ chủ trì sự kiện (Khóa ngoại tới <see cref="Club"/>).
    /// </summary>
    public Guid ClubId { get; private set; }

    /// <summary>
    /// Tiêu đề sự kiện.
    /// </summary>
    public string Title { get; private set; }

    /// <summary>
    /// Ngày giờ tổ chức sự kiện.
    /// </summary>
    public DateTime Date { get; private set; }

    /// <summary>
    /// Sức chứa tối đa của sự kiện.
    /// </summary>
    public int Capacity { get; private set; }

    /// <summary>
    /// Cho biết sự kiện diễn ra trực tuyến (<c>true</c>) hay trực tiếp (<c>false</c>).
    /// </summary>
    public bool IsOnline { get; private set; }

    /// <summary>
    /// Danh sách phiếu đăng ký của sự kiện (chỉ đọc).
    /// </summary>
    public IReadOnlyList<Registration> Registrations => _registrations.AsReadOnly();

    /// <summary>
    /// Danh sách lượt điểm danh của sự kiện (chỉ đọc).
    /// </summary>
    public IReadOnlyList<CheckIn> CheckIns => _checkIns.AsReadOnly();

    /// <summary>
    /// Số lượt đăng ký chưa bị huỷ.
    /// </summary>
    public int RegisteredCount => _registrations.Count(r => r.Status != RegistrationStatus.Cancelled);

    /// <summary>
    /// Số lượt đã check-in tại sự kiện.
    /// </summary>
    public int CheckedInCount => _checkIns.Count;

    private Event(Guid id, Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        Id = id;
        ClubId = clubId;
        Title = title;
        Date = date;
        Capacity = capacity;
        IsOnline = isOnline;
    }

    /// <summary>
    /// Khởi tạo đối tượng <see cref="Event"/> mới với kiểm tra ràng buộc nghiệp vụ.
    /// </summary>
    /// <param name="clubId">Mã CLB tổ chức (không được là <see cref="Guid.Empty"/>).</param>
    /// <param name="title">Tiêu đề sự kiện (không được rỗng).</param>
    /// <param name="date">Ngày giờ tổ chức.</param>
    /// <param name="capacity">Sức chứa tối đa (phải lớn hơn 0).</param>
    /// <param name="isOnline">Hình thức trực tuyến hoặc trực tiếp.</param>
    /// <returns>Thực thể <see cref="Event"/> hợp lệ.</returns>
    /// <exception cref="ArgumentException">Ném ra khi <paramref name="clubId"/> hoặc <paramref name="title"/> không hợp lệ.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Ném ra khi <paramref name="capacity"/> nhỏ hơn hoặc bằng 0.</exception>
    public static Event Create(
        Guid clubId,
        string title,
        DateTime date,
        int capacity = DefaultCapacity,
        bool isOnline = false)
    {
        if (clubId == Guid.Empty)
        {
            throw new ArgumentException("ClubId không được là Guid rỗng.", nameof(clubId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Tiêu đề sự kiện không được để trống.", nameof(title));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Sức chứa sự kiện phải lớn hơn 0.");
        }

        return new Event(Guid.NewGuid(), clubId, title.Trim(), date, capacity, isOnline);
    }

    /// <summary>
    /// Kiểm tra sự kiện còn đủ chỗ cho lượt đăng ký tiếp theo hay không.
    /// </summary>
    /// <param name="registeredCount">Số lượng đã đăng ký hiện tại.</param>
    /// <returns><c>true</c> nếu vẫn còn chỗ; ngược lại <c>false</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Ném ra khi <paramref name="registeredCount"/> âm.</exception>
    public bool HasCapacity(int registeredCount)
    {
        if (registeredCount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(registeredCount),
                registeredCount,
                "Số lượng đã đăng ký không được âm.");
        }

        return registeredCount < Capacity;
    }

    /// <summary>
    /// Đăng ký thành viên tham dự sự kiện và tự động xác nhận nếu còn chỗ.
    /// </summary>
    /// <param name="memberId">Mã định danh thành viên.</param>
    /// <returns>Phiếu <see cref="Registration"/> đã được xác nhận.</returns>
    /// <exception cref="ArgumentException">Ném ra khi <paramref name="memberId"/> là <see cref="Guid.Empty"/>.</exception>
    /// <exception cref="InvalidOperationException">Ném ra khi sự kiện hết chỗ hoặc thành viên đã đăng ký.</exception>
    public Registration Register(Guid memberId)
    {
        if (memberId == Guid.Empty)
        {
            throw new ArgumentException("MemberId không được là Guid rỗng.", nameof(memberId));
        }

        bool alreadyRegistered = _registrations.Any(
            r => r.MemberId == memberId && r.Status != RegistrationStatus.Cancelled);

        if (alreadyRegistered)
        {
            throw new InvalidOperationException("Thành viên đã đăng ký sự kiện này trước đó.");
        }

        if (!HasCapacity(RegisteredCount))
        {
            throw new InvalidOperationException($"Sự kiện '{Title}' đã hết chỗ (tối đa {Capacity}).");
        }

        var registration = Domain.Registration.Create(memberId, Id);
        registration.Confirm();
        _registrations.Add(registration);
        return registration;
    }

    /// <summary>
    /// Thực hiện điểm danh cho thành viên đã đăng ký và được xác nhận tại sự kiện.
    /// </summary>
    /// <param name="memberId">Mã định danh thành viên.</param>
    /// <param name="method">Hình thức điểm danh thuộc <see cref="CheckInMethod"/>.</param>
    /// <returns>Bản ghi <see cref="Domain.CheckIn"/> mới tạo.</returns>
    /// <exception cref="InvalidOperationException">Ném ra khi thành viên chưa đăng ký hợp lệ hoặc đã check-in trước đó.</exception>
    public CheckIn CheckIn(Guid memberId, string method = CheckInMethod.QrCode)
    {
        Registration? registration = _registrations.FirstOrDefault(
            r => r.MemberId == memberId && r.Status == RegistrationStatus.Confirmed);

        if (registration is null)
        {
            throw new InvalidOperationException(
                "Chỉ thành viên đã đăng ký và được xác nhận mới được phép check-in.");
        }

        if (_checkIns.Any(c => c.RegistrationId == registration.Id))
        {
            throw new InvalidOperationException("Thành viên này đã thực hiện check-in trước đó.");
        }

        var checkIn = Domain.CheckIn.Create(registration.Id, method);
        _checkIns.Add(checkIn);
        return checkIn;
    }

    /// <summary>
    /// Trả về chuỗi mô tả ngắn gọn thông tin sự kiện.
    /// </summary>
    public override string ToString()
        => $"{Title} | Ngày: {Date:dd/MM/yyyy HH:mm} | Sức chứa: {Capacity} | Hình thức: {(IsOnline ? "Online" : "Offline")}";
}
