using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [SerializeField] private Light sun;
    [SerializeField] private float dayLengthMinutes = 10f;
    [SerializeField] private Material skyboxMaterial;

    public static DayNightCycle Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        float degreesPerSecond = 360f / (dayLengthMinutes * 60f);

        sun.transform.Rotate(
            degreesPerSecond * Time.deltaTime,
            0f,
            0f,
            Space.Self
        );
        float nightValue = GetNightValue(sun.transform.eulerAngles.x);
        Debug.Log($"Sun angle: {sun.transform.eulerAngles.x}, Night value: {nightValue}");
        skyboxMaterial.SetFloat("_Blend", nightValue);
    }
    private float GetNightValue(float angle)
    {
        angle = Mathf.Repeat(angle, 360f);

        if (angle <= 180f) return 0f;
        if (angle < 200f)  return Mathf.InverseLerp(180f, 200f, angle);
        if (angle <= 340f) return 1f;
        return 1f - Mathf.InverseLerp(340f, 360f, angle);
    }
}

