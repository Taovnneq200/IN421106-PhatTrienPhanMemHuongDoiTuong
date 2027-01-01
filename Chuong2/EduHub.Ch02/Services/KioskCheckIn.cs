using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

/// <summary>
/// Thiết bị check-in chuyên biệt tại quầy (minh họa ISP: chỉ phụ thuộc và cài đặt <see cref="IEventCheckIn"/>).
/// </summary>
public sealed class KioskCheckIn : IEventCheckIn
{
    private readonly IEventRepository _events;
    private readonly IAppLogger _logger;

    /// <summary>
    /// Khởi tạo <see cref="KioskCheckIn"/>.
    /// </summary>
    /// <param name="events">Kho sự kiện.</param>
    /// <param name="logger">Bộ ghi log.</param>
    public KioskCheckIn(IEventRepository events, IAppLogger logger)
    {
        _events = events ?? throw new ArgumentNullException(nameof(events));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public CheckIn CheckIn(Guid eventId, Guid memberId, string method = CheckInMethod.QrCode)
    {
        Event ev = _events.GetById(eventId)
            ?? throw new KeyNotFoundException($"Không tìm thấy sự kiện với Id '{eventId}'.");

        CheckIn checkIn = ev.CheckIn(memberId, method);
        _logger.Info($"[Kiosk] {checkIn.Summary()}");
        return checkIn;
    }
}
