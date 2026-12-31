using UnityEngine;
using UnityEngine.InputSystem;

public class AudioListenerScript : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private PlayerInput playerInput;
    private void Update()
    {
        if (playerTransform != null && playerInput.currentActionMap.name != "Camera" && playerInput.currentActionMap.name != "Periscope")
        {
            transform.position = playerTransform.position;
            transform.rotation = playerTransform.rotation;
        }
    }
}
