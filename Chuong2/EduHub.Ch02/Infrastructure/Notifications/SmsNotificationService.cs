using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure.Notifications;

/// <summary>
/// Dịch vụ gửi thông báo qua SMS.
/// </summary>
public sealed class SmsNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message)
        => Console.WriteLine($"  [SMS] to {to}: {message}");
}
