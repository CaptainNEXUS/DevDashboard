using System.Text.Json;

namespace Application;

public interface StyleSource
{
    string FolderPath { get; }

    /// <summary>The names of the style files, in alphabetical order; none when there is no folder.</summary>
    IReadOnlyList<string> ListFiles();

    JsonElement ReadDocument(string file);
}
