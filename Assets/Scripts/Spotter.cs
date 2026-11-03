using UnityEngine;
using System.Collections.Generic;

public class Spotter : MonoBehaviour
{
    [SerializeField] private SpotingManager spottingManager;
    [SerializeField] private string spotFaction = "Enemy";
    [SerializeField] private GameObject Submarine;
    [SerializeField] private float spotDistance = 500f;

    [SerializeField] private List<GameObject> spotedObjects = new List<GameObject>();
    public void Initialize(SpotingManager manager, string faction, GameObject submarine)
    {
        spottingManager = manager;
        spotFaction = faction;
        Submarine = submarine;
    }
    private void Update()
    {
        if (spotFaction == "Enemy")
        {
            FloatingObject[] enemies = EnemyManager.Instance.GetEnemyShipsFloatingObjects();
            foreach (FloatingObject enemy in enemies)
            {
                Vector3 direction = (enemy.transform.position - transform.position).normalized;
                Ray ray = new Ray(transform.position, direction);
                //Debug.Log("distance to enemy: " + Vector3.Distance(transform.position, enemy.transform.position) + " | spotDistance: " + spotDistance);
                if (Physics.Raycast(ray, out RaycastHit hit, spotDistance))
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
                    if (spotedObjects.Contains(enemy.gameObject))
                    {
                        spottingManager.RemoveSpotedObject(enemy.gameObject);
                        spotedObjects.Remove(enemy.gameObject);
                    }
                }
            }
        } else
        {
            Vector3 direction = (Submarine.transform.position - transform.position).normalized;
            Ray ray = new Ray(transform.position, direction);
            if (Physics.Raycast(ray, out RaycastHit hit, spotDistance))
            {
                Debug.DrawLine(transform.position, hit.point, Color.red);
                if (hit.transform.root.gameObject == Submarine && !spotedObjects.Contains(Submarine))
                {
                    spottingManager.AddSpotedObject(Submarine);
                    spotedObjects.Add(Submarine);
                }
                else if (spotedObjects.Contains(Submarine) && hit.transform.root.gameObject != Submarine)
                {
                    spottingManager.RemoveSpotedObject(Submarine);
                    spotedObjects.Remove(Submarine);
                }
            } else 
            {
                Debug.DrawLine(transform.position, Submarine.transform.position, Color.yellow);
                if (spotedObjects.Contains(Submarine))
                {
                    spottingManager.RemoveSpotedObject(Submarine);
                    spotedObjects.Remove(Submarine);
                }
            }
        }
    }
}
