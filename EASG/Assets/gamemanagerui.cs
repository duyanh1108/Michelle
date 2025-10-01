using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameUIManager : MonoBehaviour
{
    public TextMeshProUGUI oxygenText;
    public Transform inventoryPanel;
    public GameObject inventorySlotPrefab; // Assign this in the Inspector

    public Vector2 itemSize = new Vector2(200, 200);
    

    void Update()
    {
        UpdateOxygenUI();
        UpdateInventoryUI();
    }

    void UpdateOxygenUI()
    {
        if (Managers.Player == null) return;

        int oxygen = Managers.Player.oxygen;
        int maxOxygen = Managers.Player.maxOxygen;

        oxygenText.text = $"Oxygen: {oxygen}/{maxOxygen}";
    }

    void UpdateInventoryUI()
    {
        if (Managers.Inventory == null) return;

        // Clear existing items
        foreach (Transform child in inventoryPanel)
        {
            Destroy(child.gameObject);
        }

        List<string> itemList = Managers.Inventory.GetItemList();
        if (itemList.Count == 0)
        {
            return;
        }

        foreach (string item in itemList)
        {
            int count = Managers.Inventory.GetItemCount(item);
            Texture2D tex = Resources.Load<Texture2D>($"Icons/{item}");
            Sprite icon = tex != null ? Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f)) : null;

            CreateInventorySlot(item, icon);
        }
    }

    void CreateInventorySlot(string itemName, Sprite icon)
    {
        GameObject slot = Instantiate(inventorySlotPrefab, inventoryPanel);

        // Set name for clarity
        slot.name = itemName;

        // Set icon image
        Image image = slot.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = icon;
            image.preserveAspect = true;
            image.color = icon != null ? Color.white : new Color(0.2f, 0.2f, 0.2f);
        }
    }

}
