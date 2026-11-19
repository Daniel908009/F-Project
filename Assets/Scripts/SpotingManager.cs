using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public struct SoundObject
{
    public GameObject obj;
    public float offsetAngleLeft;
    public float offsetAngleRight;
}

public struct RecentlyLostObject
{
    public GameObject obj;
    public float timeToForget;
}

public class SpotingManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> spotedObjects = new List<GameObject>();
    [SerializeField] private List<RecentlyLostObject> recentlyLostObjects = new List<RecentlyLostObject>();
    [SerializeField] private List<SoundObject> soundObjects = new List<SoundObject>();
    public void AddSoundObject(GameObject obj, float offsetAngleLeft, float offsetAngleRight)
    {
        SoundObject soundObj = new SoundObject
        {
            obj = obj,
            offsetAngleLeft = offsetAngleLeft,
            offsetAngleRight = offsetAngleRight
        };
        soundObjects.Add(soundObj);
    }
    public void RemoveSoundObject(GameObject obj)
    {
        soundObjects.RemoveAll(x => x.obj == obj);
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
    public List<RecentlyLostObject> GetRecentlyLostObjects()
    {
        return recentlyLostObjects;
    }
    public List<SoundObject> GetSoundObjects()
    {
        List<SoundObject> uniqueSoundObjects = new List<SoundObject>();
        foreach (SoundObject soundObj in soundObjects)
        {
            if (!uniqueSoundObjects.Exists(x => x.obj == soundObj.obj))
            {
                uniqueSoundObjects.Add(soundObj);
            }
        }
        return uniqueSoundObjects;
    }
    private void Update()
    {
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
    }
}
