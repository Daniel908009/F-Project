using UnityEngine;
using TMPro;

public class CameraUI : MonoBehaviour
{
    [SerializeField] private TMP_Text AngleText;
    [SerializeField] private GameObject CameraObject;
    [SerializeField] private TMP_Text TimeScaleText;

    [SerializeField] private TMP_Text IsManualControlOnText;
    [SerializeField] private TMP_Text subSpeedText;
    [SerializeField] private TMP_Text subTurningSpeedText;
    [SerializeField] private TMP_Text subDepthText;
    private void Update()
    {
        float angle = CameraObject.transform.eulerAngles.y;
        angle -= SubmarineWaves.Instance.GetCurrentYRotation();
        angle = Mathf.Repeat(angle, 360f);
        if (angle == 360f)
        {
            angle = 0f;
        }
        AngleText.text = angle.ToString("F2") + "°";
        float timeScale = Time.timeScale;
        if (timeScale == 1f)
        {
            TimeScaleText.text = "";
        }
        else
        {
            TimeScaleText.text = "Time Scale: " + timeScale.ToString("F2") + "x";
        }
        IsManualControlOnText.text = PlayerCameras.Instance.IsManualOn() ? "Manual Control: ON" : "Manual Control: OFF";
        subSpeedText.text = "Submarine Speed: " + SubmarineWaves.Instance.GetCurrentSpeed().ToString("F2") + " / " + SubmarineWaves.Instance.GetDesiredSpeed().ToString("F2");
        subTurningSpeedText.text = "Submarine Turning Speed: " + SubmarineWaves.Instance.GetCurrentTurning().ToString("F2") + " / " + SubmarineWaves.Instance.GetTurning().ToString("F2");
        subDepthText.text = "Submarine Depth: " + SubmarineWaves.Instance.GetCurrentDepth().ToString("F2") + " / " + SubmarineWaves.Instance.GetDesiredDepth().ToString("F2");
    }
}
