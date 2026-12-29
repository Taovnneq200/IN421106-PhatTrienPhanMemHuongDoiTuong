namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho một sự kiện do Câu lạc bộ tổ chức trên hệ thống EduHub.
/// </summary>
public sealed class Event
{
    /// <summary>
    /// Mã định danh duy nhất của sự kiện.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Mã định danh câu lạc bộ chủ trì sự kiện (Khóa ngoại tới <see cref="Club"/>).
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
    /// Số lượng người tham dự tối đa.
    /// </summary>
    public int Capacity { get; private set; }

    /// <summary>
    /// Cho biết sự kiện tổ chức trực tuyến (<c>true</c>) hay trực tiếp (<c>false</c>).
    /// </summary>
    public bool IsOnline { get; private set; }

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
    /// <param name="title">Tên sự kiện (không được rỗng).</param>
    /// <param name="date">Ngày giờ tổ chức sự kiện.</param>
    /// <param name="capacity">Sức chứa tối đa (phải lớn hơn 0).</param>
    /// <param name="isOnline">Hình thức trực tuyến hoặc trực tiếp.</param>
    /// <returns>Một thực thể <see cref="Event"/> hợp lệ.</returns>
    /// <exception cref="ArgumentException">Ném ra khi <paramref name="clubId"/> rỗng hoặc <paramref name="title"/> rỗng.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Ném ra khi <paramref name="capacity"/> nhỏ hơn hoặc bằng 0.</exception>
    public static Event Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline = false)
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
    /// Kiểm tra sự kiện còn đủ chỗ trống cho lượt đăng ký tiếp theo hay không.
    /// </summary>
    /// <param name="registeredCount">Số lượng lượt đăng ký hợp lệ hiện tại.</param>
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
    /// Trả về chuỗi mô tả ngắn gọn thông tin sự kiện.
    /// </summary>
    public override string ToString()
        => $"{Title} | Ngày: {Date:dd/MM/yyyy HH:mm} | Sức chứa: {Capacity} | Hình thức: {(IsOnline ? "Online" : "Offline")}";
}
