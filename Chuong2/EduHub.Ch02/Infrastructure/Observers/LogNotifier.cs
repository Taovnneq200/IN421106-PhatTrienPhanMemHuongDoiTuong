using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure.Observers;

/// <summary>
/// Observer ghi log mỗi khi có sự kiện mới được tạo.
/// </summary>
public sealed class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    /// <summary>
    /// Khởi tạo <see cref="LogNotifier"/> với bộ ghi log.
    /// </summary>
    /// <param name="logger">Bộ ghi log hệ thống.</param>
    public LogNotifier(IAppLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public void OnEventCreated(Event ev, Club club)
    {
        ArgumentNullException.ThrowIfNull(ev);
        ArgumentNullException.ThrowIfNull(club);
        _logger.Info($"[LOG] Event created: '{ev.Title}' ({club.Name})");
    }
}
