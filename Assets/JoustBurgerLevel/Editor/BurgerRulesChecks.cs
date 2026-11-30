using System;
using System.Collections.Generic;

public static class BurgerRulesChecks
{
    private static int checks;
    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition) throw new InvalidOperationException("Burger rule check failed: " + label);
    }
    public static string RunAll()
    {
        checks = 0;
        Check((int)LayerType.TOP_BUN == 0 && (int)LayerType.BOTTOM_BUN == 1 &&
            (int)LayerType.PATTY == 2, "preserve existing serialized enum IDs");
        var pool = new List<LayerType> { LayerType.PATTY, LayerType.LETTUCE, LayerType.CHEESE,
            LayerType.ONION, LayerType.TOMATO };
        var random = new Random(71249);
        var variations = new HashSet<string>();
        var counts = new Dictionary<LayerType, int>();
        foreach (var type in pool) counts[type] = 0;
        for (int n = 0; n < 10000; n++)
        {
            var recipe = BurgerRecipeRules.Generate(pool, 4, 6, random);
            Check(recipe.Count >= 4 && recipe.Count <= 6, "order length");
            Check(recipe[0] == LayerType.BOTTOM_BUN && recipe[recipe.Count - 1] == LayerType.TOP_BUN, "bun endpoints");
            for (int i = 1; i < recipe.Count - 1; i++)
            { Check(BurgerRecipeRules.IsFilling(recipe[i]), "interior filling"); counts[recipe[i]]++; }
            variations.Add(string.Join(",", recipe));

            var state = new BurgerOrderProgress(recipe);
            Check(!state.TryDeliver(new List<LayerType> { LayerType.TOP_BUN }, out _), "reject top bun first");
            Check(state.DeliveredCount == 0, "rejection has no side effects");
            Check(state.TryDeliver(new List<LayerType> { recipe[0] }, out _), "partial delivery");
            var remainder = recipe.GetRange(1, recipe.Count - 1);
            Check(state.TryDeliver(remainder, out _) && state.IsComplete, "finish remaining order");
            Check(!state.TryDeliver(recipe, out _), "completed level cannot submit twice");

            var enemy = BurgerRecipeRules.Generate(pool, 4, 7, random, remainder);
            Check(enemy[0] == LayerType.BOTTOM_BUN && enemy[enemy.Count - 1] == LayerType.TOP_BUN, "enemy bun endpoints");
            var inventory = new List<LayerType>(enemy);
            foreach (var type in remainder)
                if (BurgerRecipeRules.IsFilling(type)) Check(inventory.Remove(type), "required supply, including duplicates");
        }
        Check(variations.Count > 100, "orders actually vary");
        foreach (var entry in counts) Check(entry.Value > 0, "all fillings are reachable, including last pool item");

        var test = new List<LayerType> { LayerType.BOTTOM_BUN, LayerType.CHEESE, LayerType.PATTY, LayerType.TOP_BUN };
        var progress = new BurgerOrderProgress(test);
        Check(!progress.TryDeliver(null, out _), "null delivery");
        Check(!progress.TryDeliver(new List<LayerType>(), out _), "empty delivery");
        Check(!progress.TryDeliver(new List<LayerType> { LayerType.BOTTOM_BUN, LayerType.PATTY }, out _), "wrong layer in batch");
        Check(progress.DeliveredCount == 0, "entire bad batch rolls back");
        Check(progress.TryDeliver(test.GetRange(0, 2), out _) && progress.DeliveredCount == 2, "two correct layers");
        Check(!progress.TryDeliver(test, out _) && progress.DeliveredCount == 2, "oversized batch leaves progress");
        Check(!progress.TryDeliver(new List<LayerType> { LayerType.CHEESE }, out _) && progress.DeliveredCount == 2, "wrong next layer");
        Check(progress.TryDeliver(test.GetRange(2, 2), out _) && progress.IsComplete, "correct after failure");
        var snapshot = new BurgerOrderProgress(test);
        test[1] = LayerType.ONION;
        Check(snapshot.TryDeliver(new List<LayerType> { LayerType.BOTTOM_BUN, LayerType.CHEESE }, out _), "recipe snapshot is immutable");

        bool rejected = false;
        try { BurgerRecipeRules.Generate(new List<LayerType>(), 4, 6, random); }
        catch (ArgumentException) { rejected = true; }
        Check(rejected, "empty ingredient catalog fails clearly");
        rejected = false;
        try { new BurgerOrderProgress(new List<LayerType> { LayerType.BOTTOM_BUN, LayerType.TOP_BUN, LayerType.TOP_BUN }); }
        catch (ArgumentException) { rejected = true; }
        Check(rejected, "interior bun recipe rejected");
        return "Passed " + checks + " assertions across 10,000 orders and enemy recipes: colors use stable ingredient IDs; bun placement, random variety, every filling, guaranteed supply, delivery order, partial/full delivery and rejection recovery are valid.";
    }
}
