using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(11000)]
public sealed class BurgerSpear : MonoBehaviour
{
    public PlayerController player;
    public OrderManager orderManager;
    public GameObject layerPrefab;
    public Transform tip;
    public Transform shaft;
    public Transform cargoOrigin;
    public int capacity = 8;
    public float pickupCooldown = 0.24f;

    [Header("Spear Reach")]
    public float restLength = 1.15f;
    public float thrustExtension = 0.55f;
    public LayerMask groundLayer;
    public float groundSpacing = 0.18f;

    private readonly List<BurgerLayerSO> cargo = new List<BurgerLayerSO>();
    private readonly List<GameObject> views = new List<GameObject>();
    private float nextPickupTime;
    private float thrustUntil;
    private float nextThrust;
    private Camera viewCamera;

    public int Count => cargo.Count;
    public int Revision { get; private set; }
    public IReadOnlyList<BurgerLayerSO> Cargo => cargo.AsReadOnly();

    private void Awake()
    {
        if (player == null) player = GetComponentInParent<PlayerController>();
        if (orderManager == null) orderManager = FindAnyObjectByType<OrderManager>();
        if (player != null) groundLayer = player.ground_layer;
        viewCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (player == null || !player.IsAlive || (orderManager != null && orderManager.IsComplete)) return;
        Vector2 direction = Vector2.right;
        if (viewCamera != null && Mouse.current != null)
        {
            Vector3 mouse = Mouse.current.position.ReadValue();
            mouse.z = Mathf.Abs(viewCamera.transform.position.z - transform.position.z);
            direction = viewCamera.ScreenToWorldPoint(mouse) - transform.position;
        }
        if (Gamepad.current != null && Gamepad.current.rightStick.ReadValue().sqrMagnitude > 0.1f)
            direction = Gamepad.current.rightStick.ReadValue();
        if (direction.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        float wantedLength = restLength;
        if (Time.time < thrustUntil)
        {
            wantedLength += thrustExtension;
        }
        float length = wantedLength;

        RaycastHit2D groundHit = Physics2D.Raycast(transform.position, transform.right, wantedLength, groundLayer);
        if (groundHit.collider != null)
        {
            length = Mathf.Max(0f, groundHit.distance - groundSpacing);
        }
        if (tip != null) tip.localPosition = new Vector3(length, 0f, 0f);
        if (shaft != null)
        {
            shaft.localPosition = new Vector3((length + 0.25f) * 0.5f, 0f, 0f);
            shaft.localScale = new Vector3(length - 0.25f, 0.065f, 1f);
        }
    }

    public void Thrust()
    {
        if (Time.time < nextThrust || (orderManager != null && orderManager.IsComplete)) return;
        thrustUntil = Time.time + 0.16f;
        nextThrust = Time.time + 0.32f;
    }

    public bool TryCollect(BurgerLayerHurtbox hit)
    {
        if (!isActiveAndEnabled || player == null || !player.IsAlive || hit == null ||
            hit.layer == null || !(hit.owner is RunningEnemy) || Time.time < nextPickupTime ||
            (orderManager != null && orderManager.IsComplete)) return false;
        if (cargo.Count >= capacity)
        { orderManager?.SetFeedback("Spear full. Deliver at a side counter, or Q to remove the last layer."); return false; }
        if (layerPrefab == null || cargoOrigin == null) return false;
        CharacterBase owner = hit.owner;
        if (!owner.TryRemoveLayer(hit, out BurgerLayerSO layer) || layer == null) return false;
        nextPickupTime = Time.time + pickupCooldown;
        cargo.Add(layer);
        var view = Instantiate(layerPrefab, cargoOrigin);
        view.name = "Carried " + layer.DisplayName;
        foreach (var collider in view.GetComponentsInChildren<Collider2D>()) collider.enabled = false;
        var hurtbox = view.GetComponent<BurgerLayerHurtbox>();
        if (hurtbox != null) { hurtbox.owner = null; hurtbox.layer = layer; hurtbox.enabled = false; }
        var renderer = view.GetComponent<SpriteRenderer>();
        layer.ApplyTo(renderer);
        if (renderer != null) renderer.sortingOrder = 12;
        view.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        view.transform.localScale = Vector3.one * 0.68f;
        views.Add(view);
        Restack(); Revision++;
        orderManager?.SetFeedback("Skewered " + layer.DisplayName + ". Carry layers to either side counter.");
        return true;
    }

    private void Restack()
    {
        for (int i = 0; i < views.Count; i++)
            views[i].transform.localPosition = new Vector3(i * 0.29f, 0f, -0.02f);
    }

    public List<BurgerLayerSO> CopyCargo() { return new List<BurgerLayerSO>(cargo); }

    public void DiscardLast()
    {
        if (cargo.Count == 0) return;
        int i = cargo.Count - 1;
        Destroy(views[i]); views.RemoveAt(i); cargo.RemoveAt(i); Revision++;
        orderManager?.SetFeedback("Removed last cargo layer. Collection order is base to tip.");
    }

    public void ClearCargo()
    {
        foreach (var view in views) if (view != null) Destroy(view);
        views.Clear(); cargo.Clear(); Revision++;
    }
}
