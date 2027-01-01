using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure.Notifications;

/// <summary>
/// Dịch vụ gửi thông báo qua Email.
/// </summary>
public sealed class EmailNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message)
        => Console.WriteLine($"  [EMAIL] to {to}: {message}");
}
