using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDropper : MonoBehaviour
{
    [Header("Drop Settings")]
    [SerializeField] private GameObject itemPrefab;
    [SerializeField] private Vector3 dropOffset = new Vector3(1f, 0f, 0f);

    [Header("Inventory Requirement")]
    [SerializeField] private bool requiresItem = false;
    [SerializeField] private string requiredItem = "Key";  // item needed to activate

    private bool hasDropped = false;

    public void Operate()
    {
        if (hasDropped)
        {
            Debug.Log($"[ItemDropper] Already used.");
            return;
        }

        if (requiresItem)
        {
            if (!Managers.Inventory.HasItem(requiredItem))
            {
                Debug.LogWarning($"[ItemDropper] Requires item: {requiredItem} to drop.");
                return;
            }
        }

        // Drop the item
        if (itemPrefab != null)
        {
            Vector3 spawnPos = transform.position + dropOffset;
            GameObject droppedItem = Instantiate(itemPrefab, spawnPos, Quaternion.identity);
            Debug.Log($"[ItemDropper] Dropped: {itemPrefab.name}");

            // Optional: bounce effect
            Rigidbody2D rb = droppedItem.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 force = new Vector2(Random.Range(-1f, 1f), 5f);
                rb.AddForce(force, ForceMode2D.Impulse);
            }

            hasDropped = true;
        }
        else
        {
            Debug.LogWarning("[ItemDropper] No prefab assigned!");
        }
    }
}
