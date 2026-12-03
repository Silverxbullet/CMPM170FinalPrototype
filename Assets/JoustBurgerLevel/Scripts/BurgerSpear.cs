using System.Collections;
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

    [Header("Attack Feedback")]
    public SpriteRenderer attackEffect;
    public float attackEffectDuration = 0.12f;
    public float attackEffectSize = 1.1f;

    private readonly List<BurgerLayerSO> cargo = new List<BurgerLayerSO>();
    private readonly List<GameObject> views = new List<GameObject>();
    private float nextPickupTime;
    private float thrustUntil;
    private float nextThrust;
    private Camera viewCamera;

    private SpriteRenderer attackCore;
    private SpriteRenderer attackTrail;
    private SpriteRenderer attackHorizontal;
    private SpriteRenderer attackVertical;
    private SpriteRenderer attackDiagonalA;
    private SpriteRenderer attackDiagonalB;
    private SpriteRenderer[] attackParts;

    public int Count => cargo.Count;
    public int Revision { get; private set; }
    public IReadOnlyList<BurgerLayerSO> Cargo => cargo.AsReadOnly();

    private void Awake()
    {
        if (player == null) player = GetComponentInParent<PlayerController>();
        if (orderManager == null) orderManager = FindAnyObjectByType<OrderManager>();
        if (player != null) groundLayer = player.ground_layer;
        if (attackEffect != null) BuildAttackEffect();
        viewCamera = Camera.main;
    }

    private void OnDisable()
    {
        SetAttackEffectVisible(false);
    }

    private void BuildAttackEffect()
    {
        // The assigned renderer becomes an invisible container.
        // Child renderers draw the actual effect without inheriting
        // an animated parent scale.
        attackEffect.enabled = false;
        attackEffect.transform.localScale = Vector3.one;
        if (tip != null)
        {
            attackEffect.transform.localPosition = tip.localPosition;
        }
        attackTrail = CreateAttackPart("Thrust Trail", 1);
        attackHorizontal = CreateAttackPart("Horizontal Ray", 2);
        attackVertical = CreateAttackPart("Vertical Ray", 2);
        attackDiagonalA = CreateAttackPart("Diagonal Ray A", 2);
        attackDiagonalB = CreateAttackPart("Diagonal Ray B", 2);
        attackCore = CreateAttackPart("White Core", 3);
        attackParts = new[]
        {
            attackTrail,
            attackHorizontal,
            attackVertical,
            attackDiagonalA,
            attackDiagonalB,
            attackCore
        };
        SetAttackEffectVisible(false);
    }

    private SpriteRenderer CreateAttackPart(string partName, int orderOffset)
    {
        var partObject = new GameObject(partName);
        partObject.transform.SetParent(attackEffect.transform, false);

        var renderer = partObject.AddComponent<SpriteRenderer>();
        renderer.sprite = attackEffect.sprite;
        renderer.sharedMaterial = attackEffect.sharedMaterial;
        renderer.sortingLayerID = attackEffect.sortingLayerID;
        renderer.sortingOrder = attackEffect.sortingOrder + orderOffset;
        renderer.enabled = false;

        return renderer;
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
        if (attackEffect != null && tip != null) attackEffect.transform.localPosition = tip.localPosition;
    }

    public void Thrust()
    {
        if (Time.time < nextThrust || (orderManager != null && orderManager.IsComplete)) return;
        thrustUntil = Time.time + 0.16f;
        nextThrust = Time.time + 0.32f;
        if (attackEffect != null && attackParts != null) StartCoroutine(ShowAttackEffect());
    }

    private IEnumerator ShowAttackEffect()
    {
        if (tip != null)
        {
            attackEffect.transform.localPosition = tip.localPosition;
        }
        SetAttackEffectVisible(true);
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, attackEffectDuration);
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // Expand quickly, then fade out.
            float size = attackEffectSize * Mathf.Lerp(0.8f, 1.4f, t);
            float alpha = 1f - t;

            SetAttackPart(
                attackCore,
                Vector3.zero,
                new Vector3(0.38f * size, 0.38f * size, 1f),
                0f,
                new Color(1f, 1f, 1f, alpha));

            SetAttackPart(
                attackTrail,
                new Vector3(-0.48f * size, 0f, 0f),
                new Vector3(1.15f * size, 0.14f * size, 1f),
                0f,
                new Color(1f, 0.65f, 0.05f, alpha * 0.7f));

            SetAttackPart(
                attackHorizontal,
                Vector3.zero,
                new Vector3(1.45f * size, 0.10f * size, 1f),
                0f,
                new Color(1f, 0.9f, 0.3f, alpha));

            SetAttackPart(
                attackVertical,
                Vector3.zero,
                new Vector3(0.10f * size, 1.05f * size, 1f),
                0f,
                new Color(1f, 0.9f, 0.3f, alpha));

            SetAttackPart(
                attackDiagonalA,
                Vector3.zero,
                new Vector3(0.85f * size, 0.075f * size, 1f),
                45f,
                new Color(1f, 0.5f, 0.05f, alpha * 0.85f));

            SetAttackPart(
                attackDiagonalB,
                Vector3.zero,
                new Vector3(0.85f * size, 0.075f * size, 1f),
                -45f,
                new Color(1f, 0.5f, 0.05f, alpha * 0.85f));

            yield return null;
        }

        SetAttackEffectVisible(false);
    }

    private void SetAttackPart(SpriteRenderer renderer, Vector3 position, Vector3 scale, float angle, Color color)
    {
        renderer.transform.localPosition = position;
        renderer.transform.localScale = scale;
        renderer.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
        renderer.color = color;
    }

    private void SetAttackEffectVisible(bool visible)
    {
        if (attackParts == null) return;
        foreach (SpriteRenderer part in attackParts)
        {
            if (part != null)
            {
                part.enabled = visible;
            }
        }
    }

    public bool TryCollect(BurgerLayerHurtbox hit)
    {
        if (!isActiveAndEnabled || player == null || !player.IsAlive || hit == null ||
            hit.layer == null || !(hit.owner is RunningEnemy) || Time.time < nextPickupTime || Time.time >= thrustUntil ||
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
