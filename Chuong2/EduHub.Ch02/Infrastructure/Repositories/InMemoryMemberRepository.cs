using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure.Repositories;

/// <summary>
/// Kho lưu trữ thành viên trên bộ nhớ (In-Memory).
/// </summary>
public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _members = [];

    /// <inheritdoc />
    public void Add(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        _members.Add(member);
    }

    /// <inheritdoc />
    public Member? GetById(Guid id) => _members.FirstOrDefault(m => m.Id == id);

    /// <inheritdoc />
    public IReadOnlyList<Member> GetAll() => _members.AsReadOnly();
}
