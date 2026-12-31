using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SonarScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text ModeText;
    [SerializeField] private Button ModeButton;
    [SerializeField] private SonarObject sonarObject;
    private bool activeSonarOn = false;
    private void Update()
    {
        if (!PowerManager.Instance.IsPowered(PowerCircuit.Sonar) && activeSonarOn)
        {
            activeSonarOn = false;
            ModeText.text = "Passive";
            ModeButton.image.color = Color.green;
            sonarObject.SetSonarActive(activeSonarOn);
        }
    }
    public void ChangeMode()
    {
        if (!PowerManager.Instance.IsPowered(PowerCircuit.Sonar))
        {
            return;
        }
        activeSonarOn = !activeSonarOn;
        ModeText.text = activeSonarOn ? "Active" : "Passive";
        ModeButton.image.color = activeSonarOn ? Color.red : Color.green;
        sonarObject.SetSonarActive(activeSonarOn);
    }
}
