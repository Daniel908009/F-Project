using UnityEngine;
using TMPro;

public class NormalUI : MonoBehaviour
{
    [SerializeField] private TMP_Text TimeScaleText;
    private void Update()
    {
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
