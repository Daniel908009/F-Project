using UnityEngine;
using TMPro;
using System.Collections.Generic;
using UnityEngine.UI;
using System.Diagnostics;

public class RocketryScreen : MonoBehaviour
{
    [SerializeField] private RocketLauncher rocketLauncher;
    [SerializeField] private TMP_InputField TargetInputField;
    [SerializeField] private TMP_InputField RocketTypeInputField;
    [SerializeField] private GameObject Submarine;
    [SerializeField] private MapPanel mapPanel;
    [SerializeField] private Image CanLaunchImage;
    private void Start()
    {
        RocketTypeInputField.text = rocketLauncher.GetCurrentRocketType().Name;
        TargetInputField.text = "None";
    }
    private void Update()
    {
        GameObject currentTarget = rocketLauncher.GetCurrentTarget();
        List<GameObject> enemyBuildings = BuildingManager.Instance.GetEnemyBuildings();
        //UnityEngine.Debug.Log("Enemy buildings count: " + enemyBuildings.Count);
        for (int i = enemyBuildings.Count - 1; i >= 0; i--){
            if (Vector3.Distance(enemyBuildings[i].transform.position, Submarine.transform.position) > mapPanel.GetMapSize())
            {
                enemyBuildings.RemoveAt(i);
            }
        }
        if (currentTarget != null && !enemyBuildings.Contains(currentTarget))
        {
            //Debug.Log(currentTarget.name + " is no longer a valid target. Resetting target.");
            //Debug.Log("enemyBuildings: " + string.Join(", ", enemyBuildings.ConvertAll(b => b.name).ToArray()));
            rocketLauncher.SetTarget(null);
            mapPanel.SetSelectedTarget(null);
            TargetInputField.text = "None";
        }
        //Debug.Log("Image: " + CanLaunchImage.name + ", Color: " + CanLaunchImage.color);
        //Debug.Break();
        if (CanLaunchImage != null && rocketLauncher.CanLaunch())
        {
            CanLaunchImage.color = Color.green;
        }
        else if (CanLaunchImage != null)
        {
            CanLaunchImage.color = Color.red;
        }
    }
    public void ChangeSelectedRocketType(int change)
    {
        if (!PowerManager.Instance.IsPowered(PowerCircuit.Rockets))
        {
            return;
        }
        RocketType[] rocketTypes = rocketLauncher.GetRocketTypes();
        int currentIndex = System.Array.IndexOf(rocketTypes, rocketLauncher.GetCurrentRocketType());
        int newIndex = (currentIndex + change + rocketTypes.Length) % rocketTypes.Length;
        rocketLauncher.SetRocketType(newIndex);
        RocketTypeInputField.text = rocketLauncher.GetCurrentRocketType().Name;
    }
    public void ChangeSelectedTarget(int change)
    {
        if (!PowerManager.Instance.IsPowered(PowerCircuit.Rockets))
        {
            return;
        }
        GameObject currentTarget = rocketLauncher.GetCurrentTarget();
        List<GameObject> Buildings = BuildingManager.Instance.GetEnemyBuildings();
        for (int i = Buildings.Count - 1; i >= 0; i--){
            if (Vector3.Distance(Buildings[i].transform.position, Submarine.transform.position) > mapPanel.GetMapSize())
            {
                Buildings.RemoveAt(i);
            }
        }
        int currentIndex = currentTarget != null ? Buildings.IndexOf(currentTarget) : -1;
        //Debug.Log("Current target index: " + currentIndex);
        int newIndex;
        if (Buildings.Count != 0)
        {
            newIndex = (currentIndex + change + Buildings.Count) % Buildings.Count;
        }
        else
        {
            return;
        }
        //Debug.Log("New target index: " + newIndex);
        //Debug.Log("New target: " + Buildings[newIndex].name);
        rocketLauncher.SetTarget(Buildings[newIndex]);
        mapPanel.SetSelectedTarget(Buildings[newIndex]);
        TargetInputField.text = Buildings[newIndex].name;
        //Debug.Log("Selected target: " + Buildings[newIndex].name);
    }
    public void Fire()
    {
        rocketLauncher.Fire();
    }
}
