using UnityEngine;
using System.Collections.Generic;

// Screen-space requirement panel; preview ingredients have no physical colliders.
public class BurgerOrderShower : MonoBehaviour
{
    public Transform orderShowingPoint; // retained for branch/Inspector compatibility
    public GameObject layerPrefab;
    public OrderManager manager;
    private readonly List<BurgerLayerSO> shown = new List<BurgerLayerSO>();

    public void ShowOrder(List<BurgerLayerSO> layers)
    {
        shown.Clear();
        if (layers != null) shown.AddRange(layers);
    }
    private void OnGUI()
    {
        if (shown.Count == 0) return;
        if (manager == null) manager = FindAnyObjectByType<OrderManager>();
        Matrix4x4 saved = GUI.matrix;
        float scale = Mathf.Max(0.1f, Mathf.Min(Screen.width / 1280f, Screen.height / 800f));
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);
        float x = Screen.width / scale - 322f;
        int delivered = manager != null ? manager.DeliveredCount : 0;
        var heading = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
        var small = new GUIStyle(GUI.skin.label) { fontSize = 14 };
        GUI.Box(new Rect(x, 18f, 304f, 106f + shown.Count * 31f), "");
        GUI.Label(new Rect(x + 16f, 28f, 280f, 30f), "REQUIRED BURGER", heading);
        GUI.Label(new Rect(x + 16f, 59f, 280f, 25f), "Build from BOTTOM to TOP", small);
        for (int i = shown.Count - 1; i >= 0; i--)
        {
            float y = 88f + (shown.Count - 1 - i) * 31f;
            string marker = i < delivered ? "DONE" : i == delivered ? "NEXT" : "";
            BurgerIngredientStyle.DrawLayer(new Rect(x + 16f, y, 272f, 26f), shown[i],
                (i + 1) + ". " + shown[i].DisplayName + (marker.Length > 0 ? "  [" + marker + "]" : ""));
        }
        GUI.Label(new Rect(x + 16f, 92f + shown.Count * 31f, 280f, 25f),
            "Delivered: " + delivered + " / " + shown.Count, small);
        GUI.matrix = saved;
    }
}
