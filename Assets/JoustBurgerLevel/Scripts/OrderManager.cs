using UnityEngine;
using System.Collections.Generic;
public class OrderManager : MonoBehaviour
{
    public List<BurgerLayerSO> middleLayers = new List<BurgerLayerSO>();
    public BurgerLayerSO topBun;
    public BurgerLayerSO bottomBun;
    [SerializeField] private int layerMax = 4;
    [SerializeField] private int layerMin = 4;
    private List<BurgerLayerSO> currentOrder = new List<BurgerLayerSO>();

    public BurgerOrderShower orderShower;
    private void Start()
    {
        RefreshOrder();   
    }

    private void RefreshOrder()
    {
        int numLayers = Mathf.Max(2, Random.Range(layerMin, layerMax + 1));
        currentOrder.Clear();
        currentOrder.Add(topBun);
        Debug.Log($"Current Order after adding topBun: {currentOrder} Type: {currentOrder[0].type}");
        for (int i = 1; i < numLayers - 1; i++)
        {
            int randomLayerIndex = Random.Range(0, middleLayers.Count - 1);
            Debug.Log($"MiddleLayers.Count: {middleLayers.Count}");
            Debug.Log($"randomLayerIndex: {randomLayerIndex}");
            currentOrder.Add(middleLayers[randomLayerIndex]);
        }
        currentOrder.Add(bottomBun);
        Debug.Log($"Current Order after adding bottomBun: {currentOrder}  Type: {currentOrder[1].type} Count: {currentOrder.Count}");
        orderShower.ShowOrder(currentOrder);
    }

    public bool CheckOrder(List<BurgerLayerSO> order)
    {
        if (order.Count != currentOrder.Count) { return false; }
        for (int i = 0; i < order.Count; i++)
        {
            if (order[i].type != currentOrder[i].type) { return false; }
        }
        return true;
    }

    public bool SubmitOrder(List<BurgerLayerSO> order)
    {
        if (CheckOrder(order))
        {
            RefreshOrder();
            return true;
        }
        return false;
    }
}
