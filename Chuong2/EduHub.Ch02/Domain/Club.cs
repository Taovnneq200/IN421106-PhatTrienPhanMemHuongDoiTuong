namespace EduHub.Ch02.Domain;

/// <summary>
/// Đại diện cho một Câu lạc bộ sinh viên trong hệ thống EduHub.
/// </summary>
public sealed class Club
{
    /// <summary>
    /// Số lượng thành viên tối đa mặc định của một câu lạc bộ.
    /// </summary>
    public const int MaxMembers = 50;

    /// <summary>
    /// Độ dài tối đa cho phép của tên câu lạc bộ.
    /// </summary>
    public const int MaxNameLength = 100;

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
    /// Mô tả mục tiêu và hoạt động của câu lạc bộ.
    /// </summary>
    public string Description { get; private set; }

    /// <summary>
    /// Thời điểm câu lạc bộ được tạo.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Danh sách thành viên chỉ đọc của câu lạc bộ.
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
    /// <param name="name">Tên câu lạc bộ (không rỗng, tối đa <see cref="MaxNameLength"/> ký tự).</param>
    /// <param name="description">Mô tả câu lạc bộ (không rỗng).</param>
    /// <param name="createdAt">Ngày tạo; mặc định là thời điểm hiện tại.</param>
    /// <returns>Thực thể <see cref="Club"/> hợp lệ.</returns>
    /// <exception cref="ArgumentException">Ném ra khi tên rỗng, vượt quá giới hạn ký tự hoặc mô tả rỗng.</exception>
    public static Club Create(string name, string description, DateTime? createdAt = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Tên câu lạc bộ không được để trống.", nameof(name));
        }

        string trimmedName = name.Trim();
        if (trimmedName.Length > MaxNameLength)
        {
            throw new ArgumentException(
                $"Tên câu lạc bộ không được vượt quá {MaxNameLength} ký tự.",
                nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Mô tả câu lạc bộ không được để trống.", nameof(description));
        }

        return new Club(
            Guid.NewGuid(),
            trimmedName,
            description.Trim(),
            createdAt ?? DateTime.Now);
    }

    /// <summary>
    /// Kiểm tra câu lạc bộ còn chỗ tiếp nhận thêm thành viên hay không.
    /// </summary>
    /// <param name="currentMemberCount">Số thành viên hiện tại.</param>
    /// <returns><c>true</c> nếu nhỏ hơn <see cref="MaxMembers"/>; ngược lại <c>false</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Ném ra khi <paramref name="currentMemberCount"/> âm.</exception>
    public bool HasRoom(int currentMemberCount)
    {
        if (currentMemberCount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(currentMemberCount),
                currentMemberCount,
                "Số lượng thành viên không được âm.");
        }

        return currentMemberCount < MaxMembers;
    }

    /// <summary>
    /// Thêm một thành viên hợp lệ và đang hoạt động vào câu lạc bộ.
    /// </summary>
    /// <param name="member">Thành viên cần thêm.</param>
    /// <exception cref="ArgumentNullException">Ném ra khi <paramref name="member"/> là <c>null</c>.</exception>
    /// <exception cref="InvalidOperationException">Ném ra khi thành viên không hoạt động, bị trùng hoặc CLB đã đủ chỗ.</exception>
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (!member.IsActive())
        {
            throw new InvalidOperationException(
                $"Thành viên '{member.Name}' hiện không hoạt động nên không thể thêm vào CLB '{Name}'.");
        }

        if (!HasRoom(_members.Count))
        {
            throw new InvalidOperationException(
                $"CLB '{Name}' đã đạt giới hạn tối đa {MaxMembers} thành viên.");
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
    public int MemberCount() => _members.Count;

    /// <summary>
    /// Trả về chuỗi mô tả ngắn gọn về câu lạc bộ.
    /// </summary>
    public override string ToString()
        => $"{Name} — {Description} ({MemberCount()} thành viên)";
}
