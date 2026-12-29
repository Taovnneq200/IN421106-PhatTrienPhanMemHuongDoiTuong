namespace EduHub.Ch01.Domain;

/// <summary>
/// Các hằng số biểu diễn trạng thái hợp lệ của phiếu đăng ký sự kiện.
/// </summary>
public static class RegistrationStatus
{
    /// <summary>
    /// Phiếu mới tạo, đang chờ xác nhận.
    /// </summary>
    public const string Pending = "Pending";

    /// <summary>
    /// Phiếu đã được ban quản lý CLB xác nhận.
    /// </summary>
    public const string Confirmed = "Confirmed";

    /// <summary>
    /// Phiếu đã bị huỷ.
    /// </summary>
    public const string Cancelled = "Cancelled";
}

/// <summary>
/// Đại diện cho phiếu đăng ký tham dự sự kiện của một thành viên (bảng nối Member ↔ Event).
/// </summary>
public sealed class Registration
{
    /// <summary>
    /// Mã định danh duy nhất của phiếu đăng ký.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Mã thành viên đăng ký (Khóa ngoại tới <see cref="Member"/>).
    /// </summary>
    public Guid MemberId { get; private set; }

    /// <summary>
    /// Mã sự kiện được đăng ký (Khóa ngoại tới <see cref="Event"/>).
    /// </summary>
    public Guid EventId { get; private set; }

    /// <summary>
    /// Thời điểm gửi đăng ký.
    /// </summary>
    public DateTime RegisteredAt { get; private set; }

    /// <summary>
    /// Trạng thái hiện tại của phiếu đăng ký (sử dụng hằng số trong <see cref="RegistrationStatus"/>).
    /// </summary>
    public string Status { get; private set; }

    private Registration(Guid id, Guid memberId, Guid eventId, DateTime registeredAt)
    {
        Id = id;
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = registeredAt;
        Status = RegistrationStatus.Pending;
    }

    /// <summary>
    /// Tạo phiếu đăng ký mới ở trạng thái <see cref="RegistrationStatus.Pending"/>.
    /// </summary>
    /// <param name="memberId">Mã thành viên (không được rỗng).</param>
    /// <param name="eventId">Mã sự kiện (không được rỗng).</param>
    /// <param name="registeredAt">Thời điểm đăng ký; mặc định là thời gian hiện tại.</param>
    /// <returns>Thực thể <see cref="Registration"/> ở trạng thái chờ xác nhận.</returns>
    /// <exception cref="ArgumentException">Ném ra khi <paramref name="memberId"/> hoặc <paramref name="eventId"/> rỗng.</exception>
    public static Registration Create(Guid memberId, Guid eventId, DateTime? registeredAt = null)
    {
        if (memberId == Guid.Empty)
        {
            throw new ArgumentException("MemberId không được là Guid rỗng.", nameof(memberId));
        }

        if (eventId == Guid.Empty)
        {
            throw new ArgumentException("EventId không được là Guid rỗng.", nameof(eventId));
        }

        return new Registration(Guid.NewGuid(), memberId, eventId, registeredAt ?? DateTime.Now);
    }

    /// <summary>
    /// Xác nhận phiếu đăng ký (chuyển từ <see cref="RegistrationStatus.Pending"/> sang <see cref="RegistrationStatus.Confirmed"/>).
    /// </summary>
    /// <exception cref="InvalidOperationException">Ném ra khi phiếu đã bị huỷ hoặc đã được xác nhận trước đó.</exception>
    public void Confirm()
    {
        if (Status == RegistrationStatus.Cancelled)
        {
            throw new InvalidOperationException("Không thể xác nhận phiếu đăng ký đã bị huỷ.");
        }

        if (Status == RegistrationStatus.Confirmed)
        {
            throw new InvalidOperationException("Phiếu đăng ký này đã được xác nhận trước đó.");
        }

        Status = RegistrationStatus.Confirmed;
    }

    /// <summary>
    /// Huỷ phiếu đăng ký hiện tại.
    /// </summary>
    /// <exception cref="InvalidOperationException">Ném ra khi phiếu đã bị huỷ trước đó.</exception>
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
        {
            throw new InvalidOperationException("Phiếu đăng ký này đã bị huỷ trước đó.");
        }

        Status = RegistrationStatus.Cancelled;
    }

    /// <summary>
    /// Trả về chuỗi mô tả ngắn gọn của phiếu đăng ký.
    /// </summary>
    public override string ToString()
        => $"Registration[{Id.ToString()[..8]}] Member={MemberId.ToString()[..8]} Event={EventId.ToString()[..8]} Status={Status}";
}
