using UnityEngine;

public enum LayerType
{
    TOP_BUN,
    BOTTOM_BUN,
    PATTY
}

[CreateAssetMenu(fileName = "BurgerLayer", menuName = "ScriptableObjects/BurgerLayerSO")]
public class BurgerLayerSO : ScriptableObject
{
    public Sprite sprite;
    public LayerType type;
    public new string name;
}
