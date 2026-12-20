using ExiledToolkit.Kit;
using ExiledToolkit.Web;
using VitalSigns.Core.Acts;

namespace VitalSigns.Core;

/// <summary>
/// The words vitalsigns.js shows, read there by name with word() and fill(). {0}, {1} ... are filled in on the page.
/// </summary>
public static class PageTexts
{
    public static readonly (string Name, Phrase Phrase)[] Lines =
    {
        ("stat0", ActTexts.Stats[0]), ("stat1", ActTexts.Stats[1]), ("stat2", ActTexts.Stats[2]), ("stat3", ActTexts.Stats[3]),

        // The stat tooltip. A change is a signed percent, such as "+50%".
        ("value", new("Value {0} / {1}", "数值 {0} / {1}")),
        ("gain", new("Gains {0}", "增加 {0}")),
        ("loss", new("Losses {0}", "减少 {0}")),
        ("naturalGain", new("Natural recovery {0}", "自然恢复 {0}")),
        ("naturalLoss", new("Natural drain {0}", "自然消耗 {0}")),
        ("food", new("{0} {1}", "{0} {1}")),
        ("coming", new("{0}: {1} over {2}", "「{0}」：{2}内 {1}")),
        ("wellFed", new("You get {0} at {1} or more and lose it below {2}.", "饱腹达到{1}获得「{0}」，低于{2}失去。")),

        // What a buff does to a stat: {0} is the stat or the food.
        ("everyHour", new("{0} each hour", "{0}每小时")),
        ("everyHours", new("{0} every {1}h", "{0}每{1}小时")),
        ("start", new("{0} when it starts", "开始时{0}")),
        ("end", new("{0} when it ends", "结束时{0}")),
        ("max", new("Max {0}", "{0}上限")),
        ("gainFx", new("{0} gain", "{0}增加")),
        ("lossFx", new("{0} loss", "{0}减少")),
        ("other", new("Other", "其他")),
        ("speed", new("Move speed", "移动速度")),
        ("satietyFood", new("{0} Satiety", "{0}饱腹")),
        ("moraleFood", new("{0} Morale", "{0}心态")),
        ("layers", new("Layers", "层数")),
        ("suppressed", new("Suppressed by {0}", "已被「{0}」压制")),
        ("suppressor", new("Analgesia", "镇痛")),
        ("cureWith", new("Cure with", "治愈")),
        ("suppressWith", new("Suppress with", "压制")),

        // Game time, at most two parts: "1d 4h".
        ("days", new("{0}d", "{0}天")),
        ("hours", new("{0}h", "{0}小时")),
        ("minutes", new("{0}m", "{0}分")),

        // The weight tooltip.
        ("carrying", new("Carrying", "负重")),
        ("load", new("{0} / {1} kg", "{0} / {1} 千克")),
        ("room", new("Room before {0}", "距离「{0}」还有")),
        ("over", new("{0} kg over", "超出 {0} 千克")),
        ("heaviest", new("Heaviest items", "最重的物品")),
        ("heavy", new("{0} x{1}", "{0} x{1}")),
        ("kg", new("{0} kg", "{0} 千克")),

        // The Fitness bar.
        ("fitness", new("Fitness", "健康")),
        ("fitAbout", new("High Fitness lowers your chance of getting sick. Below 30 you become Weakened. Staying Hungry or Fatigued for too long lowers it. Food that gives Fitness raises it.", "良好的健康可以降低生病的概率。低于30会陷入「亚健康」。长期「饥饿」或「疲劳」会降低健康。食用带有健康加成的食物可以提高健康。")),
        ("weakened", new("Below 30, so you are Weakened.", "低于30，你处于「亚健康」状态。")),
        ("nearWeakened", new("Close to Weakened: lose {0} more and it drops below 30.", "接近「亚健康」：再降低 {0} 点就会低于30。")),
        ("aboveWeakened", new("{0} above 30, where Weakened starts.", "比「亚健康」的界线30高 {0} 点。")),
        ("otherFitnessBar", new("An old Fitness Bar mod is also installed, so you see two Fitness bars. Remove FitnessBar.dll from BepInEx/plugins, or update it to 0.1.2 or newer.", "同时安装了旧版 Fitness Bar 模组，所以会显示两个健康条。请从 BepInEx/plugins 中删除 FitnessBar.dll，或将其更新到 0.1.2 或更高版本。")),

        // Clicks.
        ("afterQueue", new("After the queue {0} / {1}", "队列完成后 {0} / {1}")),
        ("click", new("Click: {0}", "点击：{0}")),
        ("clickCure", new("Click to queue a cure", "点击加入治疗")),
        ("pin", new("Shift+click to pin", "Shift+点击置顶")),
        ("unpin", new("Shift+click to unpin", "Shift+点击取消置顶")),

        // Moving the bars.
        ("editTitle", new("Move the bars", "调整属性条")),
        ("editHelp", new("Drag a bar to move it, scroll on it to resize it. Hold Shift to move or resize all of them together.", "拖动属性条可移动，在上面滚动滚轮可缩放。按住 Shift 可一起移动或缩放全部属性条。")),
        ("tray", new("Buffs: {0}", "状态位置：{0}")),
        ("tray0", new("Left", "左侧")),
        ("tray1", new("Right", "右侧")),
        ("tray2", new("Above", "上方")),
        ("tray3", new("Below", "下方")),
        ("collapse", new("Collapse buffs", "收起状态")),
        ("reset", new("Reset", "重置")),
        ("cancel", new("Cancel", "取消")),
        ("save", new("Save", "保存")),
    };

    /// <summary>The words as vitalsigns.js reads them. They go inside the call that finds the frame, so <c>w</c> is the CoreUI1 window.</summary>
    public static readonly PageWords Words = new("w.__slvitalsWords", Lines);
}
