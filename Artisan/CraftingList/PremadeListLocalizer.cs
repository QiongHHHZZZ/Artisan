using System;
using System.Collections.Generic;

namespace Artisan.CraftingLists;

/// <summary>
/// Translates the generated names of the built-in (premade) crafting lists into Chinese.
/// Upstream builds those names from English literals, so without this the Chinese build would
/// show "Studium Deliveries — Carpenter" style names. Only the non-Chinese parts are replaced;
/// job names come from the game data and are already in the client's language.
/// </summary>
internal static class PremadeListLocalizer
{
    private const string Separator = " — ";

    private static bool IsChinese =>
        ListsStrings.Culture is { } culture && culture.Name.StartsWith("zh", StringComparison.OrdinalIgnoreCase);

    private static readonly Dictionary<string, string> Titles = new(StringComparer.Ordinal)
    {
        ["Studium Deliveries"] = "魔法大学交付",
        ["Crystarium Deliveries"] = "水晶都工匠交付",
        ["Wachu Deliveries"] = "图拉尔工匠交付",
        ["Relic Tool"] = "生产职业遗物工具",
        ["Relic Weapon"] = "生产职业遗物武器",
    };

    private static readonly Dictionary<string, string> Steps = new(StringComparer.Ordinal)
    {
        ["Skysteel +1"] = "天钢 +1",
        ["Dragonsung"] = "龙诗",
        ["Augmented Dragonsung"] = "改良型龙诗",
        ["Skysung"] = "天歌",
        ["Skybuilders'"] = "天穹",
        ["Augmented"] = "改良型",
        ["Crystalline"] = "结晶",
        ["Chora-Zoi's"] = "乔拉佐伊的",
        ["Brilliant"] = "辉煌",
        ["Vrandtic"] = "弗兰提克",
        ["Lodestar"] = "北极星",
    };

    private static readonly Dictionary<string, string> Jobs = new(StringComparer.Ordinal)
    {
        ["Carpenter"] = "刻木匠",
        ["Blacksmith"] = "锻铁匠",
        ["Armorer"] = "铸甲匠",
        ["Goldsmith"] = "雕金匠",
        ["Leatherworker"] = "制革匠",
        ["Weaver"] = "裁衣匠",
        ["Alchemist"] = "炼金术士",
        ["Culinarian"] = "烹调师",
    };

    /// <summary>
    /// Localizes a premade list name of the form "Title — Job" or "Title — Step — Job".
    /// Anything unrecognised, and every name when the UI is not Chinese, is left as-is.
    /// </summary>
    internal static string Localize(string? name)
    {
        if (string.IsNullOrEmpty(name))
            return name ?? string.Empty;

        var parts = name.Split(Separator, StringSplitOptions.None);
        if (parts.Length is < 2 or > 3)
            return name;

        // Translate back to the English source name first, so switching the UI language
        // converts already-localized names instead of leaving them in the old language.
        for (var i = 0; i < parts.Length; i++)
            parts[i] = ToEnglish(parts[i]);

        if (!IsChinese)
            return string.Join(Separator, parts);

        if (Titles.TryGetValue(parts[0], out var title))
            parts[0] = title;

        if (parts.Length == 3 && Steps.TryGetValue(parts[1], out var step))
            parts[1] = step;

        var jobIndex = parts.Length - 1;
        if (Jobs.TryGetValue(parts[jobIndex], out var job))
            parts[jobIndex] = job;

        return string.Join(Separator, parts);
    }

    private static string ToEnglish(string part)
    {
        foreach (var map in new[] { Titles, Steps, Jobs })
        {
            foreach (var (english, chinese) in map)
            {
                if (string.Equals(part, chinese, StringComparison.Ordinal))
                    return english;
            }
        }

        return part;
    }
}
