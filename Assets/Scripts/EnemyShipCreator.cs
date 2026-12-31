using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


[System.Serializable]
public struct EnemyShipData
{
    public GameObject prefab;
    public string saveID;
    public bool isUnarmed;
}

[System.Serializable]
public struct SimplifiedEnemyShipData
{
    public string saveID;
    public Vector2[] route;
    public Vector2 Position;
    public float Speed;
    public bool isUnarmed;
    public bool isOnLongRoute;
    public int shipID;
}

public class EnemyShipCreator : MonoBehaviour
{
    [SerializeField] private EnemyShipData[] enemyShipData;
    [SerializeField] private int numberOfShipsOnMapAtOnce = 50;
    [SerializeField] private int ofThoseCivilian = 10;
    [SerializeField] private int ofThoseOnLongRoute = 30;

    [SerializeField] private Vector2 LI1;
    [SerializeField] private Vector2 LI2;

    [SerializeField] private float CivilianShipsLeftBarrier = -100000f;
    [SerializeField] private float CivilianShipsRightBarrier = 50000f;
    private List<Vector2> enemyPortLocations;
    [SerializeField] private List<SimplifiedEnemyShipData> simplifiedEnemyShips = new List<SimplifiedEnemyShipData>();
    private float worldWidth;
    private float worldHeight;
    private int shipIDCounter = 1;
    private List<int> spawnedShipIDs = new List<int>();
    public static EnemyShipCreator Instance { get; private set; }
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
    }
    private void Start()
    {
        worldWidth = ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksX();
        worldHeight = ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksZ();
        StaticObjectDataList objectsTemp = new StaticObjectDataList();
        int chunkX = ChunkManager.Instance.GetNumberOfChunksZ();
        int chunkZ = ChunkManager.Instance.GetNumberOfChunksX();
        for (int x = 0; x < chunkX; x++)
        {
            for (int z = 0; z < chunkZ; z++)
            {
                StaticObjectDataList chunkObjects = StaticObjectLoader.Instance.LoadStaticObjectsFromChunkDataReturn(x, z);
                if (chunkObjects?.objects != null)
                {
                    objectsTemp.objects.AddRange(chunkObjects.objects);
                }
            }
        }
        //Debug.LogError(objectsTemp.objects.Count);
        enemyPortLocations = objectsTemp.objects.FindAll(obj => obj.saveID_ == "EnemyPort").ConvertAll(obj => new Vector2(ChunkManager.Instance.GetChunkSize() * (obj.chunkX_-2) + obj.localPositionInChunk_.x, ChunkManager.Instance.GetChunkSize() * (obj.chunkY_-4) + obj.localPositionInChunk_.z));
        for (int i = 0; i < numberOfShipsOnMapAtOnce-ofThoseCivilian-ofThoseOnLongRoute; i++)
        {
            CreateRandomShip(true);
            //Debug.Log("ran1");
        }
        for (int j = 0; j < ofThoseCivilian; j++)
        {
            CreateRandomShip(false);
            //Debug.Log("ran2");
        }
        for (int k = 0; k < ofThoseOnLongRoute; k++)
        {
            CreateRandomShip(true, true);
            //Debug.Log("ran3");
        }
        //Debug.LogError($"Generated {simplifiedEnemyShips.Count} of {numberOfShipsOnMapAtOnce} requested enemy ships.");
    }
    private Vector2 GetRandomEnemyPortLocation(Vector2? positionToAvoid = null)
    {
        int indexOfPositionToAvoid = enemyPortLocations.FindIndex(loc => loc == positionToAvoid);
        int randomIndex;
        do
        {
            randomIndex = Random.Range(0, enemyPortLocations.Count);
        }
        while (randomIndex == indexOfPositionToAvoid);
        //Debug.LogError($"Random Enemy Port Location Count: {enemyPortLocations.Count}");
        return enemyPortLocations[randomIndex];
    }
    private void CreateRandomShip(bool armed, bool longRoute = false, bool startFromPort = false)
    {
        List<EnemyShipData> eligibleShips = new List<EnemyShipData>();
        foreach (EnemyShipData shipData in enemyShipData)
        {
            if (armed && !shipData.isUnarmed || !armed && shipData.isUnarmed)
            {
                eligibleShips.Add(shipData);
            }
        }

        EnemyShipData randomShipData = eligibleShips[Random.Range(0, eligibleShips.Count)];
        FloatingObject floatingObject = randomShipData.prefab.GetComponent<FloatingObject>();
        Vector2 randomPosition = Vector2.zero;
        if (!startFromPort)
            if (!armed || !longRoute)
            {
                int random = Random.Range(0, 2);
                if (random == 0){
                    randomPosition = new Vector2(Random.Range(-worldHeight/2, worldHeight/2), Random.Range(-worldWidth/2, CivilianShipsLeftBarrier));
                }else{
                    int safetyCounter = 100;
                    while (randomPosition.x > -10000 && randomPosition.x < 10000 && randomPosition.y > -10000 && randomPosition.y < 10000 && safetyCounter > 0)
                    {
                        randomPosition = new Vector2(Random.Range(-worldHeight/2, worldHeight/2), Random.Range(CivilianShipsRightBarrier, worldWidth/2));
                        safetyCounter--;
                    }
                    if (safetyCounter <= 0)
                    {
                        int random2 = Random.Range(0, 2);
                        if (random2 == 0)
                            randomPosition = LI1;
                        else
                            randomPosition = LI2;
                    }
                }
            }
            else
            {
                //randomPosition = new Vector2(Random.Range(LI2.x/2, LI1.x/2),Random.Range(LI1.y/2, LI2.y/2));
                int random2 = Random.Range(0, 2);
                if (random2 == 0)
                    randomPosition = new Vector2(Random.Range(LI2.x, LI1.x),LI1.y);
                else
                    randomPosition = new Vector2(Random.Range(LI2.x, LI1.x),LI2.y);
            }
        else
            randomPosition = GetRandomEnemyPortLocation();
        Vector2[] routE;
        if (!longRoute)
        {
            routE = new Vector2[1];
            routE[0] = GetRandomEnemyPortLocation(randomPosition);
        }
        else
        {
            routE = new Vector2[2];
            int random3 = Random.Range(0, 2);
            Vector2 randomP;
            if (random3 == 0)
                randomP = new Vector2(Random.Range(LI2.x, LI1.x),LI1.y);
            else
                randomP = new Vector2(Random.Range(LI2.x, LI1.x),LI2.y);
            routE[0] = randomP;
            routE[1] = GetRandomEnemyPortLocation(randomPosition);
        }
        simplifiedEnemyShips.Add(new SimplifiedEnemyShipData
        {
            saveID = randomShipData.saveID,
            route = routE,
            Position = randomPosition,
            Speed = floatingObject.MaximumSpeed,
            isUnarmed = randomShipData.isUnarmed,
            isOnLongRoute = longRoute,
            shipID = shipIDCounter
        });
        shipIDCounter++;
    }
    private void Update()
    {
        if (simplifiedEnemyShips.Count < numberOfShipsOnMapAtOnce)
        {
            int armedShipsCount = simplifiedEnemyShips.FindAll(ship => !ship.isUnarmed && !ship.isOnLongRoute).Count;
            int civilianShipsCount = simplifiedEnemyShips.FindAll(ship => ship.isUnarmed && !ship.isOnLongRoute).Count;
            int longRouteShipsCount = simplifiedEnemyShips.FindAll(ship => ship.isOnLongRoute).Count;
            if (armedShipsCount < numberOfShipsOnMapAtOnce - ofThoseCivilian - ofThoseOnLongRoute)
            {
                CreateRandomShip(true, startFromPort: true);
            }
            else if (civilianShipsCount < ofThoseCivilian)
            {
                CreateRandomShip(false, startFromPort: true);
            }
            else if (longRouteShipsCount < ofThoseOnLongRoute)
            {
                CreateRandomShip(true, true, startFromPort: true);
            }
        }

        for (int i = simplifiedEnemyShips.Count - 1; i >= 0; i--)
        {
            if (spawnedShipIDs.Contains(simplifiedEnemyShips[i].shipID))
            {
                continue;
            }
            SimplifiedEnemyShipData ship = simplifiedEnemyShips[i];
            if (ship.route.Length > 0)
            {
                Vector2 targetPosition = ship.route[0];
                Vector2 direction = WorldUtils.GetWrappedDirection(ship.Position, targetPosition, worldHeight, worldWidth).normalized;
                ship.Position += direction * ship.Speed * Time.deltaTime;
                Vector2 wrappedPosition = new Vector2(WorldUtils.WrapValue(ship.Position.x, -worldHeight / 2, worldHeight / 2), WorldUtils.WrapValue(ship.Position.y, -worldWidth / 2, worldWidth / 2));
                ship.Position = wrappedPosition;
                if (Vector2.Distance(ship.Position, targetPosition) < ship.Speed * 2)
                {
                    List<Vector2> newRoute = new List<Vector2>(ship.route);
                    newRoute.RemoveAt(0);
                    ship.route = newRoute.ToArray();
                    if (ship.route.Length == 0)
                    {
                        simplifiedEnemyShips.RemoveAt(i);
                        continue;
                    }
                }
            }
            simplifiedEnemyShips[i] = ship;
        }

    }
    public void SpawnedShipID(int shipID)
    {
        spawnedShipIDs.Add(shipID);
    }
    public void DespawnedShipID(int shipID){
        spawnedShipIDs.Remove(shipID);
    }
    public void UpdateSimplifiedEnemyShipData(SimplifiedEnemyShipData updatedData)
    {
        int index = simplifiedEnemyShips.FindIndex(ship => ship.shipID == updatedData.shipID);
        if (index != -1)
        {
            simplifiedEnemyShips[index] = updatedData;
        }
    }
    public void DestroyedShipWithID(int shipID)
    {
        int index = simplifiedEnemyShips.FindIndex(ship => ship.shipID == shipID);
        if (index != -1)
        {
            simplifiedEnemyShips.RemoveAt(index);
        }
    }
    public bool IsShipSpawned(int shipID)
    {
        return spawnedShipIDs.Contains(shipID);
    }
    public List<SimplifiedEnemyShipData> GetSimplifiedEnemyShips()
    {
        return simplifiedEnemyShips;
    }
    public GameObject GetPrefabBySaveID(string saveID)
    {
        foreach (EnemyShipData shipData in enemyShipData)
        {
            if (shipData.saveID == saveID)
            {
                return shipData.prefab;
            }
        }
        return null;
    }
}
