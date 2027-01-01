using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Giao diện lắng nghe khi có sự kiện mới được tạo (Observer Pattern).
/// </summary>
public interface IEventObserver
{
    /// <summary>
    /// Được gọi tự động ngay sau khi sự kiện mới được tạo thành công.
    /// </summary>
    /// <param name="ev">Sự kiện vừa được tạo.</param>
    /// <param name="club">Câu lạc bộ chủ trì sự kiện.</param>
    void OnEventCreated(Event ev, Club club);
}
