namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng dịch vụ tổng hợp và xuất báo cáo thống kê câu lạc bộ.
/// </summary>
public interface IReportService : IEventReport
{
    /// <summary>
    /// Sinh báo cáo thống kê theo chiến lược định dạng được chỉ định.
    /// </summary>
    /// <param name="strategy">Chiến lược xuất báo cáo.</param>
    /// <returns>Nội dung báo cáo đã định dạng.</returns>
    string Generate(IReportStrategy strategy);
}
