using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure.Repositories;

/// <summary>
/// Kho lưu trữ câu lạc bộ trên bộ nhớ (In-Memory).
/// </summary>
public sealed class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = [];

    /// <inheritdoc />
    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _clubs.Add(club);
    }

    /// <inheritdoc />
    public IReadOnlyList<Club> GetAll() => _clubs.AsReadOnly();

    /// <inheritdoc />
    public Club? GetById(Guid id) => _clubs.FirstOrDefault(c => c.Id == id);
}
