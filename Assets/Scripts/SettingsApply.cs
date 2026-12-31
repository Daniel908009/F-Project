using UnityEngine;
using UnityEngine.Audio;

public class SettingsApply : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    private void Awake()
    {
        int fpsIndex = PlayerPrefs.GetInt("FPSIndex", 1);
        float[] fpsOptions = new float[] { 30f, 60f, 120f, 144f, 240f };
        if (fpsIndex >= 0 && fpsIndex < fpsOptions.Length)
        {
            Application.targetFrameRate = (int)fpsOptions[fpsIndex];
        }
        int resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", 0);
        Resolution[] resolutions = Screen.resolutions;
        if (resolutionIndex >= 0 && resolutionIndex < resolutions.Length)
        {
            Resolution selectedResolution = resolutions[resolutionIndex];
            Screen.SetResolution(selectedResolution.width, selectedResolution.height, Screen.fullScreen);
        }
        int qualityIndex = PlayerPrefs.GetInt("QualityIndex", 0);
        QualitySettings.SetQualityLevel(qualityIndex);
        bool isFullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
        Screen.fullScreen = isFullscreen;
        if (audioMixer == null)
        {
            return;
        }
        ApplyAudioSetting("Master", "MasterVolume");
        ApplyAudioSetting("Explosions", "ExplosionsVolume");
        ApplyAudioSetting("Hatches", "HatchesVolume");
        ApplyAudioSetting("UI and Switches", "UIandSwitchesVolume");
        ApplyAudioSetting("Other SFX", "OtherSFXVolume");
        ApplyAudioSetting("Doors", "DoorsVolume");
    }

    private void ApplyAudioSetting(string mixerParameter, string playerPrefsKey)
    {
        float volume = PlayerPrefs.GetFloat(playerPrefsKey, 1f);
        float decibels = volume <= 0f ? -80f : Mathf.Log10(volume) * 20f;
        audioMixer.SetFloat(mixerParameter, decibels);
    }
}
