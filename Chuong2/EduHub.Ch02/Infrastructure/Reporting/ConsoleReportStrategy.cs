using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure.Reporting;

/// <summary>
/// Chiến lược kết xuất báo cáo thân thiện để hiển thị trên Console.
/// </summary>
public sealed class ConsoleReportStrategy : IReportStrategy
{
    /// <inheritdoc />
    public string Name => "Console";

    /// <inheritdoc />
    public string Render(IReadOnlyList<ClubStat> stats)
    {
        ArgumentNullException.ThrowIfNull(stats);
        if (stats.Count == 0)
        {
            return "(Chưa có dữ liệu câu lạc bộ)";
        }

        return string.Join(
            Environment.NewLine,
            stats.Select(s =>
                $"Club: {s.ClubName} | Members: {s.Members} | Events: {s.Events} | Registered: {s.Registered} | CheckedIn: {s.CheckedIn}"));
    }
}
