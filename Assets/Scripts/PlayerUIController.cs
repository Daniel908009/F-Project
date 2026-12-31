using UnityEngine;

public class PlayerUIController : MonoBehaviour
{
    [SerializeField] private GameObject normalUI;
    [SerializeField] private GameObject periscopeUI;
    [SerializeField] private GameObject cameraUI;
    [SerializeField] private GameObject pauseUI;
    [SerializeField] private GameObject settingsUI;
    [SerializeField] private GameObject gameOverUI;
    private GameObject UIBeforePause;

    public static PlayerUIController Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    private void Start()
    {
        ShowNormalUI();
    }
    public void ShowNormalUI()
    {
        normalUI.SetActive(true);
        periscopeUI.SetActive(false);
        cameraUI.SetActive(false);
        pauseUI.SetActive(false);
        settingsUI.SetActive(false);
        gameOverUI.SetActive(false);
    }
    public void ShowPeriscopeUI()
    {
        normalUI.SetActive(false);
        periscopeUI.SetActive(true);
        cameraUI.SetActive(false);
        pauseUI.SetActive(false);
        settingsUI.SetActive(false);
    }
    public void ShowCameraUI()
    {
        normalUI.SetActive(false);
        periscopeUI.SetActive(false);
        cameraUI.SetActive(true);
        pauseUI.SetActive(false);
        settingsUI.SetActive(false);
    }
    public void ShowPauseUI()
    {
        normalUI.SetActive(false);
        periscopeUI.SetActive(false);
        cameraUI.SetActive(false);
        pauseUI.SetActive(true);
        settingsUI.SetActive(false);
    }
    public void ShowSettingsUI()
    {
        normalUI.SetActive(false);
        periscopeUI.SetActive(false);
        cameraUI.SetActive(false);
        pauseUI.SetActive(false);
        settingsUI.SetActive(true);
    }
    public void ShowGameOverUI()
    {
        normalUI.SetActive(false);
        periscopeUI.SetActive(false);
        cameraUI.SetActive(false);
        pauseUI.SetActive(false);
        settingsUI.SetActive(false);
        gameOverUI.SetActive(true);
    }
    public void OnPauseGame()
    {
        if (pauseUI.activeSelf)
        {
            if (UIBeforePause == normalUI)
            {
                ShowNormalUI();
            }
            else if (UIBeforePause == periscopeUI)
            {
                ShowPeriscopeUI();
            }
            else if (UIBeforePause == cameraUI)
            {
                ShowCameraUI();
            }
            else if (UIBeforePause == gameOverUI)
            {
                ShowGameOverUI();
            }
            TimeControl.Instance.ResumeTime();
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            UIBeforePause = normalUI.activeSelf ? normalUI : periscopeUI.activeSelf ? periscopeUI : cameraUI;
            ShowPauseUI();
            TimeControl.Instance.StopTime();
            Cursor.lockState = CursorLockMode.None;
        }
    }
    public bool IsPaused => pauseUI.activeSelf || settingsUI.activeSelf;
}
