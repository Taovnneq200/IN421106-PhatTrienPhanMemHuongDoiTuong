using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Abstractions;

/// <summary>
/// Hợp đồng điều phối nghiệp vụ quản lý câu lạc bộ và thành viên.
/// </summary>
public interface IClubService
{
    /// <summary>
    /// Tạo câu lạc bộ mới, lưu vào kho và thông báo cho chủ nhiệm.
    /// </summary>
    /// <param name="name">Tên câu lạc bộ.</param>
    /// <param name="description">Mô tả câu lạc bộ.</param>
    /// <param name="presidentEmail">Email chủ nhiệm CLB nhận thông báo.</param>
    /// <returns>Thực thể <see cref="Club"/> vừa tạo.</returns>
    Club CreateClub(string name, string description, string presidentEmail);

    /// <summary>
    /// Tạo hồ sơ thành viên mới và thêm vào câu lạc bộ tương ứng.
    /// </summary>
    /// <param name="clubId">Mã câu lạc bộ.</param>
    /// <param name="name">Họ và tên sinh viên.</param>
    /// <param name="email">Email sinh viên.</param>
    /// <param name="studentCode">Mã số sinh viên.</param>
    /// <returns>Thực thể <see cref="Member"/> vừa thêm.</returns>
    Member AddMember(Guid clubId, string name, string email, string studentCode);

    /// <summary>
    /// Lấy danh sách tất cả câu lạc bộ.
    /// </summary>
    IReadOnlyList<Club> GetAllClubs();
}
