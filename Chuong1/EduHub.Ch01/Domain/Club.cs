namespace EduHub.Ch01.Domain;

/// <summary>
/// Đại diện cho một Câu lạc bộ sinh viên trong hệ thống EduHub.
/// </summary>
public sealed class Club
{
    private readonly List<Member> _members = [];

    /// <summary>
    /// Mã định danh duy nhất của câu lạc bộ.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Tên câu lạc bộ.
    /// </summary>
    public string Name { get; private set; }

    /// <summary>
    /// Mô tả ngắn gọn về mục tiêu và hoạt động của câu lạc bộ.
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// Thời điểm câu lạc bộ được thành lập trên hệ thống.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Danh sách thành viên thuộc câu lạc bộ (chỉ đọc để đảm bảo đóng gói).
    /// </summary>
    public IReadOnlyList<Member> Members => _members.AsReadOnly();

    private Club(Guid id, string name, string description, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Description = description;
        CreatedAt = createdAt;
    }

    /// <summary>
    /// Khởi tạo đối tượng <see cref="Club"/> mới với kiểm tra dữ liệu đầu vào.
    /// </summary>
    /// <param name="name">Tên câu lạc bộ (không được rỗng).</param>
    /// <param name="description">Mô tả câu lạc bộ (không được rỗng).</param>
    /// <param name="createdAt">Ngày tạo; mặc định là thời điểm hiện tại nếu bỏ qua.</param>
    /// <returns>Một thực thể <see cref="Club"/> hợp lệ.</returns>
    /// <exception cref="ArgumentException">Ném ra khi tên hoặc mô tả bị bỏ trống.</exception>
    public static Club Create(string name, string description, DateTime? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tên câu lạc bộ không được để trống.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Mô tả câu lạc bộ không được để trống.", nameof(description));
        }

        return new Club(
            Guid.NewGuid(),
            name.Trim(),
            description.Trim(),
            createdAt ?? DateTime.Now);
    }

    /// <summary>
    /// Thêm một thành viên đang hoạt động vào danh sách thành viên của câu lạc bộ.
    /// </summary>
    /// <param name="member">Thực thể thành viên cần thêm.</param>
    /// <exception cref="ArgumentNullException">Ném ra khi <paramref name="member"/> là <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Ném ra khi thành viên không hoạt động hoặc đã tồn tại trong CLB.</exception>
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (!member.IsActive())
        {
            throw new InvalidOperationException(
                $"Thành viên '{member.Name}' hiện không hoạt động nên không thể thêm vào CLB '{Name}'.");
        }

        bool isDuplicate = _members.Any(m =>
            m.Id == member.Id ||
            string.Equals(m.StudentCode, member.StudentCode, StringComparison.OrdinalIgnoreCase));

        if (isDuplicate)
        {
            throw new InvalidOperationException(
                $"Thành viên '{member.Name}' ({member.StudentCode}) đã thuộc CLB '{Name}'.");
        }

        _members.Add(member);
    }

    /// <summary>
    /// Trả về tổng số thành viên hiện tại trong câu lạc bộ.
    /// </summary>
    /// <returns>Số lượng thành viên.</returns>
    public int MemberCount() => _members.Count;

    /// <summary>
    /// Trả về chuỗi mô tả ngắn gọn về câu lạc bộ.
    /// </summary>
    public override string ToString()
        => $"{Name} — {Description} ({MemberCount()} thành viên)";
}
