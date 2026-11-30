using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : CharacterBase
{
    public BurgerSpear spear;
    public OrderManager orderManager;
    public int startingHealth = 5;
    public int Health { get; private set; }
    public override bool IsAlive => Health > 0;
    private PlayerInputActions actions;
    private bool frozen;

    protected override void Awake()
    {
        base.Awake();
        Health = startingHealth;
        layers.Clear();
        actions = new PlayerInputActions();
        if (spear == null) spear = GetComponentInChildren<BurgerSpear>();
        if (orderManager == null) orderManager = FindAnyObjectByType<OrderManager>();
    }

    private void OnEnable()
    {
        if (actions == null) return;
        actions.Player.Move.performed += Move;
        actions.Player.Move.canceled += Move;
        actions.Player.Jump.performed += JumpInput;
        actions.Player.Fire.performed += Attack;
        actions.Player.Enable();
    }
    private void OnDisable()
    {
        if (actions == null) return;
        actions.Player.Move.performed -= Move;
        actions.Player.Move.canceled -= Move;
        actions.Player.Jump.performed -= JumpInput;
        actions.Player.Fire.performed -= Attack;
        actions.Player.Disable();
    }
    private void OnDestroy() { actions?.Dispose(); }

    protected override void Update()
    {
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
        { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); return; }
        if (!IsAlive || (orderManager != null && orderManager.IsComplete))
        {
            if (!frozen && rigidbody != null)
            { frozen = true; rigidbody.linearVelocity = Vector2.zero; rigidbody.simulated = false; }
            return;
        }
        base.Update();
        if (rigidbody != null && rigidbody.position.y > 9.2f)
        {
            rigidbody.position = new Vector2(rigidbody.position.x, 9.2f);
            rigidbody.linearVelocityY = Mathf.Min(0f, rigidbody.linearVelocityY);
        }
        if (rigidbody != null && rigidbody.position.y < -11f)
        {
            rigidbody.position = new Vector2(0f, -5.5f);
            rigidbody.linearVelocity = Vector2.zero;
            GrantInvulnerability(1f);
        }
        if (Keyboard.current != null && spear != null)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame) spear.DiscardLast();
            if (Keyboard.current.cKey.wasPressedThisFrame) spear.ClearCargo();
        }
    }
    private void Move(InputAction.CallbackContext context) { horizontal_move = context.ReadValue<Vector2>().x; }
    private void JumpInput(InputAction.CallbackContext context) { Jump(); }
    protected override void Jump()
    {
        if (IsAlive && rigidbody != null && (orderManager == null || !orderManager.IsComplete))
            rigidbody.linearVelocityY = jump_force;
    }
    private void Attack(InputAction.CallbackContext context)
    { if (IsAlive && spear != null) spear.Thrust(); }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var enemy = collision.collider.GetComponentInParent<RunningEnemy>();
        if (enemy != null) TakeHit(enemy);
    }
    public override bool TakeHit(CharacterBase source)
    {
        if (!IsAlive || Time.time < invulnerable_until || (orderManager != null && orderManager.IsComplete)) return false;
        Health--;
        GrantInvulnerability(invulnerable_time);
        knockback_until = Time.time + 0.2f;
        float direction = source != null && source.transform.position.x > transform.position.x ? -1f : 1f;
        if (rigidbody != null) rigidbody.linearVelocity = new Vector2(direction * 5f, 4f);
        var flash = GetComponent<HitFlash>();
        if (flash != null) flash.Flash();
        if (orderManager != null) orderManager.SetFeedback(IsAlive
            ? "Body collision! Aim the spear tip at layers from a safe distance."
            : "OUT OF HEALTH. Press R to restart.");
        return true;
    }
}
