using UnityEngine;
using System;
using System.Collections.Generic;

public class CharacterBase : MonoBehaviour
{
    public float move_speed = 6f;
    public float jump_force = 14f;
    public float invulnerable_time = 0.8f;

    public Transform ground_check_origin;
    public float ground_check_radius = 0.2f;
    public LayerMask ground_layer;

    protected Rigidbody2D rigidbody;
    protected float horizontal_move;
    public bool is_grounded;
    protected float invulnerable_until;
    protected float knockback_until;

    public event Action on_ledge_fall;
    public event Action<CharacterBase> on_died;

    public Transform burger_layer_origin;
    public List<BurgerLayerSO> layers = new List<BurgerLayerSO>();
    protected List<GameObject> active_layers = new List<GameObject>();
    public GameObject BurgerLayerPrefab;

    public int LayerCount {
        get { return active_layers.Count; }
    }

    public virtual bool IsAlive {
        get { return active_layers.Count > 0; }
    }

    protected virtual void Awake() {
        rigidbody = GetComponent<Rigidbody2D>();
        if (rigidbody != null) {
            rigidbody.gravityScale = 2;
        }
    }

    protected virtual void Start() {
        foreach (BurgerLayerSO layer in layers) {
            InstantiateLayer(layer);
        }
    }

    protected virtual void Update() {
        CheckGrounded();

        if (rigidbody != null && Time.time >= knockback_until) {
            rigidbody.linearVelocityX = move_speed * horizontal_move;
        }
    }


    public void Init(List<BurgerLayerSO> layers) {
        this.layers.Clear();
        if (layers != null) this.layers.AddRange(layers);
    }

    public void AddLayer(BurgerLayerSO layer) {
        if (layer != null) {
            InstantiateLayer(layer);
        }
    }

    public void InstantiateLayer(BurgerLayerSO layer) {

        if (layer == null || BurgerLayerPrefab == null || burger_layer_origin == null) {
            Debug.LogWarning("Missing layer data, prefab, or origin on " + name, this);
            return;
        }

        GameObject newLayer = Instantiate(BurgerLayerPrefab, transform);

        BurgerLayerHurtbox hurtbox = newLayer.GetComponent<BurgerLayerHurtbox>();
        if (hurtbox == null) {
            hurtbox = newLayer.AddComponent<BurgerLayerHurtbox>();
        }

        hurtbox.Setup(this, layer);

        SpriteRenderer spriteRenderer = newLayer.GetComponent<SpriteRenderer>();
        if (spriteRenderer != null) {
            layer.ApplyTo(spriteRenderer);
            spriteRenderer.sortingOrder = 3;
        }

        BoxCollider2D collider = newLayer.GetComponent<BoxCollider2D>();
        if (collider != null) {
            collider.size = new Vector2(1.28f, layer.height);
            collider.offset = Vector2.zero;
        }
        active_layers.Add(newLayer);
        RestackLayers();
    }

    public bool TryRemoveTopLayer(out BurgerLayerSO removedLayer) {
        removedLayer = null;
        return active_layers.Count > 0 && TryRemoveLayer(
            active_layers[active_layers.Count - 1].GetComponent<BurgerLayerHurtbox>(), out removedLayer);
    }

    // Remove the actual layer touched by the spear, not a different top layer.
    public bool TryRemoveLayer(BurgerLayerHurtbox hit, out BurgerLayerSO removedLayer) {
        removedLayer = null;
        if (hit == null || hit.owner != this || hit.layer == null ||
            !active_layers.Remove(hit.gameObject)) return false;
        removedLayer = hit.layer;
        hit.layer = null;
        hit.gameObject.SetActive(false); // prevent duplicate pickups before Destroy runs
        Destroy(hit.gameObject);
        RestackLayers();
        if (active_layers.Count == 0) on_died?.Invoke(this);
        return true;
    }

    public bool ContainsLayerType(LayerType type) {
        foreach (var view in active_layers) {
            var hit = view != null ? view.GetComponent<BurgerLayerHurtbox>() : null;
            if (hit != null && hit.layer != null && hit.layer.type == type) return true;
        }
        return false;
    }

    public virtual bool TakeHit(CharacterBase source) {
        if (Time.time < invulnerable_until) {
            return false;
        }

        invulnerable_until = Time.time + invulnerable_time;

        bool lostLayer = TryRemoveTopLayer(out _);

        if (lostLayer) {
            knockback_until = Time.time + 0.2f;
            float push_direction = 1f;

            if (source != null && source.transform.position.x > transform.position.x) {
                push_direction = -1f;
            }

            if (rigidbody != null) {
                rigidbody.linearVelocity = new Vector2(push_direction * 7f, 5f);
            }

            HitFlash hit_flash = GetComponent<HitFlash>();

            if (hit_flash != null) {
                hit_flash.Flash();
            }

            string attacker = source != null ? source.name : "a hit";
            Debug.Log(name + " lost a layer from " + attacker + ". Layers left: " + LayerCount, this);
        }

        return lostLayer;
    }

    public void GrantInvulnerability(float seconds) {
        invulnerable_until = Mathf.Max(invulnerable_until, Time.time + seconds);
    }

    private void RestackLayers() {
        if (burger_layer_origin == null) {
            return;
        }

        float nextY = burger_layer_origin.localPosition.y;

        foreach (GameObject activeLayer in active_layers) {
            BoxCollider2D layerCollider = activeLayer.GetComponent<BoxCollider2D>();
            float layerHeight = layerCollider != null ? layerCollider.size.y : 0.3f;

            nextY += layerHeight * 0.5f;
            activeLayer.transform.localPosition = new Vector3(burger_layer_origin.localPosition.x, nextY, 0f);
            nextY += layerHeight * 0.5f;
        }
    }

    public void CheckGrounded() {
        if (ground_check_origin == null) {
            return;
        }

        bool was_grounded = is_grounded;
        is_grounded = Physics2D.OverlapCircle(ground_check_origin.position, ground_check_radius, ground_layer);
        if (was_grounded && !is_grounded) {
            if (on_ledge_fall != null) {
                on_ledge_fall();
            }
        }
    }

    protected virtual void Jump() {
        if (is_grounded) {
            rigidbody.linearVelocityY = jump_force;
        }
    }
}
