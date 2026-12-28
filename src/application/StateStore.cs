namespace Application;

/// <summary>Loading returns null when nothing was saved yet.</summary>
public interface StateStore
{
    string FolderPath { get; }

    string? LoadStyleName();

    string? LoadPanelLayout();

    void CheckWritable();

    void SaveStyleName(string file);

    void SavePanelLayout(string layout);
}
