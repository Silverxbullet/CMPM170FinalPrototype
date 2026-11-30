using UnityEngine;

public sealed class SpearTipCollector : MonoBehaviour
{
    public BurgerSpear spear;
    private void OnTriggerEnter2D(Collider2D other) { Collect(other); }
    private void OnTriggerStay2D(Collider2D other) { Collect(other); }
    private void Collect(Collider2D other)
    {
        if (isActiveAndEnabled && spear != null)
            spear.TryCollect(other.GetComponent<BurgerLayerHurtbox>());
    }
}
