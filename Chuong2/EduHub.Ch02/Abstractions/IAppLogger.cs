namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng ghi nhận nhật ký hoạt động (logging) độc lập với phương tiện xuất.
/// </summary>
public interface IAppLogger
{
    /// <summary>
    /// Ghi thông điệp thông tin.
    /// </summary>
    /// <param name="message">Nội dung thông điệp.</param>
    void Info(string message);

    /// <summary>
    /// Ghi thông điệp cảnh báo.
    /// </summary>
    /// <param name="message">Nội dung cảnh báo.</param>
    void Warn(string message);

    /// <summary>
    /// Ghi thông điệp lỗi.
    /// </summary>
    /// <param name="message">Nội dung lỗi.</param>
    void Error(string message);
}
