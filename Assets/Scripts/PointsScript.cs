using UnityEngine;

public class PointsScript : MonoBehaviour
{
    [SerializeField] private int numberOfPoints = 0;

    public static PointsScript Instance { get; private set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void AddPoints(int pointsToAdd)
    {
        numberOfPoints += pointsToAdd;
    }
    public void RemovePoints(int pointsToRemove)
    {
        numberOfPoints -= pointsToRemove;
    }
    public int GetNumberOfPoints()
    {
        return numberOfPoints;
    }
}
