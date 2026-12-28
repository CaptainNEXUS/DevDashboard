namespace Application;

internal static class MessageTexts
{
    public static string UnreadableStyle(string file, string reason, bool hasPreviousStyle) =>
        $"Could not read the style \"{file}\": {reason}\n"
        + (hasPreviousStyle ? "The previous style is still in use." : "The default dark style is in use.");

    public static string MissingValues(string file, IReadOnlyList<string> names) =>
        $"The style \"{file}\" is missing {names.Count} values: {string.Join(", ", names)}.\n"
        + "The default dark style fills them in.";

    public static string UnknownColor(string file, string name) =>
        $"The style \"{file}\" has an unknown color, \"{name}\".\nIt was ignored.";

    public static string WrongValue(string file, string name) =>
        $"The style \"{file}\" has a wrong value for \"{name}\".\nThe default dark style fills it in.";

    public static string NoStyles(string path) =>
        $"No styles were found in \"{path}\".\nThe default dark style is in use.";

    public static string SavedStyleNotFound(string file) =>
        $"The saved style \"{file}\" was not found.\nThe application started with its default style.";

    public static string UnreadablePreferences(string reason) =>
        $"Could not read the saved preferences: {reason}\nThe default ones are in use.";

    public static string NotWritable(string path, string reason) =>
        $"Could not write to \"{path}\": {reason}\nThe style and the panel positions will not be saved.";
}
