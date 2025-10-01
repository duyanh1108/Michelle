using UnityEngine;

public class KeypadTrigger : MonoBehaviour
{
    public GameObject keypadUI;

    public void Operate()
    {
        if (keypadUI != null)
        {
            keypadUI.SetActive(true);
            Debug.Log("🔢 Keypad opened!");
        }
        else
        {
            Debug.LogWarning("Keypad UI not assigned!");
        }
    }
}
