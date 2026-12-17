using System.Collections.Generic;
using VitalSigns.Core.Acts;
using Xunit;

namespace VitalSigns.Tests;

/// <summary>Which stacks a click on a bar or a debuff can use, and in what order.</summary>
public class ClickStacksTests
{
    private const long Role = 1;
    private const long Shelf = 50;
    private const int Bread = 2001;

    [Fact]
    public void A_food_locked_in_the_bag_is_never_picked_and_the_same_food_in_storage_is_used_instead()
    {
        var found = new Dictionary<int, List<ItemStack>>();

        ClickStacks.Add(found, Bread, new ItemStack(10, Role, 3, true), true);
        var isFirst = ClickStacks.Add(found, Bread, new ItemStack(20, Shelf, 2, false), false);

        Assert.True(isFirst);
        Assert.Equal(new[] { new ItemStack(20, Shelf, 2, false) }, found[Bread]);
    }

    [Fact]
    public void A_food_whose_only_stack_is_locked_is_not_offered_at_all()
    {
        var found = new Dictionary<int, List<ItemStack>>();

        var isFirst = ClickStacks.Add(found, Bread, new ItemStack(10, Role, 3, true), true);

        Assert.False(isFirst);
        Assert.False(found.ContainsKey(Bread));
    }

    [Fact]
    public void The_bag_is_used_before_storage_whatever_order_the_game_lists_them_in()
    {
        var found = new Dictionary<int, List<ItemStack>>();

        Assert.True(ClickStacks.Add(found, Bread, new ItemStack(20, Shelf, 2, false), false));
        Assert.True(ClickStacks.Add(found, Bread, new ItemStack(10, Role, 3, true), false));
        Assert.False(ClickStacks.Add(found, Bread, new ItemStack(11, Role, 1, true), false));
        Assert.False(ClickStacks.Add(found, Bread, new ItemStack(21, Shelf, 4, false), false));

        Assert.Equal(new long[] { 10, 11, 20, 21 }, found[Bread].ConvertAll(stack => stack.InstanceId));
    }
}
