using System.Text.Json;

namespace Kitsune.Domain.Modules.Dictionary;

public static class JapaneseTextParser
{
    public static IReadOnlyList<string> ExtractOrderedUniqueKanjiCharacters(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var seen = new HashSet<char>();
        var ordered = new List<string>();

        foreach (var ch in text)
        {
            if (IsCjkUnifiedIdeograph(ch) && seen.Add(ch))
            {
                ordered.Add(ch.ToString());
            }
        }

        return ordered;
    }

    public static bool IsKanjiOnlyFolderItem(string? specificDataJson)
    {
        if (string.IsNullOrWhiteSpace(specificDataJson))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(specificDataJson);
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("_kitsuneItemType", out var itemTypeProp))
            {
                return string.Equals(
                    itemTypeProp.GetString(),
                    "kanji",
                    StringComparison.OrdinalIgnoreCase);
            }
        }
        catch (JsonException)
        {
            return false;
        }

        return false;
    }

    private static bool IsCjkUnifiedIdeograph(char ch) =>
        ch is >= '\u4E00' and <= '\u9FAF';
}
