using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
//using System.Diagnostics;
using System.Threading.Tasks;

public class ChunkManager : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float chunkSize = 50000f;
    [SerializeField] private int numberOfChunksX = 4;
    [SerializeField] private int numberOfChunksZ = 8;
    [SerializeField] private GameObject chunkPrefab;
    [SerializeField] private TerrainLayer sandLayer;
    [SerializeField] private TerrainLayer snowLayer;
    [SerializeField] private TerrainLayer rockLayer;
    [SerializeField] private TerrainLayer grassLayer;
    [SerializeField] private TerrainLayer grassXrockLayer;
    [SerializeField] private float sandHeight;
    [SerializeField] private float grassHeight;
    [SerializeField] private float grassXrockHeight;
    [SerializeField] private float snowHeight;
    [SerializeField] private float stoneSlopeThreshold;
    [SerializeField] private float equatorSnowTreshold;
    [SerializeField] private Material material;
    [SerializeField] private PhysicsMaterial physicMaterial;
    [SerializeField] private int resolution = 257;
    [SerializeField] private float chunkHeight = 5000f;
    [SerializeField] private float chunkHeightOffset = -76f;
    [SerializeField] private Material waterMaterial;

    private int playerChunkX = int.MaxValue;
    private int playerChunkZ = int.MaxValue;
    private List<Vector2Int> desiredChunksList = new List<Vector2Int>();
    private int chunkOffsetX = 0;
    private int chunkOffsetZ = 0;
    private Dictionary<Vector2Int, GameObject> loadedChunks = new Dictionary<Vector2Int, GameObject>();
    private Dictionary<Vector2Int, Texture2D> depthTextureCache= new Dictionary<Vector2Int, Texture2D>();
    private Texture2D combined;
    private List<KeyValuePair<Vector2Int, float>> chunks = new List<KeyValuePair<Vector2Int, float>>();
    public static ChunkManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        chunkOffsetX = numberOfChunksX / 2;
        chunkOffsetZ = numberOfChunksZ / 2;
    }
    private void Start()
    {
        combined = new Texture2D(
            8192,
            8192,
            TextureFormat.R16,
            false,
            true
        );

        combined.filterMode = FilterMode.Bilinear;
        combined.wrapMode = TextureWrapMode.Clamp;
        waterMaterial.SetFloat("_ChunkSize", chunkSize);
    }
    //private float lowestWorldZ = float.MaxValue;
    //private float maxZ = float.MinValue;
    private void Update()
    {
        int newPlayerChunkX = -Mathf.RoundToInt((FloatingOrigin.Instance.GetOffsetPosition().z + player.position.z) / chunkSize);
        int newPlayerChunkZ = Mathf.RoundToInt((FloatingOrigin.Instance.GetOffsetPosition().x + player.position.x) / chunkSize);

        if (newPlayerChunkX != playerChunkX || newPlayerChunkZ != playerChunkZ)
        {
            //Debug.LogError("newPlayerChunkX: " + newPlayerChunkX + ", newPlayerChunkZ: " + newPlayerChunkZ);
            playerChunkX = newPlayerChunkX;
            playerChunkZ = newPlayerChunkZ;
            //Debug.Log("Player moved to chunk: (" + playerChunkX + ", " + playerChunkZ + ")");
            desiredChunksList.Clear();
            for (int x = 0; x <= 1; x++)
            {
                for (int z = 0; z <= 1; z++)
                {
                    int realX = playerChunkX + x;
                    int realZ = playerChunkZ + z;
                    realX = ((realX + chunkOffsetX) % (numberOfChunksX +1) + numberOfChunksX +1) % (numberOfChunksX + 1) - chunkOffsetX;
                    realZ = ((realZ + chunkOffsetZ) % (numberOfChunksZ +1) + numberOfChunksZ +1) % (numberOfChunksZ + 1) - chunkOffsetZ;
                    desiredChunksList.Add(new Vector2Int(realX, realZ));
                }
            }
            //Debug.Log("Desired chunks: " + string.Join(", ", desiredChunksList));
            foreach (var chunk in loadedChunks.Keys.ToList())
            {
                if (!desiredChunksList.Contains(chunk))
                {
                    //Debug.LogError("Unloading chunk: " + chunk);
                    BuildingManager.Instance.RemoveBuildingsFromChunk(loadedChunks[chunk]);
                    Destroy(loadedChunks[chunk]);
                    loadedChunks.Remove(chunk);
                }
            }
            foreach (var chunk in desiredChunksList)
            {
                float realX = chunk.x + chunkOffsetX;
                float realZ = chunk.y + chunkOffsetZ;
                //Debug.Log("Loading chunk: (" + realX + ", " + realZ + ")");
                if (!loadedChunks.ContainsKey(chunk))
                {
                    //Debug.Log("Loading chunk: " + chunk);
                    Vector3 floatingOriginOffset = FloatingOrigin.Instance.GetOffsetPosition();
                    Vector3 chunkPosition = new Vector3(
                        chunk.y * chunkSize - floatingOriginOffset.x - chunkSize,
                        chunkHeightOffset,
                        (-chunk.x + 1) * chunkSize - floatingOriginOffset.z - chunkSize
                    );
                    GameObject chunkObject = Instantiate(chunkPrefab, chunkPosition, Quaternion.identity);
                    chunkObject.name = "Chunk_" + chunk.x + "_" + chunk.y;
                    chunkObject.layer = LayerMask.NameToLayer("Terrain");
                    Terrain terrain = chunkObject.GetComponent<Terrain>();
                    realX = ((realX - 1) % numberOfChunksX + numberOfChunksX) % numberOfChunksX + 1;
                    realZ = ((realZ - 1) % numberOfChunksZ + numberOfChunksZ) % numberOfChunksZ + 1;
                    string path = Path.Combine(Application.streamingAssetsPath, "Map/venusMapMod_" + realX + "_" + realZ + ".raw");
                    //string path = Application.dataPath + "/Map/venusMapMod_" + x_ + "_" + y_ + ".raw";
                    //Debug.Log("Loading heightmap from: " + path);
                    float[,] heights = LoadRawHeightmap(path);
                    //Debug.Log("heights" + heights[0, 0] + " " + heights[heights.GetLength(0) - 1, heights.GetLength(1) - 1]);
                    TerrainData data = new TerrainData
                    {
                        heightmapResolution = resolution,
                        size = new Vector3(chunkSize, chunkHeight, chunkSize),
                    };

                    data.SetHeights(0, 0, heights);
                    data.terrainLayers = new TerrainLayer[]
                    {
                        rockLayer,
                        sandLayer,
                        grassLayer,
                        grassXrockLayer,
                        snowLayer
                    };
                    data.alphamapResolution = resolution;
                    float[,,] splatmap = new float[resolution, resolution, 5];
                    for (int z = 0; z < resolution; z++)
                    {
                        for (int x = 0; x < resolution; x++)
                        {
                            int heightX = Mathf.RoundToInt(
                                (float)x / (resolution - 1) * (heights.GetLength(1) - 1)
                            );

                            int heightZ = Mathf.RoundToInt(
                                (float)z / (resolution - 1) * (heights.GetLength(0) - 1)
                            );

                            float normalizedHeight = heights[heightZ, heightX];

                            float worldHeight = chunkPosition.y + normalizedHeight * chunkHeight;

                            float slope = data.GetSteepness((float)x / (resolution - 1), (float)z / (resolution - 1));
                            if (slope > stoneSlopeThreshold)
                            {
                                splatmap[z, x, 0] = 1f;
                                continue;
                            }
                            float worldZ = chunkPosition.z
                            + floatingOriginOffset.z
                            + (1f - (float)z / (resolution - 1)) * chunkSize;
                            /*if (worldZ < lowestWorldZ)
                            {
                                lowestWorldZ = worldZ;
                            }
                            if (worldZ > maxZ)
                            {
                                maxZ = worldZ;
                            }*/
                            float distanceFromEquator = Mathf.Abs(worldZ);
                            if (worldHeight > 0 && distanceFromEquator > equatorSnowTreshold)
                            {
                                splatmap[z, x, 4] = 1f;
                                continue;
                            }
                            switch (worldHeight)
                            {
                                case float h when h < sandHeight:
                                    splatmap[z, x, 0] = 1f;
                                    break;
                                case float h when h < grassHeight:
                                    splatmap[z, x, 1] = 1f;
                                    break;
                                case float h when h < grassXrockHeight:
                                    splatmap[z, x, 2] = 1f;
                                    break;
                                case float h when h < snowHeight:
                                    splatmap[z, x, 3] = 1f;
                                    break;
                                default:
                                    splatmap[z, x, 4] = 1f;
                                    break;
                            }
                        }
                    }
                    data.SetAlphamaps(0, 0, splatmap);
                    terrain.materialTemplate = material;
                    terrain.terrainData = data;

                    TerrainCollider collider = chunkObject.GetComponent<TerrainCollider>();
                    collider.terrainData = data;
                    collider.material = physicMaterial;
                    Chunk chunkScript = chunkObject.AddComponent<Chunk>();
                    chunkScript.SetChunkCoordinates(realX, realZ);
                    StaticObjectLoader.Instance.LoadStaticObjectsFromChunk(realX, realZ, chunkObject);
                    //Debug.Log("Chunk " + realX + ", " + realZ + " loaded");
                    loadedChunks[chunk] = chunkObject;
                    _ = UpdateWaterTexture();
                }
            }
        }
        //Debug.Log("Lowest world Z: " + lowestWorldZ);
        //Debug.Log("Max world Z: " + maxZ);
        if (loadedChunks.Count > 0)
        {
            GameObject bottomLeftChunk = loadedChunks.Values
                .OrderBy(chunk => chunk.transform.position.x)
                .ThenBy(chunk => chunk.transform.position.z)
                .First();
            waterMaterial.SetVector("_BottomLeftChunkTransform", bottomLeftChunk.transform.position);
        }
    }
    // private float maximumHeight = 0f;
    private async Task<Texture2D> LoadTextureForChunk(int x, int z)
    {
        if (depthTextureCache.TryGetValue(new Vector2Int(x, z), out Texture2D cachedTexture))
        {
            return cachedTexture;
        }

        string depthFolder = Path.Combine(Application.streamingAssetsPath,"Map/DepthMaps");
        string filePath = Path.Combine(depthFolder, $"venusMapMod_{x}_{z}.bytes");
        if (File.Exists(filePath))
        {    
            byte[] bytes = await File.ReadAllBytesAsync(filePath);

            Texture2D texture = new Texture2D(
                4096, 4096,
                TextureFormat.R16,
                false,
                true
            );
            texture.LoadRawTextureData(bytes);
            texture.Apply(false, true);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            depthTextureCache[new Vector2Int(x, z)] = texture;
            return texture;
        }
        return null;
    }
    private float ChunkCoordValue(int x, int z)
    {
        float value = z + x * numberOfChunksX;
        //Debug.Log($"ChunkCoordValue for ({x}, {z}) = {value}");
        return value;
    }
    private async Task<Texture2D> CreateDepthTexture()
    {
        //Stopwatch sw = new Stopwatch();
        //sw.Start();
        //Debug.Log("Creating depth texture for chunks: " + string.Join(", ", chunks));
        for (int i = 0; i < chunks.Count; i++)
        {
            for (int j = 0; j < chunks.Count; j++)
            {
                if (chunks.ElementAt(i).Key != chunks.ElementAt(j).Key)
                {
                    if (chunks.ElementAt(i).Value < chunks.ElementAt(j).Value)
                    {
                        //Vector2Int temp = chunks[i];
                        //chunks[i] = chunks[j];
                        //chunks[j] = temp;
                        var temp = chunks[i];
                        chunks[i] = chunks[j];
                        chunks[j] = temp;
                    }
                }
            }
        }
        //UnityEngine.Debug.Log("Sorting" + sw.ElapsedMilliseconds + " ms");
        //Debug.Log("Sorted chunks: " + string.Join(", ", chunks));
        var task1 = LoadTextureForChunk(chunks[0].Key.x, chunks[0].Key.y);
        var task2 = LoadTextureForChunk(chunks[1].Key.x, chunks[1].Key.y);
        var task3 = LoadTextureForChunk(chunks[2].Key.x, chunks[2].Key.y);
        var task4 = LoadTextureForChunk(chunks[3].Key.x, chunks[3].Key.y);

        Texture2D[] textures = await Task.WhenAll(
            task1, task2, task3, task4
        );
        //Texture2D topLeft = await LoadTextureForChunk(chunks[0].x, chunks[0].y);
        //Texture2D topRight = await LoadTextureForChunk(chunks[1].x, chunks[1].y);
        //Texture2D bottomLeft = await LoadTextureForChunk(chunks[2].x, chunks[2].y);
        //Texture2D bottomRight = await LoadTextureForChunk(chunks[3].x, chunks[3].y);
        Texture2D topLeft = textures[0];
        Texture2D topRight = textures[1];
        Texture2D bottomLeft = textures[2];
        Texture2D bottomRight = textures[3];
        //UnityEngine.Debug.Log("Loading textures: " + sw.ElapsedMilliseconds + " ms");
        //UnityEngine.Debug.Log("///////////////////////////////////////////////");
        int chunkSize = 4096;

        Graphics.CopyTexture(
            topLeft, 0, 0,
            0, 0, chunkSize, chunkSize,
            combined, 0, 0,
            0, chunkSize
        );

        Graphics.CopyTexture(
            topRight, 0, 0,
            0, 0, chunkSize, chunkSize,
            combined, 0, 0,
            chunkSize, chunkSize
        );

        Graphics.CopyTexture(
            bottomLeft, 0, 0,
            0, 0, chunkSize, chunkSize,
            combined, 0, 0,
            0, 0
        );

        Graphics.CopyTexture(
            bottomRight, 0, 0,
            0, 0, chunkSize, chunkSize,
            combined, 0, 0,
            chunkSize, 0
        );
        //UnityEngine.Debug.Log("Combining textures: " + sw.ElapsedMilliseconds + " ms");
        return combined;
    }

    private async Task UpdateWaterTexture()
    {
        //chunks = loadedChunks.ToDictionary(kvp => kvp.Key, kvp => ChunkCoordValue(kvp.Key.x, kvp.Key.y));
        chunks = loadedChunks.ToDictionary(kvp => kvp.Key, kvp => ChunkCoordValue(kvp.Key.x, kvp.Key.y)).ToList();
        if (chunks.Count < 4)
        {
            return;
        }
        for (int i = chunks.Count - 1; i >= 0; i--)
        {
            float realX = chunks.ElementAt(i).Key.x + chunkOffsetX;
            float realZ = chunks.ElementAt(i).Key.y + chunkOffsetZ;
            realX = ((realX - 1) % numberOfChunksX + numberOfChunksX) % numberOfChunksX + 1;
            realZ = ((realZ - 1) % numberOfChunksZ + numberOfChunksZ) % numberOfChunksZ + 1;
            //Debug.LogError("Updating water texture for chunk: (" + realX + ", " + realZ + ")");
            //Debug.Log("numberOfChunksX: " + numberOfChunksX + ", numberOfChunksZ: " + numberOfChunksZ);
            Vector2Int newKey = new Vector2Int((int)realX, (int)realZ);
            float value = chunks.ElementAt(i).Value;
            chunks.RemoveAt(i);
            chunks.Add(new KeyValuePair<Vector2Int, float>(newKey, value));
        }
        if (waterMaterial != null)
        {
            //Debug.Log("Desired chunk list: " + string.Join(", ", desiredChunksList));
            //UnityEngine.Debug.Log("Creating depth texture for chunks: " + string.Join(", ", chunks));
            waterMaterial.SetTexture("_DepthTexture", await CreateDepthTexture());
        }
    }

    private float[,] LoadRawHeightmap(string path)
    {
        float[,] heights = new float[resolution, resolution];
        if (File.Exists(path))
        {
            byte[] bytes = File.ReadAllBytes(path);
            for (int z = 0; z < resolution; z++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    int index = (z * resolution + x) * 2;
                    if (index + 1 < bytes.Length)
                    {
                        ushort heightValue = (ushort)(bytes[index] | (bytes[index + 1] << 8));
                        heights[resolution - 1 - z, x] = heightValue / 65535f;
                        //maximumHeight = Mathf.Max(maximumHeight, heights[resolution - 1 - z, resolution - 1 - x]);
                    }
                }
            }
        }
        //Debug.Log("Maximum height in loaded heightmap: " + maximumHeight);
        return heights;
    }
    public float GetChunkSize()
    {
        return chunkSize;
    }

    // these two are flipped... fix later
    public int GetNumberOfChunksX()
    {
        return numberOfChunksZ;
    }
    public int GetNumberOfChunksZ()
    {
        return numberOfChunksX;
    }
    public List<Vector2Int> GetDesiredChunksList()
    {
        List<Vector2Int> modifiedDesiredChunksList = new List<Vector2Int>();
        foreach (var chunk in desiredChunksList)
        {
            int modifiedX = chunk.x + chunkOffsetX;
            int modifiedZ = chunk.y + chunkOffsetZ;
            modifiedDesiredChunksList.Add(new Vector2Int(modifiedX, modifiedZ));
        }
        return modifiedDesiredChunksList;
    }
    public GameObject GetLoadedChunk(Vector2Int chunkCoordinates)
    {
        //Debug.Log("Getting loaded chunk for coordinates: " + chunkCoordinates);
        Vector2Int modifiedChunkCoordinates = new Vector2Int(chunkCoordinates.x - chunkOffsetX, chunkCoordinates.y - chunkOffsetZ);
        if (loadedChunks.TryGetValue(modifiedChunkCoordinates, out GameObject chunk))
        {
            return chunk;
        }
        return null;
    }
}
