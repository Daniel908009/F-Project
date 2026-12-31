using UnityEngine;
using System.Collections.Generic;

public class RocketsManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> Rockets = new List<GameObject>();
    public static RocketsManager Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void AddRocket(GameObject rocket)
    {
        if (!Rockets.Contains(rocket))
        {
            Rockets.Add(rocket);
            //Debug.LogError("Rocket added. Total rockets: " + Rockets.Count);
        }
    }
    public void RemoveRocket(GameObject rocket)
    {
        if (Rockets.Contains(rocket))
        {
            Rockets.Remove(rocket);
        }
    }
    public List<GameObject> GetRockets()
    {
        return Rockets;
    }
}
