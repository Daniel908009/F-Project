using UnityEngine;
using System.IO;
using System.Collections.Generic;
using System;

[System.Serializable]
public struct StaticObjectData
{
    public GameObject prefab;
    public string saveID;
}
[System.Serializable]
public struct StaticObjectSaveData
{
    public string saveID_;
    public float chunkX_;
    public float chunkY_;
    public Vector3 localPositionInChunk_;
    public Quaternion rotationInChunk_;
}
[System.Serializable]
public class StaticObjectDataList
{
    public List<StaticObjectSaveData> objects = new List<StaticObjectSaveData>();
}
public class StaticObjectLoader : MonoBehaviour
{
    
    [SerializeField] private StaticObjectData[] staticObjects;
    private string worldFolder;

    public static StaticObjectLoader Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        worldFolder = Path.Combine(Application.streamingAssetsPath,"WorldStaticObjects");

        if (!Directory.Exists(worldFolder))
        {
            Directory.CreateDirectory(worldFolder);
        }
    }
    private string GetChunkPath(int x, int y)
    {
        return Path.Combine(worldFolder,$"Chunk_{x}_{y}.json");
    }
    public void SaveStaticObjectToChunk(float chunkX, float chunkY, string saveID, Vector3 localPositionInChunk, Quaternion rotationInChunk)
    {
        //Debug.Log("here");
        string path = GetChunkPath((int)chunkX, (int)chunkY);
        StaticObjectDataList data = new StaticObjectDataList();
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            data = JsonUtility.FromJson<StaticObjectDataList>(json);
        }
        if (data.objects == null)
        {
            data.objects = new List<StaticObjectSaveData>();
        }
        data.objects.Add(new StaticObjectSaveData
        {
            saveID_ = saveID,
            chunkX_ = chunkX,
            chunkY_ = chunkY,
            localPositionInChunk_ = localPositionInChunk,
            rotationInChunk_ = rotationInChunk
        });
        //Debug.Log("all the way here");
        string jsonOutput = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, jsonOutput);
        Debug.Log($"Saved static object with saveID {saveID} to chunk ({chunkX}, {chunkY})");
    }
    public void LoadStaticObjectsFromChunk(float chunkX, float chunkY, GameObject parent)
    {
        string path = GetChunkPath((int)chunkX, (int)chunkY);
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            StaticObjectDataList data = JsonUtility.FromJson<StaticObjectDataList>(json);
            if (data == null || data.objects == null)
            {
                return;
            }
            foreach (var objData in data.objects)
            {
                StaticObjectData staticObjData = System.Array.Find(staticObjects, obj => obj.saveID == objData.saveID_);
                if (staticObjData.prefab != null)
                {
                    GameObject obj = Instantiate(staticObjData.prefab, parent.transform);
                    obj.transform.SetParent(parent.transform, false);
                    obj.transform.localPosition = objData.localPositionInChunk_;
                    obj.transform.localRotation = objData.rotationInChunk_;
                }
                else
                {
                    Debug.LogWarning($"Prefab with saveID {objData.saveID_} not found.");
                }
            }
        }
    }
}
