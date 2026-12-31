using UnityEngine;
using System.Collections.Generic;

public struct RecentlyLostObject
{
    public GameObject obj;
    public float timeToForget;
}

public class SpotingManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> spotedObjects = new List<GameObject>();
    [SerializeField] private List<RecentlyLostObject> recentlyLostObjects = new List<RecentlyLostObject>();
    //[SerializeField] private List<GameObject> passiveSpotedObjects = new List<GameObject>();
    [SerializeField] private List<Vector3> notSpawnedPassiveSpotedObjects = new List<Vector3>();
    [SerializeField] private float passiveSpotDistance = 50000f;
    [SerializeField] private GameObject Submarine;
    public bool HasSpottedSubmarine()
    {
        return spotedObjects.Contains(Submarine);
    }
    public void AddSpotedObject(GameObject obj)
    {
        if (recentlyLostObjects.Exists(x => x.obj == obj))
        {
            recentlyLostObjects.RemoveAll(x => x.obj == obj);
        }
        spotedObjects.Add(obj);
        //Debug.Log("Added spoted object: " + obj.name);
    }
    public void RemoveSpotedObject(GameObject obj)
    {
        spotedObjects.Remove(obj);
        if (!spotedObjects.Contains(obj))
        {
            recentlyLostObjects.Add(new RecentlyLostObject { obj = obj, timeToForget = 35f });
        }
        //Debug.Log("Removed spoted object: " + obj.name);
    }
    public List<GameObject> GetSpotedObjects()
    {
        List<GameObject> uniqueSpotedObjects = new List<GameObject>();
        foreach (GameObject spotedObj in spotedObjects)
        {
            if (!uniqueSpotedObjects.Contains(spotedObj))
            {
                uniqueSpotedObjects.Add(spotedObj);
            }
        }
        return uniqueSpotedObjects;
    }
    public List<Vector3> GetPassiveSpotedObjects()
    {
        //List<GameObject> uniquePassiveSpotedObjects = new List<GameObject>();
        //foreach (GameObject passiveSpotedObj in passiveSpotedObjects)
        //{
        //    if (!uniquePassiveSpotedObjects.Contains(passiveSpotedObj))
        //    {
        //        uniquePassiveSpotedObjects.Add(passiveSpotedObj);
        //    }
        //}
        //List<Vector3> passiveSpotedPositions = uniquePassiveSpotedObjects.ConvertAll(obj => obj.transform.position);
        return notSpawnedPassiveSpotedObjects;
    }
    public List<RecentlyLostObject> GetRecentlyLostObjects()
    {
        return recentlyLostObjects;
    }
    private void Update()
    {
        for (int i = spotedObjects.Count - 1; i >= 0; i--)
        {
            if (spotedObjects[i] == null)
            {
                spotedObjects.RemoveAt(i);
            }
        }
        for (int i = recentlyLostObjects.Count - 1; i >= 0; i--)
        {
            RecentlyLostObject lostObj = recentlyLostObjects[i];
            lostObj.timeToForget -= Time.deltaTime;
            if (lostObj.timeToForget <= 0f)
            {
                recentlyLostObjects.RemoveAt(i);
            }
            else
            {
                recentlyLostObjects[i] = lostObj;
            }
        }
        /*FloatingObject[] enemies = EnemyManager.Instance.GetEnemyShipsFloatingObjects();
        foreach (FloatingObject enemy in enemies)
        {
            if (!passiveSpotedObjects.Contains(enemy.gameObject))
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance <= passiveSpotDistance)
                {
                    passiveSpotedObjects.Add(enemy.gameObject);
                }
            }else if (passiveSpotedObjects.Contains(enemy.gameObject))
            {
                float distance = Vector3.Distance(transform.position, enemy.transform.position);
                if (distance > passiveSpotDistance)
                {
                    passiveSpotedObjects.Remove(enemy.gameObject);
                }
            }
        }*/
        List<SimplifiedEnemyShipData> simplifiedShips = EnemyShipCreator.Instance.GetSimplifiedEnemyShips();
        Vector3 offset = FloatingOrigin.Instance.GetOffsetPosition();
        if (Submarine == null)
        {
            return;
        }
        Vector2 submarinePosition = new Vector2(Submarine.transform.position.x + offset.x, Submarine.transform.position.z + offset.z);
        notSpawnedPassiveSpotedObjects.Clear();
        foreach (SimplifiedEnemyShipData ship in simplifiedShips)
        {
            if (!notSpawnedPassiveSpotedObjects.Contains(ship.Position))
            {
                float distance = Vector2.Distance(new Vector2(submarinePosition.x, submarinePosition.y), ship.Position);
                if (distance <= passiveSpotDistance)
                {
                    notSpawnedPassiveSpotedObjects.Add(ship.Position);
                }
            }
        }
    }
}
