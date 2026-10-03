using UnityEngine;

public class Chunk : MonoBehaviour
{
    private float chunkX;
    private float chunkY;
    public void SetChunkCoordinates(float x, float y)
    {
        chunkX = x;
        chunkY = y;
    }
    public float GetChunkX()
    {
        return chunkX;
    }
    public float GetChunkY()
    {
        return chunkY;
    }
}
