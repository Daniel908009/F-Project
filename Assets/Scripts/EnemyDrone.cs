using UnityEngine;

public class EnemyDrone : MonoBehaviour
{
    [SerializeField] private float speed = 50f;
    [SerializeField] private float rotationSpeed = 0.5f;
    [SerializeField] private Vector2 targetPosition;
    [SerializeField] private float height = 80f;
    [SerializeField] private float heightSpeed = 1f;
    
    [SerializeField] private Vector2 TargetDirection;
    [SerializeField] private GameObject PatrolChunk;
    private float ChunkSize;
    private float nextXDirectionChangeTime = 0f;
    private float nextZDirectionChangeTime = 0f;
    private AudioSource droneSound;
    private void Awake()
    {
        ChunkSize = ChunkManager.Instance.GetChunkSize();   
        droneSound = GetComponent<AudioSource>();
    }
    public void SetPatrol(Vector2 TDirection, GameObject Chunk)
    {
        TargetDirection = TDirection;
        PatrolChunk = Chunk;
    }
    public void SetTargetPosition(Vector2 position)
    {
        targetPosition = position;
    }
    public Vector2 GetTargetDirection()
    {
        return TargetDirection;
    }
    private void Update()
    {
        droneSound.pitch = TimeControl.Instance.GetTimeScale();
        Vector3 currentPosition = transform.position + FloatingOrigin.Instance.GetOffsetPosition();
        Vector2 currentPosition2D = new Vector2(currentPosition.x, currentPosition.z);
        //Debug.Log("2d currentPosition: " + currentPosition2D + " | targetPosition: " + targetPosition);
        
        Vector2 direction;
        if (PatrolChunk == null){
            direction = (currentPosition2D - targetPosition).normalized;
        }
        else
        {
            direction = TargetDirection.normalized;
        }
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
        if (PatrolChunk != null){
            if ((transform.position.x < PatrolChunk.transform.position.x && nextXDirectionChangeTime <= 0f) || (transform.position.x > PatrolChunk.transform.position.x + ChunkSize && nextXDirectionChangeTime <= 0f))
            {
                if (TargetDirection.x < 0f)
                {
                    TargetDirection.x = Random.Range(0.1f, 1f);
                }
                else
                {
                    TargetDirection.x = Random.Range(-1f, -0.1f);
                }
                nextXDirectionChangeTime = 30f;
            }
            if ((transform.position.z < PatrolChunk.transform.position.z && nextZDirectionChangeTime <= 0f) || (transform.position.z > PatrolChunk.transform.position.z + ChunkSize && nextZDirectionChangeTime <= 0f))
            {
                if (TargetDirection.y < 0f)
                {
                    TargetDirection.y = Random.Range(0.1f, 1f);
                }
                else
                {
                    TargetDirection.y = Random.Range(-1f, -0.1f);
                }
                nextZDirectionChangeTime = 30f;
            }
            nextXDirectionChangeTime -= Time.deltaTime;
            nextZDirectionChangeTime -= Time.deltaTime;
            if (nextXDirectionChangeTime <= 0f)
            {
                nextXDirectionChangeTime = 0f;
            }
            if (nextZDirectionChangeTime <= 0f)
            {
                nextZDirectionChangeTime = 0f;
            }
        }
    }
}
