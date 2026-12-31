using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;

public class EnemyManager : MonoBehaviour
{
    private const float SpawnSearchStep = 50f;
    private const int SpawnSearchRings = 40;
    private static readonly Vector2[] SpawnSearchDirections =
    {
        Vector2.right,
        new Vector2(1f, 1f).normalized,
        Vector2.up,
        new Vector2(-1f, 1f).normalized,
        Vector2.left,
        new Vector2(-1f, -1f).normalized,
        Vector2.down,
        new Vector2(1f, -1f).normalized
    };

    [SerializeField] private EnemyShip[] enemyShips;
    [SerializeField] private float spawningRange = 55000f;
    [SerializeField] private float despawningRange = 60000f;
    [SerializeField] private GameObject submarine;
    [SerializeField] private SpotingManager spottingManager;

    public static EnemyManager Instance { get; private set; }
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

    public EnemyShip[] GetEnemyShips()
    {
        return enemyShips;
    }
    public FloatingObject[] GetEnemyShipsFloatingObjects()
    {
        FloatingObject[] floatingObjects = new FloatingObject[enemyShips.Length];
        for (int i = 0; i < enemyShips.Length; i++)
        {
            floatingObjects[i] = enemyShips[i].GetComponent<FloatingObject>();
        }
        return floatingObjects;
    }
    public void RemoveEnemyShip(EnemyShip ship)
    {
        int index = System.Array.IndexOf(enemyShips, ship);
        if (index >= 0)
        {
            EnemyShip[] newArray = new EnemyShip[enemyShips.Length - 1];
            for (int i = 0, j = 0; i < enemyShips.Length; i++)
            {
                if (i != index)
                {
                    newArray[j++] = enemyShips[i];
                }
            }
            enemyShips = newArray;
        }
    }
    public void AddEnemyShip(EnemyShip ship)
    {
        EnemyShip[] newArray = new EnemyShip[enemyShips.Length + 1];
        for (int i = 0; i < enemyShips.Length; i++)
        {
            newArray[i] = enemyShips[i];
        }
        newArray[enemyShips.Length] = ship;
        enemyShips = newArray;
    }

