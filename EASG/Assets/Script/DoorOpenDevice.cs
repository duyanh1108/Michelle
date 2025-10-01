using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpenDevice : MonoBehaviour
{
    [SerializeField] bool requiresKey = false;             
    [SerializeField] string requiredItem = "Key";          
    [SerializeField] Vector3 dPos;                         
    private bool open;

    public void Operate()
    {
        if (requiresKey)
        {
            if (!Managers.Inventory.HasItem(requiredItem))
            {
                Debug.Log($"[Door] Requires '{requiredItem}' to open.");
                return;
            }
        }

        Vector3 oldPos = transform.position;

        if (open)
        {
            transform.position -= dPos;
        }
        else
        {
            transform.position += dPos;
        }

        open = !open;
        Debug.Log($"[Door] Door {(open ? "opened" : "closed")}. Position: {oldPos} -> {transform.position}");
    }
}
