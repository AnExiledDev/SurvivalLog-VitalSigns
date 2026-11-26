using System;
using System.Collections.Generic;
using ExiledToolkit.Game;
using GameCore.HotUpdate;
using GameCore.HotUpdate.Battle.Logic;
using HarmonyLib;
using Il2CppInterop.Runtime;
using VitalSigns.Timers.Core;

namespace VitalSigns.Timers.Adapters;

/// <summary>
/// Multiplies a buff's time where the game works it out. Every buff goes through BuffComponent.PlayBuff, which takes
/// either the config's time times the talents' ratio (TriggerBuffDuringFix) or a time its caller passed, then adds
/// the talents' flat bonus (TriggerBuffDuringAdd). Each of the three is multiplied, so the whole time is. Loading a save
/// replays every saved buff through PlayBuff with the time it had left, already multiplied, so nothing is touched while
/// LoadGame runs. Static because a Harmony patch has nowhere else to look.
/// </summary>
internal static class BuffHooks
{
    private const string HookFailing = "multiplying a buff's time, that buff kept its normal time";

    private static volatile MultiplierPlan _plan = MultiplierPlan.Unchanged;
    private static int _loadingDepth;
    private static PatchKit? _hooks;

    /// <summary>Every BuffComponent seen, held weakly so the game can still free them; the running buffs are found through these.</summary>
    private static readonly Dictionary<IntPtr, IntPtr> Seen = new();

    private static readonly List<IntPtr> Gone = new();
    private static readonly SweepPoint Sweep = new();

    public static MultiplierPlan Plan
    {
        get => _plan;
        set => _plan = value;
    }

    /// <summary>All or nothing: with only some hooks in, saved buffs could be multiplied again on every load.</summary>
    public static bool Apply(Harmony harmony, Action<string> log)
    {
        var hooks = _hooks = new PatchKit(harmony, log);

        try
        {
            var buffs = typeof(BuffComponent);
            var effects = typeof(BTEffectManager);
            var self = typeof(BuffHooks);

            hooks.PatchOrThrow(self, buffs, nameof(BuffComponent.LoadGame), prefix: nameof(BeforeLoad), finalizer: nameof(AfterLoad));
            hooks.PatchOrThrow(self, effects, nameof(BTEffectManager.TriggerBuffDuringFix), postfix: nameof(AfterRatio));
            hooks.PatchOrThrow(self, effects, nameof(BTEffectManager.TriggerBuffDuringAdd), postfix: nameof(AfterBonus));
            hooks.PatchOrThrow(self, buffs, nameof(BuffComponent.PlayBuff), prefix: nameof(BeforePlay));
            log("buff time hooks in");

            return true;
        }
        catch (Exception ex)
        {
            harmony.UnpatchSelf();
            log(HookFailure.Prefix + " buff times, every buff keeps its normal time: " + ex.Message);

            return false;
        }
    }

    /// <summary>The BuffComponents the game still has, as fresh wrappers. Ones it freed are dropped.</summary>
    public static List<BuffComponent> LiveComponents()
    {
        DropFreed();

        var live = new List<BuffComponent>(Seen.Count);

        foreach (var (pointer, handle) in Seen)
        {
            if (IL2CPP.il2cpp_gchandle_get_target(handle) == pointer) live.Add(new BuffComponent(pointer));
        }

        return live;
    }

    /// <summary>Drops the components the game freed, with their handles.</summary>
    private static void DropFreed()
    {
        Gone.Clear();

        foreach (var (pointer, handle) in Seen)
        {
            if (IL2CPP.il2cpp_gchandle_get_target(handle) != pointer) Gone.Add(pointer);
        }

        foreach (var pointer in Gone)
        {
            IL2CPP.il2cpp_gchandle_free(Seen[pointer]);
            Seen.Remove(pointer);
        }

        Sweep.Swept(Seen.Count);
    }

    private static void BeforeLoad(BuffComponent __instance)
    {
        _loadingDepth++;
        Remember(__instance);
    }

    private static Exception? AfterLoad(Exception? __exception)
    {
        if (_loadingDepth > 0) _loadingDepth--;

        return __exception;
    }

    /// <summary>The config's time path: base * (1 + ratio). Only PlayBuff calls this.</summary>
    private static void AfterRatio(Config_Buff __1, ref float __result)
    {
        try
        {
            if (Multiplier(__1) is { } multiplier) __result = Scaling.Ratio(__result, multiplier, __1.BuffDuring);
        }
        catch (Exception ex)
        {
            ReportOnce(ex);
        }
    }

    /// <summary>The talents' flat bonus, added on both paths, and again for each saved buff while a save loads.</summary>
    private static void AfterBonus(Config_Buff __1, ref float __result)
    {
        try
        {
            if (Multiplier(__1) is { } multiplier) __result = Scaling.Bonus(__result, multiplier);
        }
        catch (Exception ex)
        {
            ReportOnce(ex);
        }
    }

    /// <summary>A caller that passes its own time skips the talents' ratio, so that time is multiplied here.</summary>
    private static void BeforePlay(BuffComponent __instance, Config_Buff __1, ref float __2)
    {
        try
        {
            Remember(__instance);

            if (__2 == -1f) return;

            if (Multiplier(__1) is { } multiplier) __2 = Scaling.Passed(__2, multiplier);
        }
        catch (Exception ex)
        {
            ReportOnce(ex);
        }
    }

    /// <summary>Null when this buff keeps its normal time: while a save loads, for hidden or untimed buffs, and at 1x.</summary>
    private static double? Multiplier(Config_Buff? config)
    {
        var plan = _plan;

        if (_loadingDepth > 0 || config == null || !plan.ChangesAnything) return null;

        if (!Scope.IsTimedVisible(config.IsHide, config.BuffDuring)) return null;

        var multiplier = plan.For(new BuffKind(config.ID, config.IsGood, config.BuffDisplayType)).Value;

        return Limits.IsOne(multiplier) ? null : multiplier;
    }

    private static void Remember(BuffComponent? component)
    {
        if (component == null) return;

        var pointer = component.Pointer;

        if (Seen.TryGetValue(pointer, out var handle))
        {
            if (IL2CPP.il2cpp_gchandle_get_target(handle) == pointer) return;

            IL2CPP.il2cpp_gchandle_free(handle);
        }

        Seen[pointer] = IL2CPP.il2cpp_gchandle_new_weakref(pointer, false);

        // Every character's components land here, so without this the list keeps growing for the whole session.
        if (Sweep.IsDue(Seen.Count)) DropFreed();
    }

    private static void ReportOnce(Exception ex) => _hooks?.Fail(HookFailing, ex);
}
