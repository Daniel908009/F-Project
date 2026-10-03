using UnityEngine;

public class PortScript : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        //Debug.Log("Trigger entered by: " + other.name);
        if (other.CompareTag("Submarine"))
        {
            //Debug.Log("Submarine entered the port area.");
            PortHandler.Instance.EnterPort();
        }
    }
    private void OnTriggerExit(Collider other)
    {
        //Debug.Log("Trigger exited by: " + other.name);
        if (other.CompareTag("Submarine"))
        {
            //Debug.Log("Submarine exited the port area.");
            PortHandler.Instance.ExitPort();
        }
    }
}
