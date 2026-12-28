using System.Text.Json;

namespace Application;

internal static class ReadFailure
{
    /// <summary>What a missing permission, a damaged file or an unexpected JSON shape throw.</summary>
    public static bool IsExpected(Exception failure) =>
        failure is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException;
}
