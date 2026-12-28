namespace Application;

/// <summary>What is kept between runs. After one failed write nothing else is written, and it is said once.</summary>
public sealed class SavedState(StateStore store, MessageBoard board)
{
    private bool isWritable = true;

    public string? LoadStyleName() => Load(store.LoadStyleName);

    public string? LoadPanelLayout() => Load(store.LoadPanelLayout);

    public void CheckWritable() => Write(store.CheckWritable);

    public void SaveStyleName(string file) => Write(() => store.SaveStyleName(file));

    public void SavePanelLayout(string layout) => Write(() => store.SavePanelLayout(layout));

    private string? Load(Func<string?> load)
    {
        try
        {
            return load();
        }
        catch (Exception failure) when (ReadFailure.IsExpected(failure))
        {
            board.AddNotice(MessageTexts.UnreadablePreferences(failure.Message));
            return null;
        }
    }

    private void Write(Action write)
    {
        if (!isWritable)
        {
            return;
        }

        try
        {
            write();
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException)
        {
            isWritable = false;
            board.AddNotice(MessageTexts.NotWritable(store.FolderPath, failure.Message));
        }
    }
}
