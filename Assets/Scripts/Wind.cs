using System;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
struct WindData
{
    public float strength;
    public float scale;
}

public class Wind : MonoBehaviour
{
    
    [SerializeField] private Material interactionMaterial;
    [SerializeField] private Material accumulatedMaterial;
    [SerializeField] private Material visualizeMaterial;

    private RenderTexture interactionTexture;
    private RenderTexture interactionTexture2;
    private RenderTexture activeInteractionTexture;
    private bool useFirstTexture = true;
    private Texture2D readTexture;

    [SerializeField] private WindData[] windDataArray;
    [SerializeField] private float curlOffset = 0.005f;
    [SerializeField] private Vector2 flowDirection = new Vector2(1f, 0f);
    [SerializeField] private Vector2 globalWind = new Vector2(-1f, 0f);
    [SerializeField] private float timeSpeed = 0.02f;
    [SerializeField] private float warpStrength = 0.1f;
    [SerializeField] private float warpScale = 1f;
    [SerializeField] private float warpSpeed = 0.02f;
    [SerializeField] private float windMultiplier = 1.5f;

    public static Wind Instance { get; private set; }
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
        interactionTexture = CreateInteractionTexture(interactionTexture);
        interactionTexture2 = CreateInteractionTexture(interactionTexture2);
        activeInteractionTexture = CreateInteractionTexture(activeInteractionTexture);
        readTexture = new Texture2D(1, 1, TextureFormat.ARGB32, false);
    }
    private RenderTexture CreateInteractionTexture(RenderTexture texture)
    {
        RenderTextureDescriptor descriptor = new RenderTextureDescriptor(
            2048,
            4096,
            RenderTextureFormat.ARGB32,
            0
        );

        descriptor.sRGB = false;

        texture = new RenderTexture(descriptor);

        texture.name = "Wind Interaction Texture";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        texture.Create();

        RenderTexture.active = texture;
        GL.Clear(true, true, Color.black);
        RenderTexture.active = null;
        return texture;
    }
    private void AccumulateTextures()
    {
        accumulatedMaterial.SetTexture("_Interaction1", activeInteractionTexture);
        accumulatedMaterial.SetTexture("_Interaction2", useFirstTexture ? interactionTexture : interactionTexture2);
        Graphics.Blit(
            null,
            useFirstTexture ? interactionTexture2 : interactionTexture,
            accumulatedMaterial,
            0
        );
    }
    private void ClearInteractionTexture(RenderTexture texture)
    {
        RenderTexture.active = texture;

        GL.Clear(
            true,
            true,
            Color.black
        );

        RenderTexture.active = null;
    }
    private void Update()
    {
        for (int i = 0; i < windDataArray.Length; i++)
        {
            WindData windData = windDataArray[i];
            DrawInteraction(windData);
            AccumulateTextures();
            useFirstTexture = !useFirstTexture;
        }
        visualizeMaterial.SetTexture("_WindTexture", useFirstTexture ? interactionTexture : interactionTexture2);
        //print("Wind Texture Updated, used " + (useFirstTexture ? "interactionTexture" : "interactionTexture2"));
        ClearInteractionTexture(useFirstTexture ? interactionTexture2 : interactionTexture);
        //print("Cleared " + (useFirstTexture ? "interactionTexture2" : "interactionTexture"));
        useFirstTexture = !useFirstTexture;
    }
    private void DrawInteraction(WindData windData)
    {
        interactionMaterial.SetFloat("_CurlOffset", curlOffset);
        interactionMaterial.SetVector("_FlowDirection", flowDirection);
        interactionMaterial.SetVector("_GlobalWind", globalWind);
        interactionMaterial.SetFloat("_TimeSpeed", timeSpeed);
        interactionMaterial.SetFloat("_Strength", windData.strength);
        interactionMaterial.SetFloat("_Scale", windData.scale);
        interactionMaterial.SetFloat("_NumberOfWindCurls", windDataArray.Length);
        interactionMaterial.SetFloat("_WarpStrength", warpStrength);
        interactionMaterial.SetFloat("_WarpScale", warpScale);
        interactionMaterial.SetFloat("_WarpSpeed", warpSpeed);
        interactionMaterial.SetFloat("_WindMultip", windMultiplier);
        Graphics.Blit(
            null,
            activeInteractionTexture,
            interactionMaterial,
            0
        );
    }
    private float Remap(float value, float inMin, float inMax, float outMin, float outMax)
    {
        float t = Mathf.InverseLerp(inMin, inMax, value);
        return Mathf.Lerp(outMin, outMax, t);
    }
    private Vector2 ConvertPositionToTextureCoord(Vector2 pos)
    {
        Vector2 position = Vector2.zero;
        position.x = Remap(pos.x, -ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksX() / 2f, ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksX() / 2f, 0f, interactionTexture.width);
        position.y = Remap(pos.y, -ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksZ() / 2f, ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksZ() / 2f, 0f, interactionTexture.height);
        //Debug.Log("Current Position: " + pos + " | Converted Position: " + position);
        return position;
    }
    public (Vector2 position, float speed) GetWindAtPosition(Vector3 position)
    {
        Vector2 pos = ConvertPositionToTextureCoord(position);
        RenderTexture currentRT = useFirstTexture ? interactionTexture2 : interactionTexture;
        if (currentRT == null || readTexture == null){
            return (Vector2.zero, 0f);
        }
        float x = Mathf.Clamp(pos.x, 0f, currentRT.width - 1);
        float y = Mathf.Clamp(pos.y, 0f, currentRT.height - 1);

        RenderTexture.active = currentRT;
        readTexture.ReadPixels(new Rect(x, y, 1f, 1f), 0, 0);
        readTexture.Apply();
        Color pixelColor = readTexture.GetPixel(0, 0);
        //Debug.Log("Pixel Color at (" + x + ", " + y + "): " + pixelColor);
        RenderTexture.active = null;
        Vector2 windDirection = new Vector2(pixelColor.r, pixelColor.g) * 2f - Vector2.one;
        //windDirection = new Vector2(1, 1);
        return (windDirection, pixelColor.b);
    }
    private void OnDestroy()
    {
        if (activeInteractionTexture != null)
        {
            activeInteractionTexture.Release();
            Destroy(activeInteractionTexture);
        }
        if (interactionTexture != null)
        {
            interactionTexture.Release();
            Destroy(interactionTexture);
        }
        if (interactionTexture2 != null)
        {
            interactionTexture2.Release();
            Destroy(interactionTexture2);
        }
        if (readTexture != null)
        {
            Destroy(readTexture);
        }
    }
}
