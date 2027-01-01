using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure.Notifications;

/// <summary>
/// Factory tạo thực thể <see cref="INotificationService"/> dựa trên <see cref="NotificationChannel"/>.
/// </summary>
public sealed class NotificationServiceFactory : INotificationServiceFactory
{
    /// <inheritdoc />
    /// <exception cref="ArgumentOutOfRangeException">Ném ra khi kênh thông báo không được hỗ trợ.</exception>
    public INotificationService Create(NotificationChannel channel) => channel switch
    {
        NotificationChannel.Email => new EmailNotificationService(),
        NotificationChannel.Sms => new SmsNotificationService(),
        NotificationChannel.Slack => new SlackNotificationService(),
        _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Kênh thông báo không hợp lệ.")
    };
}
