using UnityEngine;

public class PlayerTime : MonoBehaviour
{
    public void OnPlusTimeChange()
    {
        TimeControl.Instance.SetTimeScaleChange(1f);
    }
    public void OnMinusTimeChange()
    {
        TimeControl.Instance.SetTimeScaleChange(-1f);
    }
}
