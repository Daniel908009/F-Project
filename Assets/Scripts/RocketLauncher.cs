using UnityEngine;

[System.Serializable]
public struct RocketType
{
    public string Name;
    public GameObject Prefab;
    public bool canBeLauchedUnderwater;
}
public class RocketLauncher : MonoBehaviour
{
    [SerializeField] private RocketType[] rocketTypes;
    [SerializeField] private RocketsManager rocketsManager;
    [SerializeField] private Transform launchPoint;
    private int currentRocketTypeIndex = 0;
    private GameObject currentTarget;

    public void SetTarget(GameObject target)
    {
        currentTarget = target;
    }
    public Transform GetLaunchPoint()
    {
        return launchPoint;
    }
    public GameObject GetCurrentTarget()
    {
        return currentTarget;
    }
    public void SetRocketType(int index)
    {
        if (index >= 0 && index < rocketTypes.Length)
        {
            currentRocketTypeIndex = index;
        }
    }
    public RocketType[] GetRocketTypes()
    {
        return rocketTypes;
    }
    public RocketType GetCurrentRocketType()
    {
        return rocketTypes[currentRocketTypeIndex];
    }
    public bool CanLaunch()
    {
        if (!PowerManager.Instance.IsPowered(PowerCircuit.Rockets))
        {
            return false;
        }
        if (currentTarget != null && (GetCurrentRocketType().canBeLauchedUnderwater || WaveScript.Instance.CalculateSpecificPosition(launchPoint.position).y < launchPoint.position.y))
        {
            return true;;
        }
        return false;
    }
    public void Fire()
    {
        if (!CanLaunch())
        {
            return;
        }
        RocketType currentRocketType = rocketTypes[currentRocketTypeIndex];
        GameObject rocketPrefab = currentRocketType.Prefab;
        if (rocketPrefab != null)
        {
            GameObject rocketInstance = Instantiate(rocketPrefab, launchPoint.position, launchPoint.rotation);
            rocketInstance.GetComponent<RocketScript>().SetTarget(currentTarget);
            rocketInstance.SetActive(true);
            rocketsManager.AddRocket(rocketInstance);
        }
    }
}
