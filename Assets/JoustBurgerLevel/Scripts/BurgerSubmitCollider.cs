using UnityEngine;
using System.Collections.Generic;
public class BurgerSubmitCollider : MonoBehaviour
{
    public OrderManager manager;
    // public List<BurgerLayerSO> testOrder = new List<BurgerLayerSO>();
    private void Start()
    {
        // Debug.Log($"TestOrder result: {manager.SubmitOrder(testOrder)}");
    }
    public bool TrySubmitOrder(List<BurgerLayerSO> layers)
    {
        return manager.SubmitOrder(layers);
    }


    public bool TrySubmitOrder(List<GameObject> active_layers)
    {
        if (active_layers.Count == 0) return false;
        List<BurgerLayerSO> layers = new List<BurgerLayerSO>();
        foreach (GameObject layer in active_layers)
        {
            if (!layer.TryGetComponent<BurgerLayerHurtbox>(out BurgerLayerHurtbox layer_box))
            {
                layers.Add(layer_box.layer);
            }
        }
        return manager.SubmitOrder(layers);
    }
}
