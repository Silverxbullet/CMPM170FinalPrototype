using UnityEngine;

[CreateAssetMenu(fileName = "BurgerLayer", menuName = "ScriptableObjects/BurgerLayerSO")]
public class BurgerLayerSO : ScriptableObject
{
    public Sprite sprite;
    public LayerType type;
    public new string name;
    [Min(0.1f)] public float height = 0.3f;

    public Color Color => BurgerIngredientStyle.ColorFor(type);
    public string DisplayName => string.IsNullOrWhiteSpace(name) ? type.ToString() : name;

    public void ApplyTo(SpriteRenderer renderer)
    {
        if (renderer == null) return;
        renderer.sprite = sprite;
        renderer.color = Color;
    }
}
