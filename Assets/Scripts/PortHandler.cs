using UnityEngine;

public class PortHandler : MonoBehaviour
{
    private bool isInPort = false;
    private bool isDocked = false;
    public static PortHandler Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    public void EnterPort()
    {
        isInPort = true;
    }
    public void ExitPort()
    {
        isInPort = false;
    }
    public bool IsInPort()
    {
        return isInPort;
    }
    public bool CanDock()
    {
        return isInPort && Mathf.Abs(SubmarineWaves.Instance.GetCurrentSpeed()) < 0.1f;
    }
    public void SetDocked(bool docked)
    {
        if (docked)
        {
            if (CanDock())
            {
                isDocked = true;
            }
            else
            {
                isDocked = false;
            }
        }
        else
        {
            isDocked = false;
        }
    }
    public bool IsDocked()
    {
        return isDocked;
    }
}
