using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng lưu trữ câu lạc bộ hỗ trợ cả đọc và ghi.
/// </summary>
public interface IClubRepository : IClubReader
{
    /// <summary>
    /// Lưu một câu lạc bộ mới vào kho dữ liệu.
    /// </summary>
    /// <param name="club">Thực thể câu lạc bộ cần lưu.</param>
    void Add(Club club);
}
