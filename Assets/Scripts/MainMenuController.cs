using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject settingsPanel;

    void Start()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }
    public void StartGame()
    {
        SceneManager.LoadScene("Flashback");
    }
    public void ToggleSettings()
    {
        if (settingsPanel != null)
        {
            bool isOpen = settingsPanel.activeSelf;
            settingsPanel.SetActive(!isOpen);
        }
    }
    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit(); 
    }
}