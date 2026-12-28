using System.Text.Json;
using Application;

namespace Infrastructure;

public sealed class ApplicationFolder(string folderPath) : StateStore
{
    private const string PreferencesFile = "preferences.json";
    private const string PanelLayoutFile = "imgui.ini";
    private const string WriteCheckFile = "write-check";

    public string FolderPath => folderPath;

    public string? LoadStyleName() =>
        Load(PreferencesFile) is { } text
            ? JsonSerializer.Deserialize<Preferences>(text, JsonSerializerOptions.Web)?.Style
            : null;

    public string? LoadPanelLayout() => Load(PanelLayoutFile);

    public void CheckWritable()
    {
        Save(WriteCheckFile, string.Empty);
        File.Delete(Path.Combine(folderPath, WriteCheckFile));
    }

    public void SaveStyleName(string file) =>
        Save(PreferencesFile, JsonSerializer.Serialize(new Preferences(file), JsonSerializerOptions.Web));

    public void SavePanelLayout(string layout) => Save(PanelLayoutFile, layout);

    private string? Load(string file)
    {
        string path = Path.Combine(folderPath, file);
        return File.Exists(path) ? File.ReadAllText(path) : null;
    }

    // Written aside and moved, so a stopped application does not leave half a file.
    private void Save(string file, string content)
    {
        string path = Path.Combine(folderPath, file);
        string draftPath = path + ".tmp";
        File.WriteAllText(draftPath, content);
        File.Move(draftPath, path, overwrite: true);
    }

    private sealed record Preferences(string? Style);
}
