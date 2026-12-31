using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class DockingScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text DockingStatusText;
    [SerializeField] private TMP_Text ButtonText;
    [SerializeField] private TMP_Text PointsText;
    [SerializeField] private Image DockingButtonImage;
    private void Update()
    {
        DockingStatusText.text = PortHandler.Instance.IsDocked() ? "Docked" : "Not Docked";
        ButtonText.text = PortHandler.Instance.IsDocked() ? "Undock" : "Dock";
        if (PortHandler.Instance.CanDock() || PortHandler.Instance.IsDocked())
        {
            DockingButtonImage.color = Color.green;
        }
        else if (PortHandler.Instance.IsInPort() && !PortHandler.Instance.CanDock())
        {
            DockingButtonImage.color = Color.yellow;
        }
        else
        {
            DockingButtonImage.color = Color.red;
        }
        PointsText.text = "Points: " + PointsScript.Instance.GetNumberOfPoints();
    }
    public void ToggleDocking()
    {
        if (PortHandler.Instance.IsInPort())
        {
            PortHandler.Instance.SetDocked(!PortHandler.Instance.IsDocked());
        }
    }
}
