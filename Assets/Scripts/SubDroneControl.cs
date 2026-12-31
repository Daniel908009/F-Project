using UnityEngine;
using System.Collections.Generic;

public class SubDroneControl : MonoBehaviour
{
    private float distance = 500f;
    [SerializeField] private float minDistance = 100f;
    [SerializeField] private float maxDistance = 10000f;
    [SerializeField] private GameObject dronePrefab;
    [SerializeField] private float droneSpawnTime = 4f;
    [SerializeField] private float droneHeight = 30f;
    [SerializeField] private float numberOfDrones = 4;
    [SerializeField] private Transform droneSpawnPoint;
    [SerializeField] private float recallDistance = 10f;
    [SerializeField] private GameObject Submarine;
    [SerializeField] private SpotingManager spotingManager;
    public static SubDroneControl Instance { get; private set; }

    private List<FriendlyDrone> drones = new List<FriendlyDrone>();
    private float spawnTimer = 0f;
    private bool dronesDeployed = false;
    private float angleOffset = 0f;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void SetDistance(float newDistance)
    {
        if (!PowerManager.Instance.IsPowered(PowerCircuit.Drones))
        {
            return;
        }
        if (newDistance < minDistance)
        {
            newDistance = minDistance;
        }
        else if (newDistance > maxDistance)
        {
            newDistance = maxDistance;
        }
        distance = newDistance;
        for (int i = 0; i < drones.Count; i++)
        {
            if (drones[i] != null)
            {
                AssignTargetToDrone(i);
            }
        }
    }
    private void Update()
    {
        spawnTimer += Time.deltaTime;
        // and the drone spawn position is above water
        if (dronesDeployed && spawnTimer >= droneSpawnTime && drones.Count < numberOfDrones && WaveScript.Instance.CalculateWave(droneSpawnPoint.position).y < droneSpawnPoint.position.y)
        {
            GameObject droneObject = Instantiate(dronePrefab, droneSpawnPoint.position, Quaternion.identity);
            FriendlyDrone drone = droneObject.GetComponent<FriendlyDrone>();
            Spotter spotter = droneObject.GetComponent<Spotter>();
            if (spotter != null)
            {
                spotter.Initialize(spotingManager, "Enemy", Submarine);
            }
            drones.Add(drone);
            spawnTimer = 0f;
            for (int i = 0; i < drones.Count; i++)
            {
                if (drones[i] != null)
                {
                    AssignTargetToDrone(i);
                }
            }
        }
        if (dronesDeployed)
        {
            if (!PowerManager.Instance.IsPowered(PowerCircuit.Drones))
            {
                RecallAllDrones();
                return;
            }
            bool allDronesAtTarget = true;
            foreach (FriendlyDrone drone in drones)
            {
                if (drone != null)
                {
                    if (Vector2.Distance(drone.CurrentPosition(), drone.GetTargetPosition()) > 10f)
                    {
                        allDronesAtTarget = false;
                    }
                }
            }
            if (allDronesAtTarget)
            {
                //Debug.Log("All drones are at their target positions.");
                angleOffset += 20f * Time.deltaTime;
                for (int i = 0; i < drones.Count; i++)
                {
                    if (drones[i] != null)
                    {
                        AssignTargetToDrone(i);
                    }
                }
            }
        } else
        {
            foreach (FriendlyDrone drone in drones)
            {
                if (drone != null)
                {
                    if (Vector2.Distance(new Vector2(drone.transform.position.x, drone.transform.position.z), new Vector2(droneSpawnPoint.position.x, droneSpawnPoint.position.z)) < recallDistance)
                    {
                        drones.Remove(drone);
                        Destroy(drone.gameObject);
                        break;
                    }
                }
            }
        }
    }
    private void AssignTargetToDrone(int index)
    {
        float angle = angleOffset + 360f / numberOfDrones * index;
        //Debug.Log("Assigning target to drone " + index + ": angle = " + angle + ", distance = " + distance);
        float radianAngle = angle * Mathf.Deg2Rad;
        Vector2 targetPosition = new Vector2(
            Submarine.transform.position.x + distance * Mathf.Cos(radianAngle),
            Submarine.transform.position.z + distance * Mathf.Sin(radianAngle)
        );
        targetPosition += new Vector2(FloatingOrigin.Instance.GetOffsetPosition().x, FloatingOrigin.Instance.GetOffsetPosition().z);
        //targetPosition += new Vector2(Submarine.transform.position.x, Submarine.transform.position.z);
        drones[index].SetTargetPosition(targetPosition);
        drones[index].SetHeight(droneHeight);
    }
    public float GetDistance()
    {
        //Debug.Log("Getting distance: " + distance);
        return distance;
    }
    public void DeployAllDrones()
    {
        if (!PowerManager.Instance.IsPowered(PowerCircuit.Drones) || WaveScript.Instance.CalculateWave(droneSpawnPoint.position).y > droneSpawnPoint.position.y)
        {
            return;
        }
        dronesDeployed = true;
    }
    public void RecallAllDrones()
    {
        if (!PowerManager.Instance.IsPowered(PowerCircuit.Drones) || WaveScript.Instance.CalculateWave(droneSpawnPoint.position).y > droneSpawnPoint.position.y)
        {
            return;
        }
        dronesDeployed = false;
        foreach (FriendlyDrone drone in drones)
        {
            if (drone != null)
            {
                Vector2 targetPos = new Vector2(droneSpawnPoint.position.x, droneSpawnPoint.position.z);
                targetPos += new Vector2(FloatingOrigin.Instance.GetOffsetPosition().x, FloatingOrigin.Instance.GetOffsetPosition().z);
                drone.SetTargetPosition(targetPos);
                drone.SetHeight(30f);
            }
        }
    }
    public int GetDeployedDronesCount()
    {
        return drones.Count;
    }
    public int GetNumberOfDrones()
    {
        return (int)numberOfDrones;
    }
    public List<GameObject> GetDrones()
    {
        List<GameObject> droneObjects = new List<GameObject>();
        foreach (FriendlyDrone drone in drones)
        {
            if (drone != null)
            {
                droneObjects.Add(drone.gameObject);
            }
        }
        return droneObjects;
    }
}
