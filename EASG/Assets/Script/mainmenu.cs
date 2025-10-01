using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject aboutPanel;
    public GameObject pause;
    void Update()
    {
        // If About Panel is active...
        if (aboutPanel != null && aboutPanel.activeSelf)
        {
            // Press ESC key to close
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseAbout();
            }

            // Click anywhere to close
            if (Input.GetMouseButtonDown(0))
            {
                CloseAbout();
            }
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (pause != null)
            {
                pause.SetActive(!pause.activeSelf);
            }
        }
    }

    public void PlayGame()
    {
        Debug.Log("Button Pressed!");
        SceneManager.LoadSceneAsync("intro");
    }

    public void OpenAbout()
    {
        if (aboutPanel != null)
        {
            aboutPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("About Panel is not assigned!");
        }
    }

    public void CloseAbout()
    {
        if (aboutPanel != null)
        {
            aboutPanel.SetActive(false);
        }
    }

    public void ClosePause()
    {
        if (aboutPanel != null)
        {
            pause.SetActive(false);
        }
    }

    public void ResumeGame()
    {
        SceneManager.LoadScene("Main"); 
    }

    public void QuitToMainMenu()
    {
        SceneManager.LoadScene("mainmenu"); 
    }

    public void Restart()
    {
        SceneManager.LoadScene("mainmenu"); 
    }

    public void Credits()
    {
        SceneManager.LoadScene("credits"); 
    }

}
