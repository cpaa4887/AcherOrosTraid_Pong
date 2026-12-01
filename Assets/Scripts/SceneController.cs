using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneController : MonoBehaviour
{
    public AudioSource _win;
    public GameObject winPanel;
    public void StartGame()
    {
        
        winPanel.SetActive(true);
        Time.timeScale = 0f;
        _win.Play();
    }
    public void Re_StartGame()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1f;
    }

    public void ExitGame()
    { 
        Application.Quit();
    }
    public void MainMenu()

    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }
}
