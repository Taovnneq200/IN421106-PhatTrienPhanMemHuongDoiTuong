namespace EduHub.Ch02.Infrastructure.Reporting;

/// <summary>
/// Dữ liệu thống kê tổng hợp cho từng câu lạc bộ phục vụ xuất báo cáo.
/// </summary>
/// <param name="ClubName">Tên câu lạc bộ.</param>
/// <param name="Members">Tổng số thành viên.</param>
/// <param name="Events">Tổng số sự kiện đã tổ chức.</param>
/// <param name="Registered">Tổng số lượt đăng ký hợp lệ.</param>
/// <param name="CheckedIn">Tổng số lượt đã check-in.</param>
public sealed record ClubStat(
    string ClubName,
    int Members,
    int Events,
    int Registered,
    int CheckedIn);
