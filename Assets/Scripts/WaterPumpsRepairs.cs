using UnityEngine;
using System.Collections.Generic;

public class WaterPumpsRepairs : MonoBehaviour
{
    [SerializeField] private float repairSpeed = 0.3f;
    [SerializeField] private float pumpingSpeed = 0.3f;
    private List<RoomScript> selectedRooms = new List<RoomScript>();
    public static WaterPumpsRepairs Instance { get; private set; }
    private bool isRepairingHull = false;
    [SerializeField] private GameObject Submarine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    public void ChangeRoomSelected(RoomScript room)
    {
        if (!selectedRooms.Contains(room))
        {
            selectedRooms.Add(room);
        }else
        {
            selectedRooms.Remove(room);
        }
        //Debug.Log("Selected rooms count: " + selectedRooms.Count);
    }
    public void RepairingHull()
    {
        isRepairingHull = !isRepairingHull;
    }
    private void Update()
    {
        if (isRepairingHull && PowerManager.Instance.IsPowered(PowerCircuit.Repairs))
        {
            FloatingObject floatingObject = Submarine.GetComponent<FloatingObject>();
            //Debug.Log("Repairing hull, current health: " + floatingObject.HullHealth);
            if (floatingObject != null)
            {
                floatingObject.HullHealth += repairSpeed * Time.deltaTime;
                floatingObject.HullHealth = Mathf.Clamp(floatingObject.HullHealth, 0f, 100f);
            }
        }
    }
    public float PumpingSpeedInRoom(RoomScript room)
    {
        if (!selectedRooms.Contains(room) || !PowerManager.Instance.IsPowered(PowerCircuit.Pumps) || isRepairingHull)
        {
            return 0f;
        }
        int floodedSelectedRoomsCount = 0;
        foreach (RoomScript rm in selectedRooms)
        {
            if (rm.FloodLevel > 0f)
            {
                floodedSelectedRoomsCount++;
            }
        }
        if (floodedSelectedRoomsCount == 0)
        {
            return 0f;
        }
        return pumpingSpeed / floodedSelectedRoomsCount;
    }
    public float RepairingSpeedInRoom(RoomScript room)
    {
        if (!selectedRooms.Contains(room) || !PowerManager.Instance.IsPowered(PowerCircuit.Repairs) || isRepairingHull)
        {
            return 0f;
        }
        int damagedSelectedRoomsCount = 0;
        foreach (RoomScript rm in selectedRooms)
        {
            if (rm.DamageLevel > 0f)
            {
                damagedSelectedRoomsCount++;
            }
        }
        if (damagedSelectedRoomsCount == 0)
        {
            return 0f;
        }
        return repairSpeed / damagedSelectedRoomsCount;
    }
}
