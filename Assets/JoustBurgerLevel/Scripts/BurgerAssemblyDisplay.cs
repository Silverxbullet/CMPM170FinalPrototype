using System.Collections.Generic;
using UnityEngine;

public sealed class BurgerAssemblyDisplay : MonoBehaviour
{
    public OrderManager manager;
    public GameObject layerPrefab;
    public Transform burgerOrigin;
    private readonly List<GameObject> views = new List<GameObject>();
    private void OnEnable() { if (manager != null) manager.ProgressChanged += Rebuild; }
    private void OnDisable() { if (manager != null) manager.ProgressChanged -= Rebuild; }
    private void Start() { Rebuild(); }
    private void Rebuild()
    {
        foreach (var view in views) if (view != null) Destroy(view);
        views.Clear();
        if (manager == null || layerPrefab == null || burgerOrigin == null) return;
        float y = 0f;
        for (int i = 0; i < manager.DeliveredCount; i++)
        {
            BurgerLayerSO layer = manager.CurrentOrder[i];
            var view = Instantiate(layerPrefab, burgerOrigin);
            view.name = "Delivered " + layer.DisplayName;
            foreach (var collider in view.GetComponentsInChildren<Collider2D>()) collider.enabled = false;
            var hit = view.GetComponent<BurgerLayerHurtbox>();
            if (hit != null) { hit.owner = null; hit.layer = layer; hit.enabled = false; }
            var renderer = view.GetComponent<SpriteRenderer>();
            layer.ApplyTo(renderer);
            if (renderer != null) renderer.sortingOrder = 5;
            view.transform.localScale = Vector3.one;
            view.transform.localPosition = new Vector3(0f, y + layer.height * 0.5f, -0.02f);
            y += layer.height;
            views.Add(view);
        }
    }
}
