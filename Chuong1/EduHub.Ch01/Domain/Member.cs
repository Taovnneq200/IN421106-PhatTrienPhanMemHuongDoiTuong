namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho một thành viên sinh viên tham gia hệ thống EduHub.
/// </summary>
public sealed class Member
{
    private bool _isActive;

    /// <summary>
    /// Mã định danh duy nhất của thành viên.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Họ và tên đầy đủ của thành viên.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Địa chỉ email liên hệ của thành viên.
    /// </summary>
    public string Email { get; private set; }

    /// <summary>
    /// Mã số sinh viên (MSSV).
    /// </summary>
    public string StudentCode { get; private set; }

    /// <summary>
    /// Thời điểm thành viên gia nhập hệ thống.
    /// </summary>
    public DateTime JoinedAt { get; private set; }

    private Member(Guid id, string name, string email, string studentCode, DateTime joinedAt)
    {
        Id = id;
        Name = name;
        Email = email;
        StudentCode = studentCode;
        JoinedAt = joinedAt;
        _isActive = true;
    }

    /// <summary>
    /// Khởi tạo đối tượng <see cref="Member"/> mới với kiểm tra dữ liệu đầu vào.
    /// </summary>
    /// <param name="name">Họ và tên thành viên (không được rỗng).</param>
    /// <param name="email">Email hợp lệ có chứa ký tự '@'.</param>
    /// <param name="studentCode">Mã số sinh viên (không được rỗng).</param>
    /// <param name="joinedAt">Thời điểm tham gia; mặc định là thời gian hiện tại nếu bỏ qua.</param>
    /// <returns>Một thực thể <see cref="Member"/> hợp lệ.</returns>
    /// <exception cref="ArgumentException">Ném ra khi tên, email hoặc mã số sinh viên không hợp lệ.</exception>
    public static Member Create(string name, string email, string studentCode, DateTime? joinedAt = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tên thành viên không được để trống.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(email) || !IsValidEmailFormat(email))
        {
            throw new ArgumentException("Email không hợp lệ (phải chứa '@' và tên miền).", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(studentCode))
        {
            throw new ArgumentException("Mã số sinh viên không được để trống.", nameof(studentCode));
        }

        return new Member(
            Guid.NewGuid(),
            name.Trim(),
            email.Trim(),
            studentCode.Trim().ToUpperInvariant(),
            joinedAt ?? DateTime.Now);
    }

    /// <summary>
    /// Kiểm tra thành viên hiện có đang ở trạng thái hoạt động hay không.
    /// </summary>
    /// <returns><c>true</c> nếu thành viên đang hoạt động; ngược lại <c>false</c>.</returns>
    public bool IsActive() => _isActive;

    /// <summary>
    /// Kích hoạt lại trạng thái hoạt động của thành viên.
    /// </summary>
    public void Activate() => _isActive = true;

    /// <summary>
    /// Tạm ngưng trạng thái hoạt động của thành viên.
    /// </summary>
    public void Deactivate() => _isActive = false;

    /// <summary>
    /// Trả về chuỗi mô tả thông tin thành viên.
    /// </summary>
    public override string ToString()
        => $"{Name} ({StudentCode}) - {Email} [{(_isActive ? "Active" : "Inactive")}]";

    private static bool IsValidEmailFormat(string email)
    {
        string trimmed = email.Trim();
        int atIndex = trimmed.IndexOf('@');
        return atIndex > 0 && atIndex < trimmed.Length - 1 && !trimmed.Contains(' ');
    }
}
