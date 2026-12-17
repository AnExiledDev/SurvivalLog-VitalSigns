using System.Collections.Generic;

namespace VitalSigns.Core.Acts;

/// <summary>One stack of an item a click can use: where it is, how many, and whether it is in the bag.</summary>
public readonly record struct ItemStack(long InstanceId, long Owner, int Count, bool InBag);

/// <summary>
/// The stacks a click can use, by item kind, in the order it uses them: the bag's first, then the home storage's. A
/// stack the player locked is never used, since they locked it to keep it.
/// </summary>
public static class ClickStacks
{
    /// <summary>Puts a stack in its place. True when it went first, so its item stands for the kind.</summary>
    public static bool Add(Dictionary<int, List<ItemStack>> found, int configId, ItemStack stack, bool isLocked)
    {
        if (isLocked) return false;

        if (!found.TryGetValue(configId, out var stacks)) found[configId] = stacks = new List<ItemStack>();

        if (!stack.InBag)
        {
            stacks.Add(stack);

            return stacks.Count == 1;
        }

        var at = 0;

        while (at < stacks.Count && stacks[at].InBag) at++;

        stacks.Insert(at, stack);

        return at == 0;
    }
}
