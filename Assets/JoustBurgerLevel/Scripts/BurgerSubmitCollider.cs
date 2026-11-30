using UnityEngine;
using System.Collections.Generic;

public class BurgerSubmitCollider : MonoBehaviour
{
    public OrderManager manager;
    private readonly Dictionary<BurgerSpear, int> lastAttempt = new Dictionary<BurgerSpear, int>();

    private void Awake()
    {
        var box = GetComponent<Collider2D>();
        if (box != null) box.isTrigger = true;
    }
    public bool TrySubmitOrder(List<BurgerLayerSO> layers)
    { return manager != null && manager.SubmitOrder(layers); }

    public bool TrySubmitOrder(List<GameObject> active_layers)
    {
        if (active_layers == null || active_layers.Count == 0) return false;
        var layers = new List<BurgerLayerSO>();
        foreach (GameObject view in active_layers)
        {
            if (view == null || !view.TryGetComponent<BurgerLayerHurtbox>(out var box) || box.layer == null)
                return false;
            layers.Add(box.layer);
        }
        return TrySubmitOrder(layers);
    }
    private void OnTriggerEnter2D(Collider2D other) { TrySubmitPlayer(other); }
    private void OnTriggerStay2D(Collider2D other) { TrySubmitPlayer(other); }
    private void OnTriggerExit2D(Collider2D other)
    {
        var player = other.GetComponent<PlayerController>();
        if (player != null && player.spear != null) lastAttempt.Remove(player.spear);
    }
    private void TrySubmitPlayer(Collider2D other)
    {
        // Only the player's body enters a counter; a spear reaching it is not a delivery.
        var player = other.GetComponent<PlayerController>();
        if (player == null || !player.IsAlive || player.spear == null || player.spear.Count == 0) return;
        var spear = player.spear;
        if (lastAttempt.TryGetValue(spear, out int revision) && revision == spear.Revision) return;
        lastAttempt[spear] = spear.Revision;
        if (TrySubmitOrder(spear.CopyCargo())) spear.ClearCargo();
    }
}
