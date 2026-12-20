using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExiledToolkit.Kit;
using VitalSigns.Core.Acts;

namespace VitalSigns.Core;

/// <summary>One entry a picker on the Mods screen offers: its id as the setting writes it, both names, how it shows, and what the player has of it.</summary>
public sealed record PickerEntry(string Id, string NameEn, string NameZh, string? Icon = null, string GroupEn = "", string GroupZh = "", string NoteEn = "", string NoteZh = "",
    string HaveEn = "", string HaveZh = "");

/// <summary>
/// The entries the Mod Manager's pickers read from ModManagerAnswers.Entries: one per line,
/// "id|English|Chinese|icon|group|group in Chinese|note|note in Chinese|have|have in Chinese". A "|" or line break inside a text is
/// swapped for a plain character, so one name can never split a line.
/// </summary>
public static class PickerLines
{
    public static string Of(IEnumerable<PickerEntry> entries) => string.Join("\n", entries.Select(Line));

    private static string Line(PickerEntry e) =>
        string.Join("|", new[] { e.Id, e.NameEn, e.NameZh, e.Icon ?? "", e.GroupEn, e.GroupZh, e.NoteEn, e.NoteZh, e.HaveEn, e.HaveZh }.Select(Clean));

    private static string Clean(string text) => text.Replace('|', '/').Replace('\r', ' ').Replace('\n', ' ').Trim();

    /// <summary>What one use does to the four stats, before the player's modifiers: "Satiety +20, Morale -5".</summary>
    public static (string En, string Zh) Delta(StatDelta delta)
    {
        var values = new[] { delta.Satiety, delta.Morale, delta.Stamina, delta.Life };
        var en = new List<string>();
        var zh = new List<string>();

        for (var i = 0; i < values.Length; i++)
        {
            if (Math.Abs(values[i]) < 0.05) continue;

            var number = (values[i] > 0 ? "+" : "") + values[i].ToString("0.#", CultureInfo.InvariantCulture);
            var (name, nameZh) = PickerTexts.Both(ActTexts.Stats[i]);

            en.Add(PickerTexts.StatChange.Say(false, name, number));
            zh.Add(PickerTexts.StatChange.Say(true, nameZh, number));
        }

        return (string.Join(PickerTexts.ChangeComma.Pick(false), en), string.Join(PickerTexts.ChangeComma.Pick(true), zh));
    }

    /// <summary>How many of an item the player has: "You have 3".</summary>
    public static (string En, string Zh) Have(int count) => (PickerTexts.HaveCount.Say(false, count), PickerTexts.HaveCount.Say(true, count));

    /// <summary>How many kinds of item of a group the player has: "You have 4 kinds".</summary>
    public static (string En, string Zh) HaveKinds(int kinds) => (PickerTexts.HaveKinds.Say(false, kinds), PickerTexts.HaveKinds.Say(true, kinds));

    /// <summary>Furniture the player has at home.</summary>
    public static (string En, string Zh) AtHome => PickerTexts.Both(PickerTexts.AtHome);

    /// <summary>A buff's base time in game time, at most two parts: "1 d 4 h", "30 m".</summary>
    public static (string En, string Zh) Duration(double seconds)
    {
        var s = (long)Math.Max(0, Math.Round(seconds));
        var parts = new List<(long Count, Phrase Unit)>
        {
            (s / 86400, PickerTexts.Days), (s % 86400 / 3600, PickerTexts.Hours), (s % 3600 / 60, PickerTexts.Minutes),
        };
        var shown = parts.Where(part => part.Count > 0).Take(2).ToList();

        if (shown.Count == 0) shown.Add((0, PickerTexts.Minutes));

        return (string.Join(" ", shown.Select(part => part.Unit.Say(false, part.Count))), string.Join(" ", shown.Select(part => part.Unit.Say(true, part.Count))));
    }
}
