using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng chỉ đọc dữ liệu câu lạc bộ (tách riêng để đảm bảo LSP).
/// </summary>
public interface IClubReader
{
    /// <summary>
    /// Lấy danh sách tất cả câu lạc bộ hiện có.
    /// </summary>
    IReadOnlyList<Club> GetAll();

    /// <summary>
    /// Tìm câu lạc bộ theo mã định danh.
    /// </summary>
    /// <param name="id">Mã định danh câu lạc bộ.</param>
    /// <returns>Câu lạc bộ tương ứng hoặc <c>null</c> nếu không tìm thấy.</returns>
    Club? GetById(Guid id);
}
