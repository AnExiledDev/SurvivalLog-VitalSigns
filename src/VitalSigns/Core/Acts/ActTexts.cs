using System.Collections.Generic;
using ExiledToolkit.Kit;

namespace VitalSigns.Core.Acts;

/// <summary>Why a bar's click has nothing to queue, or Planned when it has.</summary>
public enum ActWhy
{
    Planned,
    Off,
    Scanning,
    NoPlayer,
    Full,
    AtGoal,
    NoFood,
    TooBig,
    NoMorale,
    RoutineEmpty,
    RoutineNotReady,
    NoBed,
    BedNotReady,
    NoLifeItems,
    QueueBusy,
}

/// <summary>
/// The words a bar's hover box and the toasts use for what a click does. The HUD puts "Click: " in front of a tip;
/// the toasts use the tip as their body. Names come from the game in its own language.
/// </summary>
public static class ActTexts
{
    public const string Source = "Vital Signs";

    /// <summary>The four stats, in the order the game's bars show them.</summary>
    public static readonly Phrase[] Stats = { new("Satiety", "饱腹"), new("Morale", "心态"), new("Stamina", "精力"), new("Life", "生命") };

    public static readonly Phrase Eat = new("eat {0}", "吃{0}");
    public static readonly Phrase Use = new("use {0}", "使用{0}");

    /// <summary>One step of a plan done more than once: {0} is the count, {1} the name.</summary>
    public static readonly Phrase Times = new("{0}x {1}", "{1} x{0}");

    /// <summary>A furniture action and the furniture it is done at: "Sleep (Wooden Bed)".</summary>
    public static readonly Phrase AtPlace = new("{0} ({1})", "{0} ({1})");

    /// <summary>Why a click does nothing. {0} is the stat's name.</summary>
    public static readonly IReadOnlyDictionary<ActWhy, Phrase> Reasons = new Dictionary<ActWhy, Phrase>
    {
        [ActWhy.Off] = new("turned off in the Vital Signs Actions settings", "已在 Vital Signs 的 Actions 设置中关闭"),
        [ActWhy.Scanning] = new("checking what you have at home...", "正在查看家中物品..."),
        [ActWhy.NoPlayer] = new("nothing can be done right now", "现在无法行动"),
        [ActWhy.Full] = new("{0} is full", "「{0}」已满"),
        [ActWhy.AtGoal] = new("already at your goal", "已达到目标"),
        [ActWhy.NoFood] = new("no food at hand", "身边没有可吃的食物"),
        [ActWhy.TooBig] = new("all the food at hand would go past the maximum", "现有食物都会超出上限"),
        [ActWhy.NoMorale] = new("nothing at hand raises Morale now", "现在没有能提升心态的行动"),
        [ActWhy.RoutineEmpty] = new("set up a routine in the Vital Signs MoraleRoutine setting first", "请先在 Vital Signs 的 MoraleRoutine 设置中安排日常"),
        [ActWhy.RoutineNotReady] = new("nothing in your routine can be done now", "日常安排中的行动现在都不可用"),
        [ActWhy.NoBed] = new("no bed at home to use", "家中没有可用的床"),
        [ActWhy.BedNotReady] = new("no bed can be used right now", "现在没有床可以使用"),
        [ActWhy.NoLifeItems] = new("none of your Life items are at hand", "身边没有选定的恢复生命物品"),
        [ActWhy.QueueBusy] = new("the current action cannot be interrupted", "当前行动无法打断"),
    };

    public static readonly Phrase CureWith = new("use {0} to cure {1}", "使用{0}治疗「{1}」");
    public static readonly Phrase NoCureFor = new("nothing at hand cures {0}", "身边没有能治疗「{0}」的物品");
    public static readonly Phrase Queued = new("Queued", "已加入行动队列");
    public static readonly Phrase NoCureTitle = new("No cure queued", "无法治疗");
    public static readonly Phrase NothingFor = new("Nothing to do for {0}", "「{0}」无事可做");
    public static readonly Phrase NotTaken = new("the game did not take the action", "游戏没有接受这个行动");
    public static readonly Phrase NotHome = new("not at home", "不在家中");
    public static readonly Phrase NoneHome = new("none at home", "家中没有");

    /// <summary>What a click on the bar does now, or why it does nothing.</summary>
    public static string Tip(int stat, ActWhy why, IReadOnlyList<PlanStep> steps, bool isChinese) =>
        why == ActWhy.Planned ? Planned(stat, steps, isChinese) : Reason(stat, why, isChinese);

    public static string Planned(int stat, IReadOnlyList<PlanStep> steps, bool isChinese)
    {
        var list = List(steps, isChinese);

        return stat switch
        {
            0 => Eat.Say(isChinese, list),
            3 => Use.Say(isChinese, list),
            _ => list,
        };
    }

    public static string Reason(int stat, ActWhy why, bool isChinese) =>
        Reasons.TryGetValue(why, out var reason) ? reason.Say(isChinese, StatName(stat, isChinese)) : "";

    /// <summary>"2x Rice, Bread" or "米饭 x2、面包"; a furniture action has its furniture after it: "Sleep (Wooden Bed)".</summary>
    public static string List(IReadOnlyList<PlanStep> steps, bool isChinese)
    {
        var names = new List<string>(steps.Count);

        foreach (var step in steps)
        {
            var option = step.Option;
            var name = option.Place.Length > 0 ? AtPlace.Say(isChinese, option.Name, option.Place) : option.Name;

            names.Add(step.Count <= 1 ? name : Times.Say(isChinese, step.Count, name));
        }

        return JoinTexts.List(isChinese, names);
    }

    public static string Cure(string item, string buff, bool isChinese) => CureWith.Say(isChinese, item, buff);

    public static string NoCure(string buff, bool isChinese) => NoCureFor.Say(isChinese, buff);

    public static string QueuedTitle(bool isChinese) => Queued.Pick(isChinese);

    public static string NothingTitle(int stat, bool isChinese) => stat < 0 ? NoCureTitle.Pick(isChinese) : NothingFor.Say(isChinese, StatName(stat, isChinese));

    public static string Failed(bool isChinese) => NotTaken.Pick(isChinese);

    /// <summary>Why a furniture action can't be done while the player is out exploring.</summary>
    public static string Away(bool isChinese) => NotHome.Pick(isChinese);

    /// <summary>Why a furniture action or item the player chose is grayed out: the base has none.</summary>
    public static string Missing(bool isChinese) => NoneHome.Pick(isChinese);

    public static string StatName(int stat, bool isChinese) => stat >= 0 && stat < Stats.Length ? Stats[stat].Pick(isChinese) : "";

    /// <summary>The stat's English name, for the log.</summary>
    public static string StatEnglish(int stat) => stat >= 0 && stat < Stats.Length ? Stats[stat].En : "";
}
