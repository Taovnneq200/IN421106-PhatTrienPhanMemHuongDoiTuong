using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure.Observers;

/// <summary>
/// Observer gửi thông báo qua email cho tất cả thành viên của CLB khi có sự kiện mới.
/// </summary>
public sealed class EmailNotifier : IEventObserver
{
    private readonly INotificationService _notifier;

    /// <summary>
    /// Khởi tạo <see cref="EmailNotifier"/> với dịch vụ gửi thông báo.
    /// </summary>
    /// <param name="notifier">Dịch vụ thông báo.</param>
    public EmailNotifier(INotificationService notifier)
    {
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
    }

    /// <inheritdoc />
    public void OnEventCreated(Event ev, Club club)
    {
        ArgumentNullException.ThrowIfNull(ev);
        ArgumentNullException.ThrowIfNull(club);

        string message = $"New event '{ev.Title}' on {ev.Date:dd/MM/yyyy} ({club.Name})";
        foreach (Member member in club.Members)
        {
            _notifier.Send(member.Email, message);
        }
    }
}
