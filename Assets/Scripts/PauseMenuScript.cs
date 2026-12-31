using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuScript : MonoBehaviour
{
    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
    public void SettingsMenu()
    {
        PlayerUIController.Instance.ShowSettingsUI();
    }
    public void ResumeGame()
    {
        PlayerUIController.Instance.OnPauseGame();
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
