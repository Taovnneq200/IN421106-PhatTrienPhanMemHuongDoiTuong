using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng lưu trữ và truy vấn sự kiện.
/// </summary>
public interface IEventRepository
{
    /// <summary>
    /// Thêm sự kiện mới vào kho dữ liệu.
    /// </summary>
    /// <param name="ev">Thực thể sự kiện.</param>
    void Add(Event ev);

    /// <summary>
    /// Tìm sự kiện theo mã định danh.
    /// </summary>
    /// <param name="id">Mã định danh sự kiện.</param>
    /// <returns>Sự kiện tương ứng hoặc <c>null</c>.</returns>
    Event? GetById(Guid id);

    /// <summary>
    /// Lấy tất cả sự kiện.
    /// </summary>
    IReadOnlyList<Event> GetAll();

    /// <summary>
    /// Lấy danh sách sự kiện thuộc một câu lạc bộ cụ thể.
    /// </summary>
    /// <param name="clubId">Mã định danh câu lạc bộ.</param>
    IReadOnlyList<Event> GetByClubId(Guid clubId);
}
