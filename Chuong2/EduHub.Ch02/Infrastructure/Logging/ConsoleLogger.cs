using EduHub.Ch02.Abstractions;

namespace EduHub.Ch02.Infrastructure.Logging;

/// <summary>
/// Cài đặt <see cref="IAppLogger"/> xuất log ra màn hình Console.
/// </summary>
public sealed class ConsoleLogger : IAppLogger
{
    /// <inheritdoc />
    public void Info(string message) => Console.WriteLine($"  [INFO] {message}");

    /// <inheritdoc />
    public void Warn(string message) => Console.WriteLine($"  [WARN] {message}");

    /// <inheritdoc />
    public void Error(string message) => Console.WriteLine($"  [ERROR] {message}");
}
