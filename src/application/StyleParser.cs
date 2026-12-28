using System.Text.Json;

namespace Application;

/// <summary>Keeps every value of a style that can be used and says what is wrong with the rest.</summary>
internal sealed class StyleParser
{
    private const string ColorsKey = "colors";

    private readonly string file;
    private readonly List<string> missingNames = [];
    private readonly List<string> messages = [];

    private StyleParser(string file) => this.file = file;

    public static (StyleSettings Settings, IReadOnlyList<string> Messages) Parse(
        JsonElement root,
        string file,
        IReadOnlyList<string> colorNames)
    {
        StyleParser parser = new(file);
        StyleSettings settings = new(
            parser.ReadRounding(root, "windowRounding"),
            parser.ReadRounding(root, "frameRounding"),
            parser.ReadColors(root, colorNames));
        if (parser.missingNames.Count > 0)
        {
            parser.messages.Add(MessageTexts.MissingValues(file, parser.missingNames));
        }

        return (settings, parser.messages);
    }

    private float? ReadRounding(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out JsonElement element))
        {
            missingNames.Add(name);
            return null;
        }

        if (element.ValueKind == JsonValueKind.Number && element.TryGetSingle(out float rounding)
            && float.IsFinite(rounding) && rounding >= 0)
        {
            return rounding;
        }

        messages.Add(MessageTexts.WrongValue(file, name));
        return null;
    }

    private Dictionary<string, StyleColor> ReadColors(JsonElement root, IReadOnlyList<string> colorNames)
    {
        Dictionary<string, StyleColor> colors = [];
        if (!root.TryGetProperty(ColorsKey, out JsonElement section))
        {
            missingNames.AddRange(colorNames);
            return colors;
        }

        if (section.ValueKind != JsonValueKind.Object)
        {
            messages.Add(MessageTexts.WrongValue(file, ColorsKey));
            return colors;
        }

        IEnumerable<string> unknownNames = section.EnumerateObject().Select(property => property.Name).Except(colorNames);
        messages.AddRange(unknownNames.Select(name => MessageTexts.UnknownColor(file, name)));
        foreach (string name in colorNames)
        {
            if (!section.TryGetProperty(name, out JsonElement element))
            {
                missingNames.Add(name);
            }
            else if (element.ValueKind == JsonValueKind.String && StyleColor.TryParse(element.GetString()!, out StyleColor color))
            {
                colors[name] = color;
            }
            else
            {
                messages.Add(MessageTexts.WrongValue(file, name));
            }
        }

        return colors;
    }
}
