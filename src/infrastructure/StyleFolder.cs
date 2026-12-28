using System.Text.Json;
using Application;

namespace Infrastructure;

public sealed class StyleFolder(string folderPath) : StyleSource
{
    public string FolderPath => folderPath;

    public IReadOnlyList<string> ListFiles() =>
        Directory.Exists(folderPath)
            ? [.. Directory.GetFiles(folderPath, "*.json").Select(path => Path.GetFileName(path)).Order(StringComparer.Ordinal)]
            : [];

    public JsonElement ReadDocument(string file) =>
        JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(Path.Combine(folderPath, file)));
}
