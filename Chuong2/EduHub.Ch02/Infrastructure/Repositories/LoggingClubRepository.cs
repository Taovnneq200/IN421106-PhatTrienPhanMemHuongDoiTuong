using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Infrastructure.Repositories;

/// <summary>
/// Decorator bọc <see cref="IClubRepository"/> để tự động ghi log thao tác mà không sửa class gốc.
/// </summary>
public sealed class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    /// <summary>
    /// Khởi tạo decorator ghi log cho kho câu lạc bộ.
    /// </summary>
    /// <param name="inner">Repository gốc bên trong.</param>
    /// <param name="logger">Bộ ghi log.</param>
    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _logger.Info($"[repo] Add club '{club.Name}'");
        _inner.Add(club);
    }

    /// <inheritdoc />
    public IReadOnlyList<Club> GetAll()
    {
        _logger.Info("[repo] GetAll clubs");
        return _inner.GetAll();
    }

    /// <inheritdoc />
    public Club? GetById(Guid id)
    {
        _logger.Info($"[repo] GetById club {id}");
        return _inner.GetById(id);
    }
}
