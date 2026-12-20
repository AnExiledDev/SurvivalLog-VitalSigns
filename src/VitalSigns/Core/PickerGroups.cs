using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ExiledToolkit.Kit;
using VitalSigns.Core.Acts;

namespace VitalSigns.Core;

/// <summary>
/// How the pickers file what they list: items under the backpack's own categories (Meds, Books, Household...), food under
/// the game's food kinds (Staple Food, Meat, Fruit...), so a list of two thousand dishes splits into shelves a player
/// knows. Meds come first, food last, then by the game's order.
/// </summary>
public static class PickerGroups
{
    public const int Food = 1;

    /// <summary>The shelf of cooked dishes: every item a cooking recipe makes, whatever kind of food it is. No category's number reaches it.</summary>
    public const int Dishes = 900;

    /// <summary>
    /// What an item's use counts for in the clicks and pickers: Satiety only from food. Fertilizer's use effect carries
    /// Satiety too, which is what it feeds a plant, so without this a click on Satiety could eat it.
    /// </summary>
    public static StatDelta ItemDelta(int category, StatDelta delta) => category == Food || delta.Satiety == 0 ? delta : delta with { Satiety = 0 };

    /// <summary>Where an item sorts: its category's number, or food's kind after every other category.</summary>
    public static int Rank(int category, int subCategory) => category != Food ? category : 1000 + (subCategory > 0 ? subCategory : 999);

    /// <summary>
    /// A buff's shelf: the kind the game sorts it under (its BuffDisplayType; the names are ours, as on the Timers
    /// settings), or Talents for the few hundred a talent gives, which would otherwise bury Exploration.
    /// </summary>
    public static (int Rank, string En, string Zh) Buff(int displayType, bool isTalent)
    {
        var kinds = PickerTexts.BuffKinds;

        if (isTalent) return Shelf(kinds.Length + 1, PickerTexts.Talents);

        return displayType >= 0 && displayType < kinds.Length ? Shelf(displayType, kinds[displayType]) : Shelf(kinds.Length, PickerTexts.OtherKind);
    }

    private static (int Rank, string En, string Zh) Shelf(int rank, Phrase name)
    {
        var (en, zh) = PickerTexts.Both(name);

        return (rank, en, zh);
    }

    /// <summary>The game's text key for the shelf name: the food kind for food that has one, else the category.</summary>
    public static string NameKey(int category, int subCategory) =>
        category == Food && subCategory > 0
            ? "ConstantText_Text_ItemSubCategory" + subCategory.ToString(CultureInfo.InvariantCulture)
            : "ConstantText_Text_ItemType" + category.ToString(CultureInfo.InvariantCulture);
}

/// <summary>A kind of bed the game has: what it is called, whether it sleeps or naps, and whether a package makes it.</summary>
public sealed record BedKind(int ConfigId, double Sleep, double Nap, bool IsBuilt);

public static class BedChoices
{
    /// <summary>
    /// The beds worth a mode: those a package builds, those in the player's base now, and those already given a mode.
    /// The game has a dozen more, set in places a player only visits (a hospital bed, a tent, story beds); they stay out.
    /// Beds in the base come first.
    /// </summary>
    public static IReadOnlyList<BedKind> Pick(IEnumerable<BedKind> all, ISet<int> inBase, ISet<int> saved) =>
        all.Where(bed => (bed.Sleep > 0 || bed.Nap > 0) && (bed.IsBuilt || inBase.Contains(bed.ConfigId) || saved.Contains(bed.ConfigId)))
            .OrderBy(bed => inBase.Contains(bed.ConfigId) ? 0 : bed.IsBuilt ? 1 : 2)
            .ThenBy(bed => bed.ConfigId)
            .ToList();

    /// <summary>What a bed does: "Sleep: Stamina +60. Nap: Stamina +12."</summary>
    public static (string En, string Zh) Note(BedKind bed)
    {
        var sleep = bed.Sleep > 0 ? PickerTexts.Both(PickerTexts.Sleep, PickerLines.Delta(new StatDelta(0, 0, bed.Sleep, 0))) : ("", "");
        var nap = bed.Nap > 0 ? PickerTexts.Both(PickerTexts.Nap, PickerLines.Delta(new StatDelta(0, 0, bed.Nap, 0))) : ("", "");

        return (JoinTexts.Sentences(false, new[] { sleep.Item1, nap.Item1 }), JoinTexts.Sentences(true, new[] { sleep.Item2, nap.Item2 }));
    }
}
