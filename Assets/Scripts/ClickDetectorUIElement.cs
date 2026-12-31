using UnityEngine;
using UnityEngine.UI;

public class ClickDetectorUIElement : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private RectTransform button;
    [SerializeField] private Autopilot autopilot;

    [SerializeField] private GameObject controlImage;
    [SerializeField] private GameObject radarImage;
    [SerializeField] private GameObject portImage;

    private void Awake()
    {
        controlImage.SetActive(false);
        radarImage.SetActive(false);
        portImage.SetActive(false);
    }

    public void ShowControlImage()
    {
        if (controlImage.activeSelf)
        {
            controlImage.SetActive(false);
        }
        else
        {
            controlImage.SetActive(true);
            radarImage.SetActive(false);
            portImage.SetActive(false);
        }
    }
    public void ShowRadarImage()
    {
        if (radarImage.activeSelf)
        {
            radarImage.SetActive(false);
        }
        else
        {
            radarImage.SetActive(true);
            controlImage.SetActive(false);
            portImage.SetActive(false);
        }
    }
    public void ShowPortImage()
    {
        if (portImage.activeSelf)
        {
            portImage.SetActive(false);
        }
        else
        {
            portImage.SetActive(true);
            controlImage.SetActive(false);
            radarImage.SetActive(false);
        }
    }

    private float Remap(float value, float fromMin, float fromMax, float toMin, float toMax)
    {
        float normalizedValue = Mathf.InverseLerp(fromMin, fromMax, value);
        return Mathf.Lerp(toMin, toMax, normalizedValue);
    }
    private Vector2 GetButtonUV()
    {
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        Plane plane = new Plane(
            button.forward,
            button.position
        );

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 worldPoint = ray.GetPoint(distance);

            Vector3 localPoint =
                button.InverseTransformPoint(worldPoint);

            Rect bounds = button.rect;

            return new Vector2(
                (localPoint.x - bounds.xMin) / bounds.width,
                (localPoint.y - bounds.yMin) / bounds.height
            );
        }

        return new Vector2(-1, -1);
    }
    public void SetTargetPosition()
    {
        Vector2 uv = GetButtonUV();
        if (uv.x >= 0 && uv.x <= 1 && uv.y >= 0 && uv.y <= 1)
        {
            float posX = Remap(uv.x, 0, 1, -ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksX() / 2, ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksX() / 2);
            float posY = Remap(uv.y, 0, 1, -ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksZ() / 2,ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksZ() / 2);
            autopilot.SetTargetPosition(new Vector2(posX, posY));
            autopilot.ChangeAutopilotStatus(true);
        }
    }
}
