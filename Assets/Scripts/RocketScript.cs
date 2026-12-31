using UnityEngine;

public class RocketScript : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private float climbHeight = 200f;
    [SerializeField] private Rigidbody rBody;
    [SerializeField] private GameObject explosionPrefab;
    private Vector3 targetLocation;
    private bool climbCompleted = false;
    public void SetTarget(GameObject newTarget)
    {
        targetLocation = newTarget.transform.position;
    }
    private void Update()
    {
        if (!climbCompleted)
        {
            //transform.position += Vector3.up * speed * Time.deltaTime;
            rBody.MovePosition(rBody.position + Vector3.up * speed * Time.deltaTime);
            if (rBody.position.y >= climbHeight)
            {
                climbCompleted = true;
            }
            //transform.rotation = Quaternion.Euler(-90, 0, 0);
            rBody.MoveRotation(Quaternion.Euler(-90, 0, 0));
        }
        else
        {
            //Debug.Log("Rocket is homing in on target: " + target.name);
            Vector3 direction = (targetLocation - transform.position).normalized;
            //transform.position += direction * speed * Time.deltaTime;
            rBody.MovePosition(rBody.position + direction * speed * Time.deltaTime);
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            //transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            rBody.MoveRotation(Quaternion.Slerp(rBody.rotation, targetRotation, rotationSpeed * Time.deltaTime));
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        DamageHandler damageHandler =
            collision.gameObject.GetComponentInParent<DamageHandler>();

        if (damageHandler != null)
        {
            damageHandler.Hit(transform.position, 15f, 1f);
        }

        StaticObjectDamageHandler staticObjectDamageHandler =
            collision.gameObject.GetComponentInParent<StaticObjectDamageHandler>();

        if (staticObjectDamageHandler != null)
        {
            staticObjectDamageHandler.Hit();
        }

        GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);
        explosion.SetActive(true);
        RocketsManager.Instance.RemoveRocket(gameObject);
        Destroy(gameObject);
    }
}
