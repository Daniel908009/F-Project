using UnityEngine;

public class EnemyDrone : MonoBehaviour
{
    [SerializeField] private float speed = 50f;
    [SerializeField] private float rotationSpeed = 0.5f;
    [SerializeField] private Vector2 targetPosition;
    [SerializeField] private float height = 80f;
    [SerializeField] private float heightSpeed = 1f;
    public void SetTargetPosition(Vector2 position)
    {
        targetPosition = position;
    }
    private void Update()
    {
        Vector3 currentPosition = transform.position + FloatingOrigin.Instance.GetOffsetPosition();
        Vector2 currentPosition2D = new Vector2(currentPosition.x, currentPosition.z);
        //Debug.Log("2d currentPosition: " + currentPosition2D + " | targetPosition: " + targetPosition);
        Vector2 direction = (currentPosition2D - targetPosition).normalized;
        //Debug.Log("direction: " + direction);
        float angle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg + 180f;
        Quaternion targetRotation = Quaternion.Euler(0, angle, 0);
        //Debug.Log("target rotation: " + targetRotation.eulerAngles);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        transform.Translate(Vector3.forward * speed * Time.deltaTime, Space.Self);
        //Debug.Log("Current Position: " + currentPosition + " | Target Position: " + targetPosition + " | Direction: " + direction + " | Angle: " + angle);
        //Vector2 test1 = targetPosition - new Vector2(FloatingOrigin.Instance.GetOffsetPosition().x, FloatingOrigin.Instance.GetOffsetPosition().z);
        //Debug.DrawLine(transform.position, new Vector3(test1.x, transform.position.y, test1.y), Color.red);
        transform.Translate(Vector3.up * (height - currentPosition.y) * heightSpeed * Time.deltaTime, Space.World);
    }
}
