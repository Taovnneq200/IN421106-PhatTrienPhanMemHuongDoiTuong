namespace EduHub.Ch02.Infrastructure.Notifications;

/// <summary>
/// Các kênh gửi thông báo được hỗ trợ trong hệ thống EduHub.
/// </summary>
public enum NotificationChannel
{
    /// <summary>
    /// Gửi thông báo qua thư điện tử.
    /// </summary>
    Email,

    /// <summary>
    /// Gửi thông báo qua tin nhắn SMS.
    /// </summary>
    Sms,

    /// <summary>
    /// Gửi thông báo qua kênh Slack.
    /// </summary>
    Slack
}
