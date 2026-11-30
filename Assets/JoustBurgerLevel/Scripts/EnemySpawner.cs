using UnityEngine;
using System.Collections.Generic;
using PrototypeFinalProject;

public class EnemySpawner : MonoBehaviour
{
    public List<GameObject> enemy_prefabs = new List<GameObject>();
    public List<BurgerLayerSO> burger_layers = new List<BurgerLayerSO>();
    public HorizontalWrapArena arena;
    public List<Transform> enemy_spawns = new List<Transform>();
    public float spawn_interval = 4f;
    public int min_layers = 4;
    public int max_layers = 7;
    public int initial_enemies = 3;
    public int max_enemies = 6;
    public OrderManager orderManager;
    private readonly List<RunningEnemy> spawned = new List<RunningEnemy>();
    private float nextSpawn;

    private void Start()
    {
        if (orderManager == null) orderManager = FindAnyObjectByType<OrderManager>();
        for (int i = 0; i < initial_enemies; i++) SpawnEnemy(i);
        nextSpawn = Time.time + spawn_interval;
    }
    private void Update()
    {
        if (orderManager == null || orderManager.IsComplete) return;
        if (Time.time < nextSpawn) return;
        nextSpawn = Time.time + Mathf.Max(0.5f, spawn_interval);
        spawned.RemoveAll(enemy => enemy == null);
        // If a requested ingredient was discarded/depleted, refresh one enemy
        // even at the cap, so the random supply cannot permanently stall the order.
        if (spawned.Count >= max_enemies)
        {
            var order = orderManager.CurrentOrder;
            if (orderManager.DeliveredCount >= order.Count) return;
            LayerType needed = order[orderManager.DeliveredCount].type;
            if (spawned.Exists(enemy => enemy.ContainsLayerType(needed))) return;
            if (spawned.Count > 0) { Destroy(spawned[0].gameObject); spawned.RemoveAt(0); }
        }
        SpawnEnemy(-1);
    }
    private void SpawnEnemy(int initialIndex)
    {
        if (orderManager == null || orderManager.CurrentOrder.Count == 0 ||
            enemy_prefabs.Count == 0 || enemy_spawns.Count == 0) return;
        var prefab = enemy_prefabs[Random.Range(0, enemy_prefabs.Count)];
        var point = enemy_spawns[initialIndex >= 0 ? initialIndex % enemy_spawns.Count : Random.Range(0, enemy_spawns.Count)];
        if (prefab == null || point == null) return;
        var go = Instantiate(prefab, point.position, Quaternion.identity);
        var enemy = go.GetComponent<RunningEnemy>();
        if (enemy == null) { Destroy(go); return; }
        enemy.Init(orderManager.CreateEnemyRecipe(min_layers, max_layers));
        enemy.move_speed = Random.Range(1.7f, 2.6f);
        enemy.orderManager = orderManager;
        var wrap = go.GetComponent<ScreenWrapTarget2D>();
        if (wrap != null) wrap.Arena = arena;
        spawned.Add(enemy);
    }
}
