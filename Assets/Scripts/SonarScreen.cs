using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SonarScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text ModeText;
    [SerializeField] private Button ModeButton;
    [SerializeField] private SonarObject sonarObject;
    private bool activeSonarOn = false;
    public void ChangeMode()
    {
        activeSonarOn = !activeSonarOn;
        ModeText.text = activeSonarOn ? "Active" : "Passive";
        ModeButton.image.color = activeSonarOn ? Color.red : Color.green;
        sonarObject.SetSonarActive(activeSonarOn);
    }
}
