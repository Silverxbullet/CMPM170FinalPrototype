using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class OrderManager : MonoBehaviour
{
    public List<BurgerLayerSO> middleLayers = new List<BurgerLayerSO>();
    public BurgerLayerSO topBun;
    public BurgerLayerSO bottomBun;
    [SerializeField] private int layerMax = 6;
    [SerializeField] private int layerMin = 4;
    public BurgerOrderShower orderShower;
    private readonly List<BurgerLayerSO> currentOrder = new List<BurgerLayerSO>();
    private BurgerOrderProgress progress;
    private System.Random random;
    public event Action ProgressChanged;
    public event Action Completed;
    public IReadOnlyList<BurgerLayerSO> CurrentOrder => currentOrder.AsReadOnly();
    public int DeliveredCount => progress != null ? progress.DeliveredCount : 0;
    public bool IsComplete => progress != null && progress.IsComplete;
    public string Feedback { get; private set; } = "Collect the bottom bun first, then follow the order.";

    private void Start() { RefreshOrder(); }

    public void RefreshOrder()
    {
        if (topBun == null || bottomBun == null || middleLayers.Count == 0)
        { Debug.LogError("Assign both buns and the filling assets on OrderManager.", this); return; }
        random = new System.Random(UnityEngine.Random.Range(0, int.MaxValue));
        var pool = new List<LayerType>();
        foreach (var layer in middleLayers) if (layer != null) pool.Add(layer.type);
        List<LayerType> types = BurgerRecipeRules.Generate(pool, layerMin, layerMax, random);
        currentOrder.Clear();
        foreach (var type in types)
        {
            BurgerLayerSO layer = LayerFor(type);
            if (layer == null) { Debug.LogError("Missing ingredient asset: " + type, this); return; }
            currentOrder.Add(layer);
        }
        progress = new BurgerOrderProgress(types);
        if (orderShower != null) orderShower.ShowOrder(currentOrder);
        Feedback = "Collect the bottom bun first. Deliver at either side counter.";
        ProgressChanged?.Invoke();
    }

    public BurgerLayerSO LayerFor(LayerType type)
    {
        if (type == LayerType.BOTTOM_BUN) return bottomBun;
        if (type == LayerType.TOP_BUN) return topBun;
        return middleLayers.Find(layer => layer != null && layer.type == type);
    }

    public void SetFeedback(string message) { if (!IsComplete) Feedback = message; }

    public bool CheckOrder(List<BurgerLayerSO> order)
    {
        if (order == null || order.Count != currentOrder.Count || order.Count == 0) return false;
        for (int i = 0; i < order.Count; i++)
            if (order[i] == null || order[i].type != currentOrder[i].type) return false;
        return true;
    }

    // Accept a correct next section. A mismatch changes neither progress nor cargo.
    public bool SubmitOrder(List<BurgerLayerSO> order)
    {
        if (progress == null) { Feedback = "Order is not ready yet."; return false; }
        var types = new List<LayerType>();
        if (order != null)
            foreach (var layer in order)
            {
                if (layer == null) { Feedback = "That delivery contains a missing layer."; return false; }
                types.Add(layer.type);
            }
        if (!progress.TryDeliver(types, out string failure))
        { Feedback = failure; return false; }
        Feedback = IsComplete ? "BURGER COMPLETE! Press R for a new randomized level."
            : "Delivered " + types.Count + " layer(s). Next: " + currentOrder[DeliveredCount].DisplayName;
        ProgressChanged?.Invoke();
        if (IsComplete) Completed?.Invoke();
        return true;
    }

    // Include enough remaining ingredients to keep each new enemy useful/solvable.
    public List<BurgerLayerSO> CreateEnemyRecipe(int minimum, int maximum)
    {
        var pool = new List<LayerType>();
        var neededFillings = new List<LayerType>();
        foreach (var layer in middleLayers) if (layer != null) pool.Add(layer.type);
        for (int i = DeliveredCount; i < currentOrder.Count; i++)
            if (BurgerRecipeRules.IsFilling(currentOrder[i].type)) neededFillings.Add(currentOrder[i].type);
        if (random == null) random = new System.Random(UnityEngine.Random.Range(0, int.MaxValue));
        var types = BurgerRecipeRules.Generate(pool, minimum, maximum, random, neededFillings);
        var result = new List<BurgerLayerSO>();
        foreach (var type in types) result.Add(LayerFor(type));
        return result;
    }
}
