using System;
using System.Collections.Generic;

// Pure recipe/order rules, shared by gameplay and the regression checks.
// All lists run from the BOTTOM of the burger to its TOP.
public static class BurgerRecipeRules
{
    public static bool IsFilling(LayerType type)
    {
        return (int)type >= (int)LayerType.PATTY && (int)type <= (int)LayerType.TOMATO;
    }

    public static List<LayerType> Generate(IReadOnlyList<LayerType> pool,
        int minTotal, int maxTotal, Random random, IReadOnlyList<LayerType> requiredFillings = null)
    {
        if (random == null) throw new ArgumentNullException(nameof(random));
        var valid = new List<LayerType>();
        if (pool != null)
            for (int i = 0; i < pool.Count; i++)
                if (IsFilling(pool[i]) && !valid.Contains(pool[i])) valid.Add(pool[i]);
        if (valid.Count == 0) throw new ArgumentException("At least one filling is required.", nameof(pool));

        var fillings = new List<LayerType>();
        if (requiredFillings != null)
            for (int i = 0; i < requiredFillings.Count; i++)
                if (IsFilling(requiredFillings[i]) && valid.Contains(requiredFillings[i]))
                    fillings.Add(requiredFillings[i]);
        int minimum = Math.Max(3, Math.Max(minTotal, fillings.Count + 2));
        int maximum = Math.Max(minimum, maxTotal);
        int count = random.Next(minimum, maximum + 1);
        while (fillings.Count < count - 2) fillings.Add(valid[random.Next(valid.Count)]);
        for (int i = fillings.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            LayerType value = fillings[i]; fillings[i] = fillings[j]; fillings[j] = value;
        }
        var result = new List<LayerType> { LayerType.BOTTOM_BUN };
        result.AddRange(fillings);
        result.Add(LayerType.TOP_BUN);
        return result;
    }
}

public sealed class BurgerOrderProgress
{
    private readonly List<LayerType> recipe;
    public int DeliveredCount { get; private set; }
    public int TotalCount => recipe.Count;
    public bool IsComplete => DeliveredCount == recipe.Count;

    public BurgerOrderProgress(IReadOnlyList<LayerType> order)
    {
        if (order == null || order.Count < 3 || order[0] != LayerType.BOTTOM_BUN ||
            order[order.Count - 1] != LayerType.TOP_BUN)
            throw new ArgumentException("Recipe must have a bottom bun, fillings, and a top bun.");
        recipe = new List<LayerType>();
        for (int i = 0; i < order.Count; i++)
        {
            if (i > 0 && i < order.Count - 1 && !BurgerRecipeRules.IsFilling(order[i]))
                throw new ArgumentException("Buns may only appear at the two ends.");
            recipe.Add(order[i]);
        }
    }

    // Validate the entire delivery before advancing: a wrong delivery changes nothing.
    public bool TryDeliver(IReadOnlyList<LayerType> cargo, out string failure)
    {
        failure = "";
        if (IsComplete) { failure = "This burger is already complete."; return false; }
        if (cargo == null || cargo.Count == 0) { failure = "Your spear is empty."; return false; }
        if (cargo.Count > recipe.Count - DeliveredCount)
        { failure = "Too many layers. Remove the extra layers from your spear."; return false; }
        for (int i = 0; i < cargo.Count; i++)
            if (cargo[i] != recipe[DeliveredCount + i])
            {
                failure = "Wrong layer at cargo position " + (i + 1) + ". Check the next required layer.";
                return false;
            }
        DeliveredCount += cargo.Count;
        return true;
    }
}
