using ExiledToolkit.Kit;
using VitalSigns.Core.Acts;

namespace VitalSigns.Core;

/// <summary>A warning as the toast shows it.</summary>
public readonly record struct AlertNotice(string Title, string Body, bool IsSevere, string Key);

/// <summary>The words of each warning, with the stats named as the HUD names them. {0} is the reading, such as "18/100".</summary>
public static class AlertTexts
{
    public const string Source = "Vital Signs";

    public static readonly Phrase WeakenedTitle = new("Fitness below 30", "健康低于30");
    public static readonly Phrase WeakenedBody = new("Fitness {0}: you are Weakened.", "健康 {0}，你已陷入「亚健康」。");
    public static readonly Phrase NearTitle = new("Fitness close to Weakened", "健康接近「亚健康」");
    public static readonly Phrase NearBody = new("Fitness {0}. Below 30 you become Weakened.", "健康 {0}，低于30会陷入「亚健康」。");

    /// <summary>{0} is the stat's name.</summary>
    public static readonly Phrase LowTitle = new("{0} is low", "「{0}」偏低");

    /// <summary>{0} is the stat's name, {1} the reading.</summary>
    public static readonly Phrase LowBody = new("{0} is down to {1}.", "「{0}」只剩 {1}。");

    public static AlertNotice Of(Alert alert, bool isChinese)
    {
        // One key per stat: a new warning for the same stat takes the place of the one still on screen.
        var key = "vitalsigns.alert." + alert.Stat;
        var numbers = alert.Value + "/" + alert.Max;

        return alert.Level switch
        {
            AlertLevel.Weakened => new AlertNotice(WeakenedTitle.Pick(isChinese), WeakenedBody.Say(isChinese, numbers), true, key),
            AlertLevel.NearWeakened => new AlertNotice(NearTitle.Pick(isChinese), NearBody.Say(isChinese, numbers), false, key),
            _ => Low(ActTexts.StatName((int)alert.Stat, isChinese), numbers, isChinese, key),
        };
    }

    private static AlertNotice Low(string stat, string numbers, bool isChinese, string key) =>
        new(LowTitle.Say(isChinese, stat), LowBody.Say(isChinese, stat, numbers), false, key);
}
