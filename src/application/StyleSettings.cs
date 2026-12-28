using System.Globalization;

namespace Application;

/// <summary>What a style file sets. Anything absent keeps the value of ImGui's dark style.</summary>
public sealed record StyleSettings(
    float? WindowRounding,
    float? FrameRounding,
    IReadOnlyDictionary<string, StyleColor> Colors);

public readonly record struct StyleColor(byte Red, byte Green, byte Blue, byte Alpha)
{
    /// <summary>Reads "#RRGGBB", which is opaque, or "#RRGGBBAA".</summary>
    public static bool TryParse(string text, out StyleColor color)
    {
        color = default;
        if (text.Length is not (7 or 9) || text[0] != '#'
            || !uint.TryParse(text.AsSpan(1), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out uint value))
        {
            return false;
        }

        uint rgba = text.Length == 7 ? (value << 8) | 0xFF : value;
        color = new StyleColor((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
        return true;
    }
}
