using UnityEngine;

public class TargetLocationSelectScreen : MonoBehaviour
{
    [SerializeField] private Autopilot autopilot;
    [SerializeField] private GameObject TargetLocationImage;
    [SerializeField] private GameObject Bound1;
    [SerializeField] private GameObject Bound2;

    private float worldWidth;
    private float worldHeight;
    private void Start()
    {
        worldWidth = ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksX();
        worldHeight = ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksZ();
    }
    private float Remap(float value, float fromMin, float fromMax, float toMin, float toMax)
    {
        float normalizedValue = Mathf.InverseLerp(fromMin, fromMax, value);
        return Mathf.Lerp(toMin, toMax, normalizedValue);
    }

    private void Update()
    {
        if (autopilot != null && autopilot.GetAutopilotStatus())
        {
            TargetLocationImage.SetActive(true);
        }else
        {
            TargetLocationImage.SetActive(false);
        }

        Vector2 targetPosition = autopilot.GetTargetPosition();
        //Debug.Log("Target Position: " + targetPosition + " | World Width: " + worldWidth + " | World Height: " + worldHeight);
        //float x = Remap(targetPosition.x, -worldHeight/2, worldHeight/2, -Bound2.transform.localPosition.y, Bound2.transform.localPosition.y);
        //Debug.Log("Remapped Position: (" + targetPosition.x + ", " + targetPosition.y + ") to (" + -Bound2.transform.localPosition.y + ", " + Bound2.transform.localPosition.y + ")");
        //float y = Remap(targetPosition.y, -worldWidth / 2, worldWidth / 2, -Bound1.transform.localPosition.x, Bound1.transform.localPosition.x);
        //Debug.Log("Remapped Position: (" + x + ", " + y + ")");

        float x = Remap(targetPosition.x, -worldWidth / 2, worldWidth / 2, -Bound1.transform.localPosition.x, Bound1.transform.localPosition.x);
        float y = Remap(targetPosition.y, -worldHeight / 2, worldHeight / 2, -Bound2.transform.localPosition.y, Bound2.transform.localPosition.y);

        // first width then height
        TargetLocationImage.transform.localPosition = new Vector3(x, y, TargetLocationImage.transform.localPosition.z);
    }
}
