using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure.Repositories;

/// <summary>
/// Kho dữ liệu câu lạc bộ chỉ đọc, chỉ cài đặt <see cref="IClubReader"/> để tuân thủ LSP.
/// </summary>
public sealed class ReadOnlyClubRepository : IClubReader
{
    private readonly IReadOnlyList<Club> _clubs;

    /// <summary>
    /// Khởi tạo kho chỉ đọc từ danh sách câu lạc bộ ban đầu.
    /// </summary>
    /// <param name="initialClubs">Danh sách câu lạc bộ ban đầu.</param>
    public ReadOnlyClubRepository(IEnumerable<Club> initialClubs)
    {
        ArgumentNullException.ThrowIfNull(initialClubs);
        _clubs = initialClubs.ToList().AsReadOnly();
    }

    /// <inheritdoc />
    public IReadOnlyList<Club> GetAll() => _clubs;

    /// <inheritdoc />
    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);
}
