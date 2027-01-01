using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng chỉ phụ trách lập kế hoạch và tạo sự kiện mới (ISP).
/// </summary>
public interface IEventPlanner
{
    /// <summary>
    /// Tạo mới một sự kiện thuộc câu lạc bộ.
    /// </summary>
    /// <param name="clubId">Mã câu lạc bộ tổ chức.</param>
    /// <param name="title">Tiêu đề sự kiện.</param>
    /// <param name="date">Ngày giờ tổ chức.</param>
    /// <param name="capacity">Sức chứa tối đa.</param>
    /// <param name="isOnline">Tổ chức trực tuyến hay trực tiếp.</param>
    /// <returns>Thực thể <see cref="Event"/> vừa tạo.</returns>
    Event CreateEvent(
        Guid clubId,
        string title,
        DateTime date,
        int capacity = Event.DefaultCapacity,
        bool isOnline = false);
}

/// <summary>
/// Hợp đồng chỉ phụ trách đăng ký tham dự sự kiện (ISP).
/// </summary>
public interface IEventRegistration
{
    /// <summary>
    /// Đăng ký một thành viên tham dự sự kiện.
    /// </summary>
    /// <param name="eventId">Mã sự kiện.</param>
    /// <param name="memberId">Mã thành viên.</param>
    /// <returns>Phiếu <see cref="Registration"/> được tạo.</returns>
    Registration Register(Guid eventId, Guid memberId);
}

/// <summary>
/// Hợp đồng chỉ phụ trách điểm danh (check-in) tại sự kiện (ISP).
/// </summary>
public interface IEventCheckIn
{
    /// <summary>
    /// Thực hiện check-in cho thành viên tại sự kiện.
    /// </summary>
    /// <param name="eventId">Mã sự kiện.</param>
    /// <param name="memberId">Mã thành viên.</param>
    /// <param name="method">Hình thức điểm danh thuộc <see cref="CheckInMethod"/>.</param>
    /// <returns>Bản ghi <see cref="Domain.CheckIn"/> mới tạo.</returns>
    CheckIn CheckIn(Guid eventId, Guid memberId, string method = CheckInMethod.QrCode);
}

/// <summary>
/// Hợp đồng chỉ phụ trách xuất báo cáo sự kiện (ISP).
/// </summary>
public interface IEventReport
{
    /// <summary>
    /// Xuất báo cáo theo chiến lược định dạng được chọn.
    /// </summary>
    /// <param name="strategy">Chiến lược định dạng báo cáo.</param>
    /// <returns>Chuỗi báo cáo đã định dạng.</returns>
    string ExportReport(IReportStrategy strategy);
}

/// <summary>
/// Hợp đồng điều phối sự kiện và quản lý các observer theo dõi sự kiện mới.
/// </summary>
public interface IEventService : IEventPlanner, IEventRegistration, IEventCheckIn
{
    /// <summary>
    /// Đăng ký một observer nhận thông báo khi có sự kiện mới.
    /// </summary>
    /// <param name="observer">Observer cần đăng ký.</param>
    void Subscribe(IEventObserver observer);

    /// <summary>
    /// Hủy đăng ký một observer.
    /// </summary>
    /// <param name="observer">Observer cần gỡ bỏ.</param>
    void Unsubscribe(IEventObserver observer);
}
