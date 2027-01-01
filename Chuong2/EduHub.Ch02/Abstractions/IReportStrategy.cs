using EduHub.Ch02.Infrastructure.Reporting;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Chiến lược định dạng dữ liệu báo cáo thống kê (Strategy Pattern).
/// </summary>
public interface IReportStrategy
{
    /// <summary>
    /// Tên định dạng của chiến lược (ví dụ: Console, CSV).
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Kết xuất danh sách thống kê câu lạc bộ thành chuỗi văn bản.
    /// </summary>
    /// <param name="stats">Danh sách số liệu thống kê theo từng CLB.</param>
    /// <returns>Chuỗi báo cáo hoàn chỉnh.</returns>
    string Render(IReadOnlyList<ClubStat> stats);
}