    private void Update()
    {
        SimplifiedEnemyShipData[] simplifiedShips = EnemyShipCreator.Instance.GetSimplifiedEnemyShips().ToArray();
        Vector3 offset = FloatingOrigin.Instance.GetOffsetPosition();
        if (submarine == null)
        {
            return;
        }
        Vector2 submarinePosition = new Vector2(submarine.transform.position.x + offset.x, submarine.transform.position.z + offset.z);
        for (int i = 0; i < simplifiedShips.Length; i++)
        {
            SimplifiedEnemyShipData ship = simplifiedShips[i];
            float distanceToSubmarine = Vector2.Distance(ship.Position, submarinePosition);
            if (distanceToSubmarine < spawningRange && !EnemyShipCreator.Instance.IsShipSpawned(ship.shipID))
            {
                GameObject prefab = EnemyShipCreator.Instance.GetPrefabBySaveID(ship.saveID);
                EnemyShip prefabShip = prefab != null ? prefab.GetComponent<EnemyShip>() : null;
                if (prefabShip == null)
                {
                    Debug.LogError($"Cannot spawn enemy ship {ship.shipID}: prefab '{ship.saveID}' is missing or has no EnemyShip component.");
                    continue;
                }

                Quaternion spawnRotation = GetShipRotation(ship);
                Vector3 spawnPosition = new Vector3(
                    ship.Position.x - offset.x,
                    WaveScript.Instance.CalculateWave(new Vector3(ship.Position.x - offset.x, 0f, ship.Position.y - offset.z)).y - prefabShip.SpawnFloatOffset,
                    ship.Position.y - offset.z);

                if (!TryFindClearSpawnPosition(spawnPosition, prefabShip.SpawnCheckSize, spawnRotation, out Vector3 clearPosition))
                {
                    Debug.LogWarning($"Could not find a clear spawn position for enemy ship {ship.shipID}; it will be retried.");
                    continue;
                }

                GameObject spawnedObject = Instantiate(prefab, clearPosition, spawnRotation);
                EnemyShip spawnedShip = spawnedObject.GetComponent<EnemyShip>();
                ship.Position = new Vector2(clearPosition.x + offset.x, clearPosition.z + offset.z);
                spawnedShip.Initialize(ship, spottingManager);
                spawnedObject.GetComponent<Autopilot>()?.SetTargetPositions(ship.route);
                AddEnemyShip(spawnedShip);
                EnemyShipCreator.Instance.UpdateSimplifiedEnemyShipData(ship);
                EnemyShipCreator.Instance.SpawnedShipID(ship.shipID);
                Spotter[] spotters = spawnedObject.GetComponentsInChildren<Spotter>();
                foreach (Spotter spotter in spotters)
                {
                    spotter.Initialize(spottingManager, "Allied", submarine);
                }
                SonarObject sonarObject = spawnedObject.GetComponentInChildren<SonarObject>();
                if (sonarObject != null)
                {
                    sonarObject.Initialize(spottingManager, spawnedObject);
                }
                EnemyTorpedoLauncher torpedoLauncher = spawnedObject.GetComponentInChildren<EnemyTorpedoLauncher>();
                if (torpedoLauncher != null)
                {
                    torpedoLauncher.Initialize(spottingManager);
                }
            } else
            {
                // updating the position of the ship in the simplified data if it is already spawned
                if (EnemyShipCreator.Instance.IsShipSpawned(ship.shipID))
                {
                    EnemyShip spawnedShip = null;
                    foreach (EnemyShip enemyShip in enemyShips)
                    {
                        if (enemyShip.GetSimplifiedData().shipID == ship.shipID)
                        {
                            spawnedShip = enemyShip;
                            break;
                        }
                    }
                    if (spawnedShip != null)
                    {
                        Vector3 currentPosition = spawnedShip.transform.position + offset;
                        ship.Position = new Vector2(currentPosition.x, currentPosition.z);
                        // updating the route using the autopilots targets
                        Autopilot autopilot = spawnedShip.GetComponent<Autopilot>();
                        if (autopilot != null)
                        {
                            List<Vector2> newRoute = new List<Vector2>(autopilot.GetAllTargetPositions());
                            ship.route = newRoute.ToArray();
                        }
                        EnemyShipCreator.Instance.UpdateSimplifiedEnemyShipData(ship);
                    }
                }
            }
        }
        for (int i = 0; i < enemyShips.Length; i++)
        {
            EnemyShip ship = enemyShips[i];
            Vector3 shipPosition = new Vector3(ship.transform.position.x + offset.x, ship.transform.position.y, ship.transform.position.z + offset.z);
            float distanceToSubmarine = Vector2.Distance(new Vector2(shipPosition.x, shipPosition.z), submarinePosition);
            if (distanceToSubmarine > despawningRange && EnemyShipCreator.Instance.IsShipSpawned(ship.GetSimplifiedData().shipID))
            {
                EnemyShipCreator.Instance.DespawnedShipID(ship.GetSimplifiedData().shipID);
                for (int j = 0; j < enemyShips.Length; j++)
                {
                    if (enemyShips[j] == ship)
                    {
                        RemoveEnemyShip(ship);
                        break;
                    }
                }
                Destroy(ship.gameObject);
                Debug.LogWarning("Despawning ship with ID: " + ship.GetSimplifiedData().shipID);
            }
        }
        if (spottingManager.HasSpottedSubmarine())
        {
            EnemyShip closestArmedShip = null;
            float closestDistance = float.MaxValue;
            foreach (EnemyShip ship in enemyShips)
            {
                if (!ship.GetSimplifiedData().isUnarmed)
                {
                    float distance = Vector3.Distance(ship.transform.position, submarine.transform.position);
                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestArmedShip = ship;
                    }
                }
            }
            if (closestArmedShip != null)
            {
                Vector3 targetPosition = submarine.transform.position + offset;
                Autopilot autopilot = closestArmedShip.GetComponent<Autopilot>();
                if (autopilot != null)
                {
                    List<Vector2> newTargetPositions = new List<Vector2> { new Vector2(targetPosition.x + offset.x, targetPosition.z + offset.z) };
                    Vector2[] targets = autopilot.GetAllTargetPositions();
                    for (int i = 0; i < targets.Length; i++)
                    {
                        if (Vector2.Distance(targets[i], newTargetPositions[0]) > 1000f)
                        {
                            newTargetPositions.Add(targets[i]);
                        }
                    }
                    autopilot.SetTargetPositions(newTargetPositions.ToArray());
                    if (!closestArmedShip.IsSonarActive())
                        closestArmedShip.EnableSonar();
                    //Debug.Log("Closest armed ship with ID " + closestArmedShip.GetSimplifiedData().shipID + " is pursuing the submarine at position: " + targetPosition);
                }
            }
            else
            {
                Debug.LogWarning("No armed enemy ships available to pursue.");
            }
        }
    }

    private static Quaternion GetShipRotation(SimplifiedEnemyShipData ship)
    {
        if (ship.route == null || ship.route.Length == 0)
        {
            return Quaternion.identity;
        }

        float worldWidth = ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksX();
        float worldHeight = ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksZ();
        Vector2 direction = WorldUtils.GetWrappedDirection(ship.Position, ship.route[0], worldHeight, worldWidth);
        Vector3 forward = new Vector3(direction.x, 0f, direction.y);
        return forward.sqrMagnitude > 0.001f ? Quaternion.LookRotation(forward) : Quaternion.identity;
    }

    private static bool TryFindClearSpawnPosition(Vector3 desiredPosition, Vector3 shipSize, Quaternion rotation, out Vector3 clearPosition)
    {
        Vector3 halfExtents = shipSize * 0.5f + Vector3.one * 2f;
        int collisionMask = ~LayerMask.GetMask("Water");

        if (IsSpawnPositionClear(desiredPosition, halfExtents, rotation, collisionMask))
        {
            clearPosition = desiredPosition;
            return true;
        }

        for (int ring = 1; ring <= SpawnSearchRings; ring++)
        {
            float distance = ring * SpawnSearchStep;
            foreach (Vector2 direction in SpawnSearchDirections)
            {
                Vector3 candidate = desiredPosition + new Vector3(direction.x * distance, 0f, direction.y * distance);
                if (IsSpawnPositionClear(candidate, halfExtents, rotation, collisionMask))
                {
                    clearPosition = candidate;
                    return true;
                }
            }
        }

        clearPosition = desiredPosition;
        return false;
    }

    private static bool IsSpawnPositionClear(Vector3 position, Vector3 halfExtents, Quaternion rotation, int collisionMask)
    {
        return Physics.OverlapBox(position, halfExtents, rotation, collisionMask, QueryTriggerInteraction.Ignore).Length == 0;
    }
}