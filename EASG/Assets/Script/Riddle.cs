using UnityEngine;
using TMPro;

public class Riddle: MonoBehaviour
{
    [TextArea]
    [SerializeField] private string riddleText;

    [SerializeField] private GameObject textboxUI;
    [SerializeField] private TMP_Text messageText;

    private bool isActive = false;

    public void Operate()
    {
        if (!isActive)
        {
            ShowText();
        }
        else
        {
            CloseText();
        }
    }

    private void ShowText()
    {
        textboxUI.SetActive(true);
        messageText.text = riddleText;
        isActive = true;
    }

    private void CloseText()
    {
        textboxUI.SetActive(false);
        isActive = false;
    }

    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (isActive && other.CompareTag("Player"))
        {
            CloseText();
        }
    }
}
