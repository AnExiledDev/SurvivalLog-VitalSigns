using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace VitalSigns.Core;

/// <summary>
/// The words of the Mod Manager's pickers for this mod's lists. The pickers take every line in both languages and show
/// the one the Mods screen is set to; a translation in use takes the place of both.
/// </summary>
public static class PickerTexts
{
    /// <summary>A stat and what one use does to it: "Satiety +20". {0} is the stat, {1} the change.</summary>
    public static readonly Phrase StatChange = new("{0} {1}", "{0} {1}");

    /// <summary>Between the stat changes of one use.</summary>
    public static readonly Phrase ChangeComma = new(", ", "，");

    public static readonly Phrase HaveCount = new("You have {0}", "你有 {0} 个");
    public static readonly Counted HaveKinds = new(new("You have {0} kind", "你有 {0} 种"), new("You have {0} kinds", "你有 {0} 种"));

    /// <summary>Furniture the player has at home.</summary>
    public static readonly Phrase AtHome = new("In your house", "家里有");

    public static readonly Phrase Days = new("{0} d", "{0}天");
    public static readonly Phrase Hours = new("{0} h", "{0}小时");
    public static readonly Phrase Minutes = new("{0} min", "{0}分钟");

    /// <summary>The group the "Any ..." entries sit in.</summary>
    public static readonly Phrase AnyGroup = new("Any of a kind", "任意一类");

    /// <summary>An entry that stands for every item of a kind: {0} is the kind.</summary>
    public static readonly Phrase AnyOf = new("Any {0}", "任意{0}");

    public static readonly Phrase Dishes = new("Cooked Dish", "料理");

    /// <summary>The kinds the game sorts buffs under, by its BuffDisplayType; the names are ours, as on the Timers settings.</summary>
    public static readonly Phrase[] BuffKinds =
    {
        new("Calming", "平静"), new("Food and sickness", "饮食与疾病"), new("Mood", "心态"), new("Energy and sleep", "精力与睡眠"),
        new("Exercise and weather", "运动与天气"), new("Health and injury", "健康与伤病"), new("Exploration", "探索"),
    };

    public static readonly Phrase Talents = new("Talents", "天赋");
    public static readonly Phrase OtherKind = new("Other", "其他");

    /// <summary>What a bed does: {0} is the stat change.</summary>
    public static readonly Phrase Sleep = new("Sleep: {0}.", "睡觉：{0}。");

    public static readonly Phrase Nap = new("Nap: {0}.", "小睡：{0}。");

    /// <summary>What an "Any ..." entry does in each list.</summary>
    public static readonly Phrase AnyLife = new("Every one of this kind you have, the most Life first.", "你拥有的这一类物品，恢复生命多的先用。");

    public static readonly Phrase AnyMorale = new("The one of this kind you have that gives the most Morale.", "你拥有的这一类物品中提升心态最多的一个。");
    public static readonly Phrase AnySkip = new("A click never eats anything of this kind.", "点击时不吃这一类的任何食物。");

    public static readonly Phrase FurnitureGroup = new("Furniture actions", "家具行动");
    public static readonly Phrase AtHomeGroup = new("At home", "家里的");
    public static readonly Phrase BuiltGroup = new("Can be built", "可以建造");
    public static readonly Phrase ElsewhereGroup = new("Elsewhere", "其他地方");

    /// <summary>A furniture action's stat change and the furniture that offers it: {0} is the change, {1} the furniture.</summary>
    public static readonly Phrase AtFurniture = new("{0}, at the {1}", "{0}，在「{1}」");

    /// <summary>A bed that shares its name with another: {0} is the name, {1} its id.</summary>
    public static readonly Phrase BedTwin = new("{0} (#{1})", "{0}（#{1}）");

    /// <summary>A timed buff's note: {0} is how long it lasts, {1} what the game says it does.</summary>
    public static readonly Phrase Lasts = new("Lasts {0}. {1}", "持续 {0}。{1}");

    /// <summary>What a blank list does, shown in place of an empty list, by "section.key".</summary>
    public static readonly IReadOnlyDictionary<string, Phrase> Blank = new Dictionary<string, Phrase>
    {
        ["Actions.LifeItems"] = new("Empty: a click uses any item that restores Life, smallest first, from what you have.", "留空：点击时从你身边的物品里使用任何恢复生命的物品，先用小的。"),
        ["Actions.FoodSkip"] = new("Empty: a click may eat any food.", "留空：点击时什么食物都可以吃。"),
        ["Actions.BedModes"] = new("Empty: every bed is on Auto.", "留空：所有的床都是 Auto。"),
        ["Actions.MoraleRoutine"] = new("Empty: no routine yet. With MoraleMode on Routine, a click does these in order.", "留空：还没有日常安排。MoraleMode 为 Routine 时，点击会按顺序做这些。"),
        ["Hud.FavouriteBuffs"] = new("Empty: no pinned buffs. Shift-click a buff on the HUD to pin it.", "留空：没有固定的状态。在界面上按住 Shift 点击状态即可固定。"),
        ["Timers.Buffs"] = new("Empty: every buff follows its category and global multipliers.", "留空：所有状态都按类别倍数和全局倍数。"),
    };

    /// <summary>The line in both languages.</summary>
    public static (string En, string Zh) Both(Phrase phrase) => (phrase.Pick(false), phrase.Pick(true));

    /// <summary>The line in both languages, each filled with the values in its own language.</summary>
    public static (string En, string Zh) Both(Phrase phrase, (string En, string Zh) first) => (phrase.Say(false, first.En), phrase.Say(true, first.Zh));

    public static (string En, string Zh) Both(Phrase phrase, (string En, string Zh) first, (string En, string Zh) second) =>
        (phrase.Say(false, first.En, second.En), phrase.Say(true, first.Zh, second.Zh));
}
