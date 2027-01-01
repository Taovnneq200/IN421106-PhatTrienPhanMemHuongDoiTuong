using EduHub.Ch02.Infrastructure.Notifications;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Factory interface tạo dịch vụ thông báo tương ứng với kênh được chọn.
/// </summary>
public interface INotificationServiceFactory
{
    /// <summary>
    /// Tạo thực thể <see cref="INotificationService"/> theo <paramref name="channel"/>.
    /// </summary>
    /// <param name="channel">Kênh thông báo mong muốn.</param>
    /// <returns>Cài đặt <see cref="INotificationService"/> phù hợp.</returns>
    INotificationService Create(NotificationChannel channel);
}
