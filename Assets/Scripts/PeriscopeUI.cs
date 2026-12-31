using UnityEngine;
using TMPro;

public class PeriscopeUI : MonoBehaviour
{
    [SerializeField] private TMP_Text AngleText;
    [SerializeField] private GameObject CameraObject;
    [SerializeField] private TMP_Text TimeScaleText;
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
    }
}
