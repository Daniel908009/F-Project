using UnityEngine;
using System.Collections.Generic;

public class Mine : MonoBehaviour
{
    [SerializeField] private GameObject explosionPrefab;
    private void Update()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 10f);
        foreach (Collider collider in colliders)
        {
            FloatingObject floatingObject = collider.GetComponentInParent<FloatingObject>();
            if (floatingObject != null)
            {
                ExplodeMine();
                break;
            }
        }
    }
    private void ExplodeMine()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 15f);
        List<FloatingObject> floatingObjects = new List<FloatingObject>();
        foreach (Collider collider in colliders)
        {
            FloatingObject floatingObject = collider.GetComponentInParent<FloatingObject>();
            if (floatingObject != null && !floatingObjects.Contains(floatingObject))
            {
                floatingObjects.Add(floatingObject);
            }
        }
        //Debug.Log("Mine exploded, affecting " + floatingObjects.Count + " floating objects.");
        foreach (FloatingObject floatingObject in floatingObjects)
        {
            DamageHandler damageHandler = floatingObject.GetComponent<DamageHandler>();
            //Debug.Log("DamageHandler: " + damageHandler);
            if (damageHandler != null)
            {
                damageHandler.Hit(transform.position, 20f, 1f);
            }
        }
        GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);
        explosion.SetActive(true);
        Destroy(gameObject);
    }
}
