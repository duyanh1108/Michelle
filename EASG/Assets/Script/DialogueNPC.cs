using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueNPC : MonoBehaviour
{
    [Header("Dialogue Settings")]
    [SerializeField] private string speakerName;  
    [TextArea(2, 4)]
    [SerializeField] private string[] lines;

    [Header("UI References")]
    [SerializeField] private GameObject dialogueUI;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Typewriter Settings")]
    [SerializeField] private float typingSpeed = 0.03f;

    private int currentIndex = 0;
    private bool isTalking = false;
    private bool isTyping = false;
    private Coroutine typingCoroutine;

    public void Operate()
    {
        if (!isTalking)
        {
            StartDialogue();
        }
        else if (isTyping)
        {
            SkipTyping();
        }
        else
        {
            AdvanceDialogue();
        }
    }

    private void StartDialogue()
    {
        isTalking = true;
        currentIndex = 0;
        dialogueUI.SetActive(true);
        nameText.text = speakerName;  
        ShowLine();
    }

    private void AdvanceDialogue()
    {
        currentIndex++;
        if (currentIndex >= lines.Length)
        {
            EndDialogue();
        }
        else
        {
            ShowLine();
        }
    }

    private void ShowLine()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeLine(lines[currentIndex]));
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in line.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    private void SkipTyping()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        dialogueText.text = lines[currentIndex];
        isTyping = false;
    }

    private void EndDialogue()
    {
        dialogueUI.SetActive(false);
        isTalking = false;
    }
}
