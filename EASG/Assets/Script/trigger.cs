using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    public GameObject alertPanel; // Assign this in the Inspector
    public string alertMessage;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!triggered && other.CompareTag("Player"))
        {
            triggered = true;
            alertPanel.SetActive(true);

            var text = alertPanel.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            if (text != null)
                text.text = alertMessage;

            // Optional: auto-hide after 3 seconds
            Invoke("HidePanel", 10f);
        }
    }

    private void HidePanel()
    {
        alertPanel.SetActive(false);
    }
}
