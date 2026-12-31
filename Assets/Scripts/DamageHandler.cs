using System;
using UnityEngine;

public class DamageHandler : MonoBehaviour
{
    private RoomScript[] rooms = null;
    public RoomScript[] Rooms { get { return rooms; } }
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private AlarmScreen alarmScreen;
    [SerializeField] private bool isEnemyShip = false;
    private void Awake()
    {
        rooms = GetComponentsInChildren<RoomScript>();
    }

    public void Hit(Vector3 vector, float damageDistance, float damageAmountAtCenter, Vector2 directionOfHit = default(Vector2))
    {
        FloatingObject floatingObject = GetComponent<FloatingObject>();
        //Debug.Log("DamageHandler Hit called");
        //Debug.Log("Vector: " + vector);
        foreach (RoomScript room in rooms)
        {
            //Debug.Log("Checking room: " + room.name + " roomCollider: " + room.RoomCollider);
            Vector3 closest = room.RoomCollider.ClosestPoint(vector);
            float distance = Vector3.Distance(vector, closest);
            //Debug.Log("Room " + room.name + " closest point: " + closest + ", distance: " + distance);
            if (distance < damageDistance)
            {
                float damageAmount = Mathf.Lerp(damageAmountAtCenter, 0f, distance / damageDistance);
                room.SetDamageLevel(damageAmount * 10f);
                floatingObject.HullHealth -= 15f * damageAmount;
                //Debug.Log("Room " + room.name + " damaged by " + damageAmount + " at distance " + distance);
            }
        }
        if (alarmScreen != null)
        {
            alarmScreen.ActivateHitAlarm();
        }
        if (isEnemyShip)
        {
            EnemyShip enemyShip = GetComponent<EnemyShip>();
            if (enemyShip != null && directionOfHit != Vector2.zero){
                enemyShip.ReceivedHit(directionOfHit);
            }
        }
    }
    private void Update()
    {
        FloatingObject floatingObject = GetComponent<FloatingObject>();
        if (floatingObject != null)
        {
            if (floatingObject.CurrentDepth > floatingObject.MaxSafeDepth)
            {
                float depthExcess = floatingObject.CurrentDepth - floatingObject.MaxSafeDepth;
                float damageFromDepth = depthExcess * Time.deltaTime;
                damageFromDepth = Mathf.Clamp(damageFromDepth, 0f, 1f);
                floatingObject.HullHealth -= damageFromDepth;
                //Debug.Log("hull health: " + floatingObject.HullHealth);
                foreach (RoomScript room in rooms)
                {
                    room.SetDamageLevel(damageFromDepth * 0.01f);
                }
            }
            if (floatingObject.HullHealth <= 0f)
            {
                GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);
                explosion.SetActive(true);
                if (floatingObject is SubmarineWaves)
                {
                    SubmarineWaves.Instance.enabled = false;
                    PlayerUIController.Instance.ShowGameOverUI();
                    PlayerMovement.Instance.enabled = false;
                }
                else if (floatingObject is EnemyShip)
                {
                    EnemyShip enemyShip = floatingObject as EnemyShip;
                    enemyShip.DisableSonar();
                    EnemyManager.Instance.RemoveEnemyShip(enemyShip);
                    EnemyShipCreator.Instance.DestroyedShipWithID(enemyShip.GetSimplifiedData().shipID);
                }
                PointsScript.Instance.AddPoints(40);
                Destroy(gameObject);
            }
        }
    }
}
