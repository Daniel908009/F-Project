using UnityEngine;
using System.Collections.Generic;

public class SpotterPeriscope : MonoBehaviour
{
    [SerializeField] private SpotingManager spottingManager;
    [SerializeField] private float spotDistance = 500f;
    [SerializeField] private float maxSpotAngle = 45f;
    [SerializeField] private PeriscopeController periscopeController;

    [SerializeField] private List<GameObject> spotedObjects = new List<GameObject>();
    private void Update()
    {
        float currentZrotation = periscopeController.GetCurrentZRotation();
        Debug.DrawRay(transform.position, Quaternion.Euler(0, maxSpotAngle + currentZrotation, 0) * transform.forward * spotDistance, Color.blue);
        Debug.DrawRay(transform.position, Quaternion.Euler(0, -maxSpotAngle + currentZrotation, 0) * transform.forward * spotDistance, Color.blue);
        Vector3 spottingDirection = Quaternion.Euler(0, currentZrotation, 0) * transform.forward;
        Vector3 waterLevel = WaveScript.Instance.CalculateSpecificPosition(transform.position);
        for (int i = spotedObjects.Count - 1; i >= 0; i--)
        {
            if (spotedObjects[i] == null)
            {
                spotedObjects.RemoveAt(i);
            }
        }
        if (waterLevel.y < transform.position.y)
        {
            FloatingObject[] enemies = EnemyManager.Instance.GetEnemyShipsFloatingObjects();
            //Debug.Log("SpotterPeriscope: Found " + enemies.Length + " enemies");
            foreach (FloatingObject enemy in enemies)
            {
                Vector3 direction = (enemy.transform.position - transform.position).normalized;
                float angle = Vector3.Angle(spottingDirection, direction);
                if (angle > maxSpotAngle){
                    RemoveSpotedObjectIfNotVisible(enemy.gameObject);
                    continue;
                }
                Ray ray = new Ray(transform.position, direction);
                //Debug.Log("distance to enemy: " + Vector3.Distance(transform.position, enemy.transform.position) + " | spotDistance: " + spotDistance);
                if (Physics.Raycast(ray, out RaycastHit hit, spotDistance, layerMask: ~LayerMask.GetMask("Submarine")))
                {
                    Debug.DrawLine(transform.position, hit.point, Color.red);
                    //Debug.Log("Raycast hit: " + hit.transform.root.gameObject.name + " | Enemy: " + enemy.gameObject.name);
                    if (hit.transform.root.gameObject == enemy.gameObject && !spotedObjects.Contains(enemy.gameObject))
                    {
                        spottingManager.AddSpotedObject(enemy.gameObject);
                        spotedObjects.Add(enemy.gameObject);
                    }
                    else if (spotedObjects.Contains(enemy.gameObject) && hit.transform.root.gameObject != enemy.gameObject)
                    {
                        spottingManager.RemoveSpotedObject(enemy.gameObject);
                        spotedObjects.Remove(enemy.gameObject);
                    }
                } else
                {
                    Debug.DrawLine(transform.position, enemy.transform.position, Color.yellow);
                    RemoveSpotedObjectIfNotVisible(enemy.gameObject);
                }
            }
        }
    }
    private void RemoveSpotedObjectIfNotVisible(GameObject enemy)
    {
        if (spotedObjects.Contains(enemy.gameObject)){
            spottingManager.RemoveSpotedObject(enemy.gameObject);
            spotedObjects.Remove(enemy.gameObject);
        }
    }
}
