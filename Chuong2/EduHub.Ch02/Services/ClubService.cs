using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Services;

/// <summary>
/// Dịch vụ điều phối nghiệp vụ câu lạc bộ và thành viên, nhận mọi phụ thuộc qua constructor (DIP).
/// </summary>
public sealed class ClubService : IClubService
{
    private readonly IClubRepository _clubs;
    private readonly IMemberRepository _members;
    private readonly INotificationService _notifier;
    private readonly IAppLogger _logger;

    /// <summary>
    /// Khởi tạo <see cref="ClubService"/> với các phụ thuộc trừu tượng.
    /// </summary>
    /// <param name="clubs">Kho câu lạc bộ.</param>
    /// <param name="members">Kho thành viên.</param>
    /// <param name="notifier">Dịch vụ gửi thông báo.</param>
    /// <param name="logger">Bộ ghi log.</param>
    public ClubService(
        IClubRepository clubs,
        IMemberRepository members,
        INotificationService notifier,
        IAppLogger logger)
    {
        _clubs = clubs ?? throw new ArgumentNullException(nameof(clubs));
        _members = members ?? throw new ArgumentNullException(nameof(members));
        _notifier = notifier ?? throw new ArgumentNullException(nameof(notifier));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public Club CreateClub(string name, string description, string presidentEmail)
    {
        if (string.IsNullOrWhiteSpace(presidentEmail) || !presidentEmail.Contains('@'))
        {
            throw new ArgumentException("Email chủ nhiệm không hợp lệ.", nameof(presidentEmail));
        }

        Club club = Club.Create(name, description);
        _clubs.Add(club);
        _logger.Info($"Club created: {club.Name}");
        _notifier.Send(presidentEmail.Trim(), $"Club '{club.Name}' has been created.");
        return club;
    }

    /// <inheritdoc />
    public Member AddMember(Guid clubId, string name, string email, string studentCode)
    {
        Club club = _clubs.GetById(clubId)
            ?? throw new KeyNotFoundException($"Không tìm thấy CLB với Id '{clubId}'.");

        Member member = Member.Create(name, email, studentCode);
        club.AddMember(member);
        _members.Add(member);
        _logger.Info($"Member '{member.Name}' ({member.StudentCode}) added to '{club.Name}'.");
        return member;
    }

    /// <inheritdoc />
    public IReadOnlyList<Club> GetAllClubs() => _clubs.GetAll();
}
