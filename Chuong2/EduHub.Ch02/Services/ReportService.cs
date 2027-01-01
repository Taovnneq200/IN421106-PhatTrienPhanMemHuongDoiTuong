using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Infrastructure.Reporting;

namespace EduHub.Ch02.Services;

/// <summary>
/// Dịch vụ tổng hợp số liệu và xuất báo cáo thông qua <see cref="IReportStrategy"/> (OCP + Strategy).
/// </summary>
public sealed class ReportService : IReportService
{
    private readonly IClubReader _clubs;
    private readonly IEventRepository _events;

    /// <summary>
    /// Khởi tạo <see cref="ReportService"/>.
    /// </summary>
    /// <param name="clubs">Bộ đọc danh sách câu lạc bộ.</param>
    /// <param name="events">Kho sự kiện.</param>
    public ReportService(IClubReader clubs, IEventRepository events)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _events = events ?? throw new ArgumentNullException(nameof(events));
    }

    /// <inheritdoc />
    public string Generate(IReportStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);

        IReadOnlyList<Club> allClubs = _clubs.GetAll();
        List<ClubStat> stats = allClubs.Select(club =>
        {
            IReadOnlyList<Event> clubEvents = _events.GetByClubId(club.Id);
            int totalRegistered = clubEvents.Sum(e => e.RegisteredCount);
            int totalCheckedIn = clubEvents.Sum(e => e.CheckedInCount);
            return new ClubStat(
                club.Name,
                club.MemberCount(),
                clubEvents.Count,
                totalRegistered,
                totalCheckedIn);
        }).ToList();

        return strategy.Render(stats);
    }

    /// <inheritdoc />
    public string ExportReport(IReportStrategy strategy) => Generate(strategy);
}
