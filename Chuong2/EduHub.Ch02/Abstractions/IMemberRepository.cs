using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng lưu trữ và truy xuất thông tin thành viên.
/// </summary>
public interface IMemberRepository
{
    /// <summary>
    /// Thêm thành viên vào kho dữ liệu.
    /// </summary>
    /// <param name="member">Thực thể thành viên.</param>
    void Add(Member member);

    /// <summary>
    /// Tìm thành viên theo mã định danh.
    /// </summary>
    /// <param name="id">Mã định danh thành viên.</param>
    /// <returns>Thành viên tương ứng hoặc <c>null</c>.</returns>
    Member? GetById(Guid id);

    /// <summary>
    /// Lấy toàn bộ thành viên trong hệ thống.
    /// </summary>
    IReadOnlyList<Member> GetAll();
}
