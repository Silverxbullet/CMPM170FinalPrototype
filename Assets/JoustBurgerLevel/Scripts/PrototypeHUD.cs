using UnityEngine;

public class PrototypeHUD : MonoBehaviour
{
    public PlayerController player;
    public OrderManager orderManager;
    private void Start()
    {
        if (player == null) player = FindAnyObjectByType<PlayerController>();
        if (orderManager == null) orderManager = FindAnyObjectByType<OrderManager>();
    }
    private void OnGUI()
    {
        if (player == null) return;
        Matrix4x4 saved = GUI.matrix;
        float scale = Mathf.Max(0.1f, Mathf.Min(Screen.width / 1280f, Screen.height / 800f));
        float width = Screen.width / scale, height = Screen.height / scale;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * scale);
        var title = new GUIStyle(GUI.skin.label) { fontSize = 21, fontStyle = FontStyle.Bold };
        var text = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = true };
        GUI.Box(new Rect(18f, 18f, 410f, 116f), "");
        GUI.Label(new Rect(32f, 27f, 390f, 30f), "SKEWER & SERVE   |   Health: " + player.Health, title);
        GUI.Label(new Rect(32f, 62f, 380f, 64f),
            "A/D / arrows: move    Space: flap\nMouse: aim    Left click: thrust\nQ: remove last layer    C: clear spear    R: restart", text);

        var spear = player.spear;
        int count = spear != null ? spear.Count : 0;
        float cargoHeight = 72f + Mathf.Max(1, count) * 27f;
        GUI.Box(new Rect(width - 322f, height - cargoHeight - 18f, 304f, cargoHeight), "");
        GUI.Label(new Rect(width - 306f, height - cargoHeight - 10f, 280f, 26f), "SPEAR CARGO  " + count + "/8", title);
        GUI.Label(new Rect(width - 306f, height - cargoHeight + 18f, 280f, 23f), "First collected = first delivered", text);
        for (int i = 0; i < count; i++)
            BurgerIngredientStyle.DrawLayer(new Rect(width - 306f, height - cargoHeight + 47f + i * 27f, 272f, 23f),
                spear.Cargo[i], (i + 1) + ". " + spear.Cargo[i].DisplayName);
        if (count == 0) GUI.Label(new Rect(width - 306f, height - cargoHeight + 46f, 270f, 28f), "Touch an enemy layer with the tip.", text);
        GUI.Box(new Rect(18f, height - 100f, Mathf.Min(850f, width - 360f), 82f), "");
        GUI.Label(new Rect(32f, height - 94f, Mathf.Min(820f, width - 390f), 68f),
            "DELIVER: move your BODY into either green side counter.\n" +
            (orderManager != null ? orderManager.Feedback : "Follow the order in the top right."), text);
        if (!player.IsAlive || (orderManager != null && orderManager.IsComplete))
        {
            var win = new GUIStyle(title) { fontSize = 32, alignment = TextAnchor.MiddleCenter };
            GUI.Box(new Rect(width * 0.5f - 260f, height * 0.5f - 75f, 520f, 150f), "");
            GUI.Label(new Rect(width * 0.5f - 250f, height * 0.5f - 62f, 500f, 65f),
                player.IsAlive ? "BURGER COMPLETE!" : "OUT OF HEALTH", win);
            GUI.Label(new Rect(width * 0.5f - 225f, height * 0.5f + 12f, 450f, 50f),
                "Press R to restart with a new randomized order.", text);
        }
        GUI.matrix = saved;
    }
}
