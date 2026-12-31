using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics;

public class BuildingManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> friendlyBuildings = new List<GameObject>();
    [SerializeField] private List<GameObject> enemyBuildings = new List<GameObject>();


    public static BuildingManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    public void AddBuilding(StaticObject building)
    {
        if (building != null)
        {
            if (building.GetFaction() == Faction.Friendly)
            {
                if (!friendlyBuildings.Contains(building.gameObject))
                {
                    //Debug.Log("Adding friendly building: " + building.gameObject.name);
                    friendlyBuildings.Add(building.gameObject);
                }
            }
            else if (building.GetFaction() == Faction.Enemy)
            {
                if (!enemyBuildings.Contains(building.gameObject))
                {
                    //Debug.Log("Adding enemy building: " + building.gameObject.name);
                    enemyBuildings.Add(building.gameObject);
                }
            }
        }
    }
    public void RemoveBuilding(StaticObject building)
    {
        //UnityEngine.Debug.LogError("RemoveBuilding called for building: " + building.name);
        if (building != null)
        {
            if (building.GetFaction() == Faction.Friendly)
            {
                if (friendlyBuildings.Contains(building.gameObject))
                {
                    //Debug.Log("Removing friendly building: " + building.gameObject.name);
                    friendlyBuildings.Remove(building.gameObject);
                }
            }
            else if (building.GetFaction() == Faction.Enemy)
            {
                if (enemyBuildings.Contains(building.gameObject))
                {
                    //Debug.Log("Removing enemy building: " + building.gameObject.name);
                    enemyBuildings.Remove(building.gameObject);
                }
            }
        }
    }
    public void RemoveBuildingsFromChunk(GameObject chunk)
    {
        foreach (Transform child in chunk.transform)
        {
            GameObject childObj = child.gameObject;
            friendlyBuildings.Remove(childObj);
            enemyBuildings.Remove(childObj);
        }
    }

    public List<GameObject> GetFriendlyBuildings()
    {
        return new List<GameObject>(friendlyBuildings);
    }
    public List<GameObject> GetEnemyBuildings()
    {
        return new List<GameObject>(enemyBuildings);
    }
}
