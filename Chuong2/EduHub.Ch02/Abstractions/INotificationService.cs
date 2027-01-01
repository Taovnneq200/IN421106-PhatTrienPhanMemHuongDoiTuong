namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng dịch vụ gửi thông báo đến người dùng.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Gửi thông báo tới địa chỉ người nhận.
    /// </summary>
    /// <param name="to">Địa chỉ nhận (email, số điện thoại hoặc kênh Slack).</param>
    /// <param name="message">Nội dung thông báo.</param>
    void Send(string to, string message);
}
