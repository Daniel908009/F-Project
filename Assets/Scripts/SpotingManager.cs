using UnityEngine;
using System.Collections.Generic;

public class SpotingManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> spotedObjects = new List<GameObject>();
    
    public void AddSpotedObject(GameObject obj)
    {
        spotedObjects.Add(obj);
        //Debug.Log("Added spoted object: " + obj.name);
    }
    public void RemoveSpotedObject(GameObject obj)
    {
        spotedObjects.Remove(obj);
        //Debug.Log("Removed spoted object: " + obj.name);
    }
    public List<GameObject> GetSpotedObjects()
    {
        List<GameObject> uniqueSpotedObjects = new List<GameObject>();
        foreach (GameObject obj in spotedObjects)
        {
            if (!uniqueSpotedObjects.Contains(obj))
            {
                uniqueSpotedObjects.Add(obj);
            }
        }
        return uniqueSpotedObjects;
    }
    //private void Update()
    //{
    //    Debug.Log("Spoted objects: " + spotedObjects.Count);
    //    Debug.Log("Unique spoted objects: " + GetSpotedObjects().Count);
    //}
}
