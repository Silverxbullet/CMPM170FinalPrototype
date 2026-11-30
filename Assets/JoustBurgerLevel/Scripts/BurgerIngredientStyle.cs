using UnityEngine;

public static class BurgerIngredientStyle
{
    public static Color ColorFor(LayerType type)
    {
        switch (type)
        {
            case LayerType.LETTUCE: return new Color(0.28f, 0.8f, 0.23f);
            case LayerType.CHEESE: return new Color(1f, 0.84f, 0.12f);
            case LayerType.PATTY: return new Color(0.46f, 0.25f, 0.12f);
            case LayerType.ONION: return new Color(0.72f, 0.35f, 0.9f);
            case LayerType.TOMATO: return new Color(0.96f, 0.22f, 0.19f);
            default: return new Color(0.88f, 0.65f, 0.37f);
        }
    }

    public static void DrawLayer(Rect rect, BurgerLayerSO layer, string label)
    {
        Color previous = GUI.color;
        GUI.color = layer != null ? layer.Color : Color.gray;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
        var text = new GUIStyle(GUI.skin.label) { fontSize = 15, fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter };
        text.normal.textColor = layer != null && layer.type == LayerType.PATTY ? Color.white : Color.black;
        GUI.Label(rect, label, text);
    }
}
