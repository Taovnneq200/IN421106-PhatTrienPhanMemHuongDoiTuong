using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure.Reporting;

/// <summary>
/// Chiến lược kết xuất báo cáo sang định dạng CSV.
/// </summary>
public sealed class CsvReportStrategy : IReportStrategy
{
    private const string Header = "Club,Members,Events,Registered,CheckedIn";

    /// <inheritdoc />
    public string Name => "CSV";

    /// <inheritdoc />
    public string Render(IReadOnlyList<ClubStat> stats)
    {
        ArgumentNullException.ThrowIfNull(stats);
        if (stats.Count == 0)
        {
            return Header;
        }

        IEnumerable<string> rows = stats.Select(s =>
            $"\"{EscapeCsv(s.ClubName)}\",{s.Members},{s.Events},{s.Registered},{s.CheckedIn}");

        return string.Join("\n", new[] { Header }.Concat(rows));
    }

    private static string EscapeCsv(string value) => value.Replace("\"", "\"\"");
}
