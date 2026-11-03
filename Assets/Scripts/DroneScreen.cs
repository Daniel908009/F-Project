using UnityEngine;
using TMPro;

public class DroneScreen : MonoBehaviour
{
    [SerializeField] private TMP_InputField distanceInputField;
    [SerializeField] private TMP_Text deployedDronesText;
    private void Start()
    {
        distanceInputField.text = SubDroneControl.Instance.GetDistance().ToString();
    }
    public void ChangeDistance(float change)
    {
        float distance = SubDroneControl.Instance.GetDistance();
        distance += change;
        SubDroneControl.Instance.SetDistance(distance);
        distanceInputField.text = SubDroneControl.Instance.GetDistance().ToString();
    }
    public void DeployAllDrones()
    {
        SubDroneControl.Instance.DeployAllDrones();
    }
    public void RecallAllDrones()
    {
        SubDroneControl.Instance.RecallAllDrones();
    }
    private void Update()
    {
        deployedDronesText.text = "Deployed Drones: " + SubDroneControl.Instance.GetDeployedDronesCount() + "/" + SubDroneControl.Instance.GetNumberOfDrones();
    }
    public void SetDistanceFromInputField()
    {
        if (float.TryParse(distanceInputField.text, out float newDistance))
        {
            SubDroneControl.Instance.SetDistance(newDistance);
            distanceInputField.text = SubDroneControl.Instance.GetDistance().ToString();
        }
        else
        {
            Debug.LogWarning("Invalid distance input: " + distanceInputField.text);
            distanceInputField.text = SubDroneControl.Instance.GetDistance().ToString();
        }
    }
}
