using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

/// <summary>
/// Dịch vụ điều phối sự kiện, phát thông báo tới các <see cref="IEventObserver"/> khi tạo sự kiện mới.
/// </summary>
public sealed class EventService : IEventService
{
    private readonly IClubReader _clubs;
    private readonly IEventRepository _events;
    private readonly IAppLogger _logger;
    private readonly List<IEventObserver> _observers = [];

    /// <summary>
    /// Khởi tạo <see cref="EventService"/> với các phụ thuộc trừu tượng.
    /// </summary>
    /// <param name="clubs">Bộ đọc thông tin câu lạc bộ.</param>
    /// <param name="events">Kho lưu trữ sự kiện.</param>
    /// <param name="logger">Bộ ghi log.</param>
    public EventService(IClubReader clubs, IEventRepository events, IAppLogger logger)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _events = events ?? throw new ArgumentNullException(nameof(events));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public void Subscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    /// <inheritdoc />
    public void Unsubscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Remove(observer);
    }

    /// <inheritdoc />
    public Event CreateEvent(
        Guid clubId,
        string title,
        DateTime date,
        int capacity = Event.DefaultCapacity,
        bool isOnline = false)
    {
        Club club = _clubs.GetById(clubId)
            ?? throw new KeyNotFoundException($"Không tìm thấy CLB với Id '{clubId}'.");

        Event ev = Event.Create(clubId, title, date, capacity, isOnline);
        _events.Add(ev);

        foreach (IEventObserver observer in _observers.ToList())
        {
            observer.OnEventCreated(ev, club);
        }

        return ev;
    }

    /// <inheritdoc />
    public Registration Register(Guid eventId, Guid memberId)
    {
        Event ev = GetEventOrThrow(eventId);
        Registration registration = ev.Register(memberId);
        _logger.Info($"Member {memberId.ToString()[..8]} registered for '{ev.Title}'.");
        return registration;
    }

    /// <inheritdoc />
    public CheckIn CheckIn(Guid eventId, Guid memberId, string method = CheckInMethod.QrCode)
    {
        Event ev = GetEventOrThrow(eventId);
        CheckIn checkIn = ev.CheckIn(memberId, method);
        _logger.Info($"Check-in recorded for '{ev.Title}': {checkIn.Summary()}");
        return checkIn;
    }

    private Event GetEventOrThrow(Guid eventId)
        => _events.GetById(eventId)
           ?? throw new KeyNotFoundException($"Không tìm thấy sự kiện với Id '{eventId}'.");
}
