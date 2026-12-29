namespace EduHub.Ch01.Domain;

/// <summary>
/// Các hằng số biểu diễn hình thức điểm danh hợp lệ tại sự kiện.
/// </summary>
public static class CheckInMethod
{
    /// <summary>
    /// Quét mã QR.
    /// </summary>
    public const string QrCode = "QR";

    /// <summary>
    /// Điểm danh thủ công bởi ban tổ chức.
    /// </summary>
    public const string Manual = "Manual";

    /// <summary>
    /// Quẹt hoặc kiểm tra thẻ sinh viên.
    /// </summary>
    public const string StudentCard = "StudentCard";

    /// <summary>
    /// Danh sách các hình thức điểm danh được hỗ trợ.
    /// </summary>
    public static IReadOnlyCollection<string> AllowedMethods { get; } =
        [QrCode, Manual, StudentCard];

    /// <summary>
    /// Kiểm tra chuỗi hình thức điểm danh có hợp lệ hay không.
    /// </summary>
    /// <param name="method">Hình thức điểm danh cần kiểm tra.</param>
    /// <returns><c>true</c> nếu thuộc danh sách hỗ trợ; ngược lại <c>false</c>.</returns>
    public static bool IsValid(string? method)
        => !string.IsNullOrWhiteSpace(method) &&
           AllowedMethods.Contains(method.Trim(), StringComparer.OrdinalIgnoreCase);
}

/// <summary>
/// Đại diện cho bản ghi điểm danh (Check-in) của một phiếu đăng ký tại sự kiện.
/// </summary>
public sealed class CheckIn
{
    /// <summary>
    /// Mã định danh duy nhất của lượt check-in.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Mã phiếu đăng ký tương ứng (Khóa ngoại tới <see cref="Registration"/>).
    /// </summary>
    public Guid RegistrationId { get; private set; }

    /// <summary>
    /// Thời điểm sinh viên thực hiện check-in.
    /// </summary>
    public DateTime CheckedInAt { get; private set; }

    /// <summary>
    /// Hình thức check-in (sử dụng hằng số trong <see cref="CheckInMethod"/>).
    /// </summary>
    public string Method { get; private set; }

    private CheckIn(Guid id, Guid registrationId, DateTime checkedInAt, string method)
    {
        Id = id;
        RegistrationId = registrationId;
        CheckedInAt = checkedInAt;
        Method = method;
    }

    /// <summary>
    /// Tạo bản ghi điểm danh mới với kiểm tra dữ liệu đầu vào.
    /// </summary>
    /// <param name="registrationId">Mã phiếu đăng ký (không được rỗng).</param>
    /// <param name="method">Hình thức check-in hợp lệ trong <see cref="CheckInMethod"/>.</param>
    /// <param name="checkedInAt">Thời gian check-in; mặc định là thời điểm hiện tại.</param>
    /// <returns>Một thực thể <see cref="CheckIn"/> hợp lệ.</returns>
    /// <exception cref="ArgumentException">Ném ra khi <paramref name="registrationId"/> rỗng hoặc <paramref name="method"/> không hợp lệ.</exception>
    public static CheckIn Create(Guid registrationId, string method, DateTime? checkedInAt = null)
    {
        if (registrationId == Guid.Empty)
        {
            throw new ArgumentException("RegistrationId không được là Guid rỗng.", nameof(registrationId));
        }

        if (!CheckInMethod.IsValid(method))
        {
            string supported = string.Join(", ", CheckInMethod.AllowedMethods);
            throw new ArgumentException(
                $"Hình thức check-in '{method}' không hợp lệ. Chỉ chấp nhận: {supported}.",
                nameof(method));
        }

        string canonicalMethod = CheckInMethod.AllowedMethods
            .First(m => string.Equals(m, method.Trim(), StringComparison.OrdinalIgnoreCase));

        return new CheckIn(
            Guid.NewGuid(),
            registrationId,
            checkedInAt ?? DateTime.Now,
            canonicalMethod);
    }

    /// <summary>
    /// Trả về chuỗi tóm tắt thông tin điểm danh.
    /// </summary>
    /// <returns>Chuỗi mô tả mã check-in, mã phiếu đăng ký, hình thức và thời gian.</returns>
    public string Summary()
        => $"CheckIn #{Id.ToString()[..8]} | Phiếu: {RegistrationId.ToString()[..8]} | Hình thức: {Method} | Lúc: {CheckedInAt:dd/MM/yyyy HH:mm:ss}";

    /// <summary>
    /// Trả về chuỗi mô tả bản ghi check-in.
    /// </summary>
    public override string ToString() => Summary();
}
