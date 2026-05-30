using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Oyun Sonu Panelleri")]
    public GameObject winPaneli; 
    public void OyunuKazan()
    {
        Time.timeScale = 0f; 
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;

        if (winPaneli != null)
        {
            winPaneli.SetActive(true);
        }
        Debug.Log("Tebrikler, oyunu kazandın!");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AnaMenuyeDon()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("AnaMenu");
    }
}