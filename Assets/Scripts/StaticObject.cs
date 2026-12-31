using UnityEngine;

public enum Faction
{
    Friendly,
    Enemy
}

public class StaticObject : MonoBehaviour
{
    [SerializeField] private string saveID;
    [SerializeField] private Faction faction;
    [SerializeField] private bool Save;
    private bool isSaved = false;

    public void SetFaction(Faction newFaction){
        faction = newFaction;
    }
    public Faction GetFaction(){
        return faction;
    }

    private void Update()
    {
        if (Save && !isSaved)
        {
            SaveStaticObject();
        }
    }
    public void SaveStaticObject()
    {
        Chunk chunk = GetComponentInParent<Chunk>();
        if (chunk == null)
        {
            Debug.LogWarning("StaticObject is not inside a Chunk. Cannot save.");
            return;
        }
        isSaved = true;
        float chunkX = chunk.GetChunkX();
        float chunkY = chunk.GetChunkY();
        Vector3 localPositionInChunk = transform.localPosition;
        Quaternion rotationInChunk = transform.localRotation;
        string name = gameObject.name;
        StaticObjectLoader.Instance.SaveStaticObjectToChunk(chunkX, chunkY, saveID, faction, localPositionInChunk, rotationInChunk, name);
    }
}
