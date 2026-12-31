using UnityEngine;

public class TimeControl : MonoBehaviour
{
    [SerializeField] private float maxTimeScale = 4f;

    private float baseFixedDeltaTime;
    private float currentTimeScale = 1f;
    private float speedPrePause = 1f;
    public static TimeControl Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        baseFixedDeltaTime = Time.fixedDeltaTime;
    }
    public void SetTimeScaleChange(float timeScaleChange)
    {
        currentTimeScale += timeScaleChange;
        currentTimeScale = Mathf.Clamp(currentTimeScale, 1f, maxTimeScale);
        Time.timeScale = currentTimeScale;
        Time.fixedDeltaTime = baseFixedDeltaTime * currentTimeScale;
    }
    public void ResetTimeScale()
    {
        currentTimeScale = 1f;
        Time.timeScale = currentTimeScale;
        Time.fixedDeltaTime = baseFixedDeltaTime * currentTimeScale;
    }
    public void StopTime()
    {
        speedPrePause = currentTimeScale;
        currentTimeScale = 0f;
        Time.timeScale = currentTimeScale;
        Time.fixedDeltaTime = baseFixedDeltaTime * currentTimeScale;
    }
    public void ResumeTime()
    {
        currentTimeScale = speedPrePause;
        Time.timeScale = currentTimeScale;
        Time.fixedDeltaTime = baseFixedDeltaTime * currentTimeScale;
    }
    public float GetTimeScale()
    {
        return currentTimeScale;
    }
}
