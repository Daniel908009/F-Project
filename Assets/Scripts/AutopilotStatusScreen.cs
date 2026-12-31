using UnityEngine;
using UnityEngine.UI;

public class AutopilotStatusScreen : MonoBehaviour
{
    [SerializeField] private Autopilot autopilot;
    [SerializeField] private Image autopilotStatusImage;

    private void Update()
    {
        if (autopilot != null && autopilotStatusImage != null)
        {
            autopilotStatusImage.color = autopilot.GetAutopilotStatus() ? Color.green : Color.red;
        }
    }
}
