using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private void Awake()
    {
        bool fullScreen = PlayerPrefs.GetInt("FullScreen", 1) == 1;
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        Screen.fullScreen = fullScreen;
    }
    public void StartGame()
    {
        //SceneManager.LoadScene("GameScene");
        StartCoroutine(LoadGame());
    }
    IEnumerator LoadGame()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("GameScene");
        asyncLoad.allowSceneActivation = false;
        while (!asyncLoad.isDone)
        {
            if (asyncLoad.progress >= 0.9f)
            {
                asyncLoad.allowSceneActivation = true;
            }
            yield return null;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
