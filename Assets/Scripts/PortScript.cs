using UnityEngine;

public class PortScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        StaticObject staticObject = this.GetComponent<StaticObject>();
        if (other.CompareTag("Submarine") && staticObject != null && staticObject.GetFaction() == Faction.Friendly)
        {
            PortHandler.Instance.EnterPort();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Submarine"))
        {
            PortHandler.Instance.ExitPort();
        }
    }
}
