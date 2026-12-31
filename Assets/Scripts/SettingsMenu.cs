using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
//using UnityEngine.Rendering;

public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider masterSlider;
    [SerializeField] private TMPro.TMP_Text masterVolumePercentageText;
    [SerializeField] private Slider explosionsSlider;
    [SerializeField] private TMPro.TMP_Text explosionsVolumePercentageText;
    [SerializeField] private Slider HatchesSlider;
    [SerializeField] private TMPro.TMP_Text HatchesVolumePercentageText;
    [SerializeField] private Slider UIandSwitchesSlider;
    [SerializeField] private TMPro.TMP_Text UIandSwitchesVolumePercentageText;
    [SerializeField] private Slider otherSFXSlider;
    [SerializeField] private TMPro.TMP_Text otherSFXVolumePercentageText;
    [SerializeField] private Slider doorsSlider;
    [SerializeField] private TMPro.TMP_Text doorsVolumePercentageText;

    [SerializeField] private TMPro.TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMPro.TMP_Dropdown qualityDropdown;
    [SerializeField] private TMPro.TMP_Dropdown fpsDropdown;

    [SerializeField] private Toggle fullscreenToggle;

    [SerializeField] private AudioMixer audioMixer;

    [SerializeField] private GameObject ConfirmationCanvas;
    [SerializeField] private TMPro.TMP_Text confirmationCountdownText;
    
    private float[] fpsOptions = new float[] { 30f, 60f, 120f, 144f, 240f };
    private Resolution oldResolution;
    private bool resCh = false;
    private void Start()
    {
        fpsDropdown.ClearOptions();
        foreach (float fps in fpsOptions)
        {
            fpsDropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(fps.ToString()));
        }
        fpsDropdown.value = PlayerPrefs.GetInt("FPSIndex", 1);
        fpsDropdown.RefreshShownValue();

        resolutionDropdown.ClearOptions();
        Resolution[] resolutions = Screen.resolutions;
        foreach (Resolution resolution in resolutions)
        {
            resolutionDropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(resolution.ToString()));
        }
        resolutionDropdown.value = System.Array.IndexOf(resolutions, Screen.currentResolution);
        resolutionDropdown.RefreshShownValue();

        qualityDropdown.ClearOptions();
        string[] qualityLevels = QualitySettings.names;
        foreach (string qualityLevel in qualityLevels)
        {
            qualityDropdown.options.Add(new TMPro.TMP_Dropdown.OptionData(qualityLevel));
        }
        qualityDropdown.value = PlayerPrefs.GetInt("QualityIndex", 0);
        qualityDropdown.RefreshShownValue();

        fullscreenToggle.isOn = Screen.fullScreen;

        masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        explosionsSlider.value = PlayerPrefs.GetFloat("ExplosionsVolume", 1f);
        HatchesSlider.value = PlayerPrefs.GetFloat("HatchesVolume", 1f);
        UIandSwitchesSlider.value = PlayerPrefs.GetFloat("UIandSwitchesVolume", 1f);
        otherSFXSlider.value = PlayerPrefs.GetFloat("OtherSFXVolume", 1f);
        doorsSlider.value = PlayerPrefs.GetFloat("DoorsVolume", 1f);
        UpdateTexts();
        ConfirmationCanvas.SetActive(false);
    }
    private void UpdateTexts()
    {
        masterVolumePercentageText.text = Mathf.RoundToInt(masterSlider.value * 100).ToString() + "%";
        explosionsVolumePercentageText.text = Mathf.RoundToInt(explosionsSlider.value * 100).ToString() + "%";
        HatchesVolumePercentageText.text = Mathf.RoundToInt(HatchesSlider.value * 100).ToString() + "%";
        UIandSwitchesVolumePercentageText.text = Mathf.RoundToInt(UIandSwitchesSlider.value * 100).ToString() + "%";
        otherSFXVolumePercentageText.text = Mathf.RoundToInt(otherSFXSlider.value * 100).ToString() + "%";
        doorsVolumePercentageText.text = Mathf.RoundToInt(doorsSlider.value * 100).ToString() + "%";
    }
    public void SetMasterVolume()
    {
        float volume = masterSlider.value;
        PlayerPrefs.SetFloat("MasterVolume", volume);
        UpdateTexts();
        audioMixer.SetFloat("Master", Mathf.Log10(volume) * 20);
        PlayerPrefs.Save();
    }
    public void SetExplosionsVolume()
    {
        float volume = explosionsSlider.value;
        PlayerPrefs.SetFloat("ExplosionsVolume", volume);
        UpdateTexts();
        audioMixer.SetFloat("Explosions", ToDecibels(volume));
        PlayerPrefs.Save();
    }
    public void SetHatchesVolume()
    {
        float volume = HatchesSlider.value;
        PlayerPrefs.SetFloat("HatchesVolume", volume);
        UpdateTexts();
        audioMixer.SetFloat("Hatches", ToDecibels(volume));
        PlayerPrefs.Save();
    }
    public void SetUIandSwitchesVolume()
    {
        float volume = UIandSwitchesSlider.value;
        PlayerPrefs.SetFloat("UIandSwitchesVolume", volume);
        UpdateTexts();
        audioMixer.SetFloat("UI and Switches", ToDecibels(volume));
        PlayerPrefs.Save();
    }
    public void SetOtherSFXVolume()
    {
        float volume = otherSFXSlider.value;
        PlayerPrefs.SetFloat("OtherSFXVolume", volume);
        UpdateTexts();
        audioMixer.SetFloat("Other SFX", ToDecibels(volume));
        PlayerPrefs.Save();
    }
    public void SetDoorsVolume()
    {
        float volume = doorsSlider.value;
        PlayerPrefs.SetFloat("DoorsVolume", volume);
        UpdateTexts();
        audioMixer.SetFloat("Doors", ToDecibels(volume));
        PlayerPrefs.Save();
    }
    private float ToDecibels(float linear)
    {
        return Mathf.Log10(linear) * 20f;
    }
    public void SetFPS()
    {
        int fpsIndex = fpsDropdown.value;
        PlayerPrefs.SetInt("FPSIndex", fpsIndex);
        if (fpsIndex >= 0 && fpsIndex < fpsOptions.Length)
        {
            Application.targetFrameRate = (int)fpsOptions[fpsIndex];
        }
        PlayerPrefs.Save();
    }
    private float timeToDisableConfirmationCanvas = 10f;
    public void ShowConfirmationCanvas()
    {
        if (resCh)
        {
            resCh = false;
            return;
        }
        oldResolution = Screen.currentResolution;
        ConfirmationCanvas.SetActive(true);
        timeToDisableConfirmationCanvas = 10f;
        confirmationCountdownText.text = timeToDisableConfirmationCanvas.ToString();
    }
    private void Update()
    {
        /*Debug.LogError("Current Quality Level: " + QualitySettings.names[QualitySettings.GetQualityLevel()]);
        Debug.LogError(GraphicsSettings.currentRenderPipeline.name);
        if (qualityDropdown.value != QualitySettings.GetQualityLevel())
        {
            Debug.LogError("Quality dropdown value does not match current quality level. Updating dropdown.");
        }*/
        if (ConfirmationCanvas.activeInHierarchy)
        {
            //Debug.Log("ConfirmationCanvas is active. Countdown: " + timeToDisableConfirmationCanvas);
            timeToDisableConfirmationCanvas -= Time.unscaledDeltaTime;
            int countdown = Mathf.CeilToInt(timeToDisableConfirmationCanvas);
            confirmationCountdownText.text = countdown.ToString();
            if (countdown <= 0)
            {
                ConfirmationCanvas.SetActive(false);
                resCh = true;
                resolutionDropdown.value = System.Array.IndexOf(Screen.resolutions, oldResolution);
                resolutionDropdown.RefreshShownValue();
            }
        }
    }
    public void SetResolution()
    {
        ConfirmationCanvas.SetActive(false);
        int resolutionIndex = resolutionDropdown.value;
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        Resolution[] resolutions = Screen.resolutions;
        if (resolutionIndex >= 0 && resolutionIndex < resolutions.Length)
        {
            Resolution selectedResolution = resolutions[resolutionIndex];
            Screen.SetResolution(selectedResolution.width, selectedResolution.height, Screen.fullScreen);
        }
        PlayerPrefs.Save();
    }
    public void SetQuality()
    {
        int qualityIndex = qualityDropdown.value;
        PlayerPrefs.SetInt("QualityIndex", qualityIndex);
        QualitySettings.SetQualityLevel(qualityIndex, true);
        PlayerPrefs.Save();
    }
    public void FullscreenToggle()
    {
        bool isFullscreen = fullscreenToggle.isOn;
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
        PlayerPrefs.Save();
    }
    public void BackToPauseMenu()
    {
        PlayerUIController.Instance.ShowPauseUI();
    }
}