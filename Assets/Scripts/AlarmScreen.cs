using UnityEngine;
using UnityEngine.UI;

public class AlarmScreen : MonoBehaviour
{
    [SerializeField] private Image HitImage;
    [SerializeField] private Image SpotImage;
    [SerializeField] private Color alarmOffColor;
    [SerializeField] private Color alarmOnBlinkColor;
    [SerializeField] private Color alarmOnColor;
    [SerializeField] private SpotingManager spottingManager;
    [SerializeField] private Button spotAlarmSilenceButton;

    [SerializeField] private Color AlarmSilenceButtonActiveColor = Color.red;
    [SerializeField] private Color AlarmSilenceButtonInactiveColor = Color.white;

    [SerializeField] private float alarmBlinkInterval = 0.5f;

    [SerializeField] private AudioSource hitAlarmAudioSource;
    [SerializeField] private AudioSource spotAlarmAudioSource;

    private bool isSpotAlarmSilenced = false;

    private bool isHitAlarmActive = false;
    private bool isSpotAlarmActive = false;
    private void Start()
    {
        UpdateSpotAlarmSilenceButtonColor();
        HitImage.color = alarmOffColor;
        SpotImage.color = alarmOffColor;
    }
    private void UpdateSpotAlarmSilenceButtonColor()
    {
        ColorBlock colorBlock = spotAlarmSilenceButton.colors;
        colorBlock.normalColor = isSpotAlarmSilenced ? AlarmSilenceButtonActiveColor : AlarmSilenceButtonInactiveColor;
        spotAlarmSilenceButton.colors = colorBlock;
    }
    public void ToggleHitAlarmSilence()
    {
        DeactivateHitAlarm();
    }
    public void ToggleSpotAlarmSilence()
    {
        isSpotAlarmSilenced = !isSpotAlarmSilenced;
        UpdateSpotAlarmSilenceButtonColor();
        if (isSpotAlarmSilenced)
            spotAlarmAudioSource.Stop();
        else if (isSpotAlarmActive && SpotImage.IsActive())
            spotAlarmAudioSource.Play();
    }

    private void Update()
    {
        hitAlarmAudioSource.pitch = TimeControl.Instance.GetTimeScale();
        spotAlarmAudioSource.pitch = TimeControl.Instance.GetTimeScale();
        if (spottingManager.HasSpottedSubmarine())
        {
            ActivateSpotAlarm();
            if (!isSpotAlarmSilenced && !spotAlarmAudioSource.isPlaying)
            {
                if(SpotImage.IsActive())
                    spotAlarmAudioSource.Play();
            }
        }
        else
        {
            DeactivateSpotAlarm();
        }
    }
    public void ActivateHitAlarm()
    {
        //Debug.LogError("ActivateHitAlarm called");
        if (!isHitAlarmActive)
        {
            isHitAlarmActive = true;
            if (HitImage.IsActive())
                hitAlarmAudioSource.Play();
            StartCoroutine(BlinkAlarm(HitImage));
        }
    }
    public void DeactivateHitAlarm()
    {
        isHitAlarmActive = false;
        HitImage.color = alarmOffColor;
        hitAlarmAudioSource.Stop();
    }
    public void DeactivateSpotAlarm()
    {
        spotAlarmAudioSource.Stop();
        isSpotAlarmActive = false;
    }
    public void ActivateSpotAlarm()
    {
        if (!isSpotAlarmActive)
        {
            isSpotAlarmActive = true;
            if (!isSpotAlarmSilenced && SpotImage.IsActive())
                spotAlarmAudioSource.Play();
            StartCoroutine(BlinkAlarm(SpotImage));
        }
    }
    private System.Collections.IEnumerator BlinkAlarm(Image alarmImage)
    {
        while ((alarmImage == HitImage && isHitAlarmActive) || (alarmImage == SpotImage && isSpotAlarmActive))
        {
            alarmImage.color = alarmOnBlinkColor;
            yield return new WaitForSeconds(alarmBlinkInterval);
            if ((alarmImage == SpotImage && isSpotAlarmActive) || (alarmImage == HitImage && isHitAlarmActive))
                alarmImage.color = alarmOnColor;
            yield return new WaitForSeconds(alarmBlinkInterval);
        }
        alarmImage.color = alarmOffColor;
    }
}