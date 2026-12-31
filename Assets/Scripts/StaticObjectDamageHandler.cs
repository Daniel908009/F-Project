using UnityEngine;

public class StaticObjectDamageHandler : MonoBehaviour
{
    public void Hit()
    {
        BuildingManager.Instance.RemoveBuilding(GetComponent<StaticObject>());
        PointsScript.Instance.AddPoints(10);
        Destroy(gameObject);
    }
}
