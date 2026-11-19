using UnityEngine;
using System.Collections.Generic;

public class Spotter : MonoBehaviour
{
    [SerializeField] private SpotingManager spottingManager;
    [SerializeField] private string spotFaction = "Enemy";
    [SerializeField] private GameObject Submarine;
    [SerializeField] private float spotDistance = 500f;

    [SerializeField] private List<GameObject> spotedObjects = new List<GameObject>();
    [SerializeField] private List<GameObject> passiveSpotedObjects = new List<GameObject>();
    [SerializeField] private bool isSonarActive = true;
    public void Initialize(SpotingManager manager, string faction, GameObject submarine)
    {
        spottingManager = manager;
        spotFaction = faction;
        Submarine = submarine;
    }
    public void ChangeActiveState(bool active)
    {
        isSonarActive = active;
        if (!isSonarActive)
        {
            foreach (GameObject obj in spotedObjects)
            {
                spottingManager.RemoveSpotedObject(obj);
            }
            spotedObjects.Clear();
        }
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
                if (Physics.Raycast(ray, out RaycastHit hit, spotDistance, layerMask: ~LayerMask.GetMask("Submarine")))
                {
                    Debug.DrawLine(transform.position, hit.point, Color.red);
                    //Debug.Log("Raycast hit: " + hit.transform.root.gameObject.name + " | Enemy: " + enemy.gameObject.name);
                    if (hit.transform.root.gameObject == enemy.gameObject && !spotedObjects.Contains(enemy.gameObject) && isSonarActive)
                    {
                        spottingManager.AddSpotedObject(enemy.gameObject);
                        spotedObjects.Add(enemy.gameObject);
                        if (!passiveSpotedObjects.Contains(enemy.gameObject))
                        {
                            passiveSpotedObjects.Add(enemy.gameObject);
                            spottingManager.AddSoundObject(enemy.gameObject, 0f, 0f);
                        }
                    }else if (hit.transform.root.gameObject == enemy.gameObject && !passiveSpotedObjects.Contains(enemy.gameObject) && !isSonarActive)
                    {
                        passiveSpotedObjects.Add(enemy.gameObject);
                        spottingManager.AddSoundObject(enemy.gameObject, 0f, 0f);
                    }
                    else if (spotedObjects.Contains(enemy.gameObject) && hit.transform.root.gameObject != enemy.gameObject)
                    {
                        spottingManager.RemoveSpotedObject(enemy.gameObject);
                        spotedObjects.Remove(enemy.gameObject);
                        passiveSpotedObjects.Remove(enemy.gameObject);
                        spottingManager.RemoveSoundObject(enemy.gameObject);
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
            //Debug.DrawLine(transform.position, Submarine.transform.position, Color.green);
            if (Physics.Raycast(ray, out RaycastHit hit, spotDistance, layerMask: ~LayerMask.GetMask("Enemy")))
            {
                //Debug.DrawLine(transform.position, hit.point, Color.red);
                //Debug.Log("Raycast hit: " + hit.transform.root.gameObject.name + " | Submarine: " + Submarine.name);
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
                //Debug.DrawLine(transform.position, Submarine.transform.position, Color.yellow);
                if (spotedObjects.Contains(Submarine))
                {
                    spottingManager.RemoveSpotedObject(Submarine);
                    spotedObjects.Remove(Submarine);
                }
            }
        }
    }
}
