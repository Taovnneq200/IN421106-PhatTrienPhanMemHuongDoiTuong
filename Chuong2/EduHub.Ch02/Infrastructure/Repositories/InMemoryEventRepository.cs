using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure.Repositories;

/// <summary>
/// Kho lưu trữ sự kiện trên bộ nhớ (In-Memory).
/// </summary>
public sealed class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _events = [];

    /// <inheritdoc />
    public void Add(Event ev)
    {
        ArgumentNullException.ThrowIfNull(ev);
        _events.Add(ev);
    }

    /// <inheritdoc />
    public Event? GetById(Guid id) => _events.FirstOrDefault(e => e.Id == id);

    /// <inheritdoc />
    public IReadOnlyList<Event> GetAll() => _events.AsReadOnly();

    /// <inheritdoc />
    public IReadOnlyList<Event> GetByClubId(Guid clubId)
        => _events.Where(e => e.ClubId == clubId).ToList().AsReadOnly();
}
