using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    public TextMeshProUGUI dialogueTextComponent;
    public TextMeshProUGUI nameLabelComponent;
    public DialogueLine[] dialogueLines;
    public float textSpeed;

    private int index;

    void Start()
    {
        dialogueTextComponent.text = string.Empty;
        nameLabelComponent.text = string.Empty;
        StartDialogue();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)|| Input.GetKeyDown(KeyCode.C))
        {
            if (dialogueTextComponent.text == dialogueLines[index].dialogueText)
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                dialogueTextComponent.text = dialogueLines[index].dialogueText;
            }
        }
    }

    void StartDialogue()
    {
        index = 0;
        nameLabelComponent.text = dialogueLines[index].speakerName;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        dialogueTextComponent.text = string.Empty;
        foreach (char c in dialogueLines[index].dialogueText.ToCharArray())
        {
            dialogueTextComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < dialogueLines.Length - 1)
        {
            index++;
            nameLabelComponent.text = dialogueLines[index].speakerName;
            StartCoroutine(TypeLine());
        }
        else
        {
            StartCoroutine(LoadMainScene());
        }
    }
    IEnumerator LoadMainScene()
    {
        yield return SceneManager.LoadSceneAsync("Main");
    }
}

// THIS CLASS MUST BE HERE. NOT IN ANOTHER FILE!
[System.Serializable]
public class DialogueLine
{
    public string speakerName;
    [TextArea(3,10)]
    public string dialogueText;
}
