using UnityEngine;
using System.Collections.Generic;

public class TorpedoManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> Torpedos = new List<GameObject>();

    public static TorpedoManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void AddTorpedo(GameObject torpedo)
    {
        if (!Torpedos.Contains(torpedo))
        {
            Torpedos.Add(torpedo);
        }
    }
    public void RemoveTorpedo(GameObject torpedo)
    {
        if (Torpedos.Contains(torpedo))
        {
            Torpedos.Remove(torpedo);
        }
    }
    public List<GameObject> GetTorpedos()
    {
        return Torpedos;
    }
}
