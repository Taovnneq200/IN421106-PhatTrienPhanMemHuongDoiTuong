using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure.Notifications;

/// <summary>
/// Dịch vụ gửi thông báo qua kênh Slack.
/// </summary>
public sealed class SlackNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message)
        => Console.WriteLine($"  [SLACK] to {to}: {message}");
}
