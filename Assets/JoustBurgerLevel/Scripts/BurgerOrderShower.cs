using UnityEngine;
using System;
using System.Collections.Generic;
public class BurgerOrderShower : MonoBehaviour
{
    public Transform orderShowingPoint;
    public GameObject layerPrefab;
    private List<GameObject> spawnedLayers = new List<GameObject>();

    public void ShowOrder (List<BurgerLayerSO> layers)
    {
        foreach (GameObject instance in spawnedLayers)
        {
            Destroy(instance);
        }
        spawnedLayers.Clear();
        
        float nextY = orderShowingPoint.position.y;

        foreach (BurgerLayerSO layer in layers)
        {
            GameObject spawned_instance = Instantiate(layerPrefab);

            if (spawned_instance.TryGetComponent<BurgerLayerHurtbox>(out BurgerLayerHurtbox layer_box))
            {
                layer_box.layer = layer;
            }
            
            Debug.Log($"BurgerLayer sprite: {layer.sprite}");
            if (spawned_instance.TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer)) {
                spriteRenderer.sprite = layer.sprite;
            }
            BoxCollider2D layerCollider = spawned_instance.GetComponent<BoxCollider2D>();
            float layerHeight = layerCollider != null ? layerCollider.size.y : 0.25f;

            nextY += layerHeight * 0.5f;
            spawned_instance.transform.position = new Vector3(orderShowingPoint.position.x, nextY, 0f);
            nextY += layerHeight * 0.5f;
            spawnedLayers.Add(spawned_instance);
        }
    }
}
