using UnityEngine;
using TMPro;

public class KeypadController : MonoBehaviour
{
    public TMP_InputField codeInputField; // drag your input field here
    public GameObject doorObject;         // door GameObject to disable/unlock
    public string correctCode = "15.5";
    public GameObject winCutscene;// change to your desired code

    public void CheckCode()
    {
        Debug.Log($"Entered Code: {codeInputField.text}");
        if (codeInputField.text == correctCode)
        {


            if (winCutscene != null)
                winCutscene.SetActive(true); // or trigger an animation etc.
        }
        else
        {
            Debug.Log("Incorrect Code.");
        }
    }
    void Update()
    {
        if (codeInputField.gameObject.activeInHierarchy && Input.GetKeyDown(KeyCode.Return))
        {
            CheckCode();
        }
    }
}
