using System;
using UnityEngine;

public class FriendlyDrone : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float rotationSpeed = 0.5f;
    [SerializeField] private Vector2 targetPosition;
    [SerializeField] private float height = 30f;
    [SerializeField] private float heightSpeed = 1f;
    [SerializeField] private Transform[] proppellers;
    [SerializeField] private AudioSource droneSound;
    public void SetTargetPosition(Vector2 position)
    {
        targetPosition = position;
    }
    public Vector2 GetTargetPosition()
    {
        return targetPosition;
    }
    public void SetHeight(float newHeight)
    {
        height = newHeight;
    }
    public Vector2 CurrentPosition()
    {
        Vector3 currentPosition = transform.position + FloatingOrigin.Instance.GetOffsetPosition();
        return new Vector2(currentPosition.x, currentPosition.z);
    }
    private void Awake()
    {
        droneSound = GetComponent<AudioSource>();
    }
    private void Update()
    {
        droneSound.pitch = TimeControl.Instance.GetTimeScale();
        int i = 0;
        foreach (Transform propeller in proppellers)
        {
            propeller.Rotate(Vector3.right * 1000f * Time.deltaTime * (i % 2 == 0 ? 1 : -1));
            i++;
        }

        Vector3 currentPosition = transform.position + FloatingOrigin.Instance.GetOffsetPosition();
        Vector2 currentPosition2D = new Vector2(currentPosition.x, currentPosition.z);
        Vector2 direction = (currentPosition2D - targetPosition).normalized;
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg + 90f;
        Quaternion targetRotation = Quaternion.Euler(0, angle, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        if (Vector2.Distance(currentPosition2D, targetPosition) > 1f && Mathf.Abs(Mathf.DeltaAngle(angle, transform.rotation.eulerAngles.y)) < 60f)
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime, Space.Self);
        }
        transform.Translate(Vector3.up * (height - currentPosition.y) * heightSpeed * Time.deltaTime, Space.World);

        //Vector3 test1 = currentPosition - FloatingOrigin.Instance.GetOffsetPosition();
        //Debug.DrawLine(test1, new Vector3(targetPosition.x - FloatingOrigin.Instance.GetOffsetPosition().x, height, targetPosition.y - FloatingOrigin.Instance.GetOffsetPosition().z), Color.green);
        //Debug.Log("Current Position: " + test1 + " | Target Position: " + targetPosition + " | Direction: " + direction + " | Angle: " + angle);
    }
}
