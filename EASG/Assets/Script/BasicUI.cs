using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BasicUI : MonoBehaviour
{
    void OnGUI()
    {
        int oxygenWidth = 150;
        int oxygenHeight = 30;
        int oxygenX = 10;
        int oxygenY = Screen.height - oxygenHeight - 10;
        int posX = 10;
        int posY = 10;
        int width = 100;
        int height = 30;
        int buffer = 10;

        if (Managers.Player != null)
        {
            int oxygen = Managers.Player.oxygen;
            int maxOxygen = Managers.Player.maxOxygen;
            GUI.Box(new Rect(oxygenX, oxygenY, oxygenWidth, oxygenHeight), $"Oxygen: {oxygen}/{maxOxygen}");
        }

        List<string> itemList = Managers.Inventory.GetItemList();
        if (itemList.Count == 0)
        {
            GUI.Box(new Rect(posX, posY, width, height), "No Items");
            return;
        }

        foreach (string item in itemList)
        {
            int count = Managers.Inventory.GetItemCount(item);
            Texture2D image = Resources.Load<Texture2D>($"Icons/{item}");

            Rect boxRect = new Rect(posX, posY, width, height);

            if (image == null)
            {
                
                GUI.Box(boxRect, $"{item} ({count})");
            }
            else
            {
                

                GUI.Box(boxRect, ""); 
                GUI.DrawTexture(boxRect, image, ScaleMode.ScaleToFit); 
                GUI.Label(boxRect, $"({count})"); 
            }

            posX += width + buffer;
        }
    }
}
