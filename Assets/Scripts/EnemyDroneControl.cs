using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public struct DroneStats
{
    public int uniqueID;
    public float UVX;
    public float UVY;
    public Vector2 direction;
    public int assignedChunkX;
    public int assignedChunkY;
}
[System.Serializable]
public struct ActiveDrone
{
    public int uniqueID;
    public int assignedChunkX;
    public int assignedChunkY;
    public GameObject gameObject;
}

public class EnemyDroneControl : MonoBehaviour
{
    private int[][] arrayOfDrones =
    {
        new int[] {1,2,0,0,0,0,1,1},
        new int[] {4,2,0,0,0,3,4,3},
        new int[] {5,4,0,0,1,3,7,4},
        new int[] {2,2,1,1,0,0,2,2},
    };
    [SerializeField] List<DroneStats> droneStats;
    [SerializeField] List<ActiveDrone> activeDrones;
    [SerializeField] private GameObject dronePrefab;
    [SerializeField] private SpotingManager enemySpotingManager;
    [SerializeField] private GameObject Submarine;
    public static EnemyDroneControl Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
        int ID = 0;
        for (int i = 0; i < arrayOfDrones.Length; i++)
        {
            for (int j = 0; j < arrayOfDrones[i].Length; j++)
            {
                for (int k = 0; k < arrayOfDrones[i][j]; k++)
                {
                    DroneStats stats = new DroneStats
                    {
                        uniqueID = ID,
                        UVX = 0.5f,
                        UVY = 0.5f,
                        direction = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f)).normalized,
                        assignedChunkX = i + 1,
                        assignedChunkY = j + 1
                    };
                    droneStats.Add(stats);
                    ID++;
                    //Debug.LogWarning("Initialized Drone ID: " + stats.uniqueID + " | Assigned Chunk: (" + stats.assignedChunkX + ", " + stats.assignedChunkY + ") | Direction: " + stats.direction);
                }
            }
        }
        //Debug.LogWarning("Total drones initialized: " + droneStats.Count);
        //Debug.LogWarning("Matrix at 2,6: " + arrayOfDrones[2][6]);
    }
    private void Update()
    {
        List<Vector2Int> desiredChunksList = ChunkManager.Instance.GetDesiredChunksList();
        //Debug.LogWarning("Desired Chunks List: " + string.Join(", ", desiredChunksList));
        //Debug.Break();
        for (int i = 0; i < droneStats.Count; i++)
        {
            Vector2Int droneChunk = new Vector2Int(droneStats[i].assignedChunkX, droneStats[i].assignedChunkY);
            //Debug.LogWarning("Drone ID: " + droneStats[i].uniqueID + " | Assigned Chunk: " + droneChunk + " | Desired Chunks: " + string.Join(", ", desiredChunksList));
            //Debug.Break();
            if (!desiredChunksList.Contains(droneChunk))
            {
                for (int j = activeDrones.Count - 1; j >= 0; j--)
                {
                    if (activeDrones[j].uniqueID == droneStats[i].uniqueID)
                    {
                        Destroy(activeDrones[j].gameObject);
                        activeDrones.RemoveAt(j);
                        break;
                    }
                }

                DroneStats stats = droneStats[i];
                stats.UVX += stats.direction.x * Time.deltaTime * 0.1f;
                stats.UVY += stats.direction.y * Time.deltaTime * 0.1f;

                if (stats.UVX < 0f || stats.UVX > 1f)
                {
                    if (stats.direction.x < 0f)
                    {
                        stats.direction.x = Random.Range(0.1f, 1f);
                    }
                    else
                    {
                        stats.direction.x = Random.Range(-1f, -0.1f);
                    }
                    stats.UVX = Mathf.Clamp(stats.UVX, 0f, 1f);
                }
                if (stats.UVY < 0f || stats.UVY > 1f)
                {
                    if (stats.direction.y < 0f)
                    {
                        stats.direction.y = Random.Range(0.1f, 1f);
                    }
                    else
                    {
                        stats.direction.y = Random.Range(-1f, -0.1f);
                    }
                    stats.UVY = Mathf.Clamp(stats.UVY, 0f, 1f);
                }

                droneStats[i] = stats;
            }
            else
            {
                bool isActive = false;
                for (int j = 0; j < activeDrones.Count; j++)
                {
                    if (activeDrones[j].uniqueID == droneStats[i].uniqueID)
                    {
                        isActive = true;
                        break;
                    }
                }
                if (!isActive)
                {
                    //Debug.LogError("Spawning new drone with ID: " + droneStats[i].uniqueID + " | Assigned Chunk: (" + droneStats[i].assignedChunkX + ", " + droneStats[i].assignedChunkY + ") | Direction: " + droneStats[i].direction);
                    //Debug.LogWarning("Spawning new drone with ID: " + droneStats[i].uniqueID);
                    GameObject newDrone = Instantiate(dronePrefab);
                    GameObject chunk = ChunkManager.Instance.GetLoadedChunk(new Vector2Int(droneStats[i].assignedChunkX, droneStats[i].assignedChunkY));
                    float remappedUVX = Mathf.Lerp(-1f, 1f, droneStats[i].UVX);
                    float remappedUVY = Mathf.Lerp(-1f, 1f, droneStats[i].UVY);
                    //Debug.LogError("debug: remappedUVX: " + remappedUVX + " | remappedUVY: " + remappedUVY + " | chunk position: " + chunk.transform.position);
                    float x = chunk.transform.position.x + ChunkManager.Instance.GetChunkSize() / 2f + remappedUVX * (ChunkManager.Instance.GetChunkSize() / 2f);
                    float z = chunk.transform.position.z + ChunkManager.Instance.GetChunkSize() / 2f + remappedUVY * (ChunkManager.Instance.GetChunkSize() / 2f);
                    //Debug.LogWarning("Spawning drone at position: (" + x + ", 80, " + z + ") in chunk: " + chunk.name);
                    //Debug.LogWarning("Drone UVX: " + droneStats[i].UVX + " | UVY: " + droneStats[i].UVY + " | Direction: " + droneStats[i].direction);
                    //Debug.LogWarning(droneStats[i].UVX * ChunkManager.Instance.GetChunkSize() + " | " + droneStats[i].UVY * ChunkManager.Instance.GetChunkSize());
                    //Debug.Break();
                    newDrone.transform.position = new Vector3(x, 80f, z);
                    EnemyDrone droneComponent = newDrone.GetComponent<EnemyDrone>();
                    droneComponent.SetPatrol(droneStats[i].direction, chunk);
                    Spotter spotterComponent = newDrone.GetComponent<Spotter>();
                    spotterComponent.Initialize(enemySpotingManager, "Enemy", Submarine);
                    ActiveDrone activeDrone = new ActiveDrone
                    {
                        uniqueID = droneStats[i].uniqueID,
                        assignedChunkX = droneStats[i].assignedChunkX,
                        assignedChunkY = droneStats[i].assignedChunkY,
                        gameObject = newDrone
                    };
                    activeDrones.Add(activeDrone);
                    
                }
                else
                {
                    //droneStats[i].UVX = 
                    //droneStats[i].UVY =
                    //droneStats[i].direction = 
                }
            }
        }
    }
}
