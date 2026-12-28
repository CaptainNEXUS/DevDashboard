namespace Application;

/// <summary>Which style is in use: the saved one or the default at startup, then the chosen one.</summary>
public sealed class StyleSelection(
    StyleSource source,
    SavedState savedState,
    MessageBoard board,
    IReadOnlyList<string> colorNames)
{
    private const string DefaultFile = "dark.json";

    public IReadOnlyList<string> Files { get; private set; } = [];

    public string? CurrentFile { get; private set; }

    /// <summary>Returns null when ImGui's dark style stays in place.</summary>
    public StyleSettings? Start()
    {
        string? savedFile = savedState.LoadStyleName();
        Files = ListFiles();
        bool isSavedFileFound = savedFile is not null && Files.Contains(savedFile);
        if (savedFile is not null && !isSavedFileFound)
        {
            board.AddNotice(MessageTexts.SavedStyleNotFound(savedFile));
        }

        if (Files.Count == 0)
        {
            board.AddNotice(MessageTexts.NoStyles(source.FolderPath));
            return null;
        }

        return Load(isSavedFileFound ? savedFile! : DefaultFile);
    }

    /// <summary>Returns null when the style cannot be read, so the previous one stays.</summary>
    public StyleSettings? Select(string file)
    {
        StyleSettings? settings = Load(file);
        if (settings is not null)
        {
            savedState.SaveStyleName(file);
        }

        return settings;
    }

    private IReadOnlyList<string> ListFiles()
    {
        try
        {
            return source.ListFiles();
        }
        catch (Exception failure) when (ReadFailure.IsExpected(failure))
        {
            return [];
        }
    }

    private StyleSettings? Load(string file)
    {
        try
        {
            (StyleSettings settings, IReadOnlyList<string> messages) =
                StyleParser.Parse(source.ReadDocument(file), file, colorNames);
            board.ReplaceStyleMessages(messages);
            CurrentFile = file;
            return settings;
        }
        catch (Exception failure) when (ReadFailure.IsExpected(failure))
        {
            bool hasPreviousStyle = CurrentFile is not null;
            board.ReplaceStyleMessages([MessageTexts.UnreadableStyle(file, failure.Message, hasPreviousStyle)]);
            return null;
        }
    }
}
