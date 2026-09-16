using UnityEngine;
using System.Collections.Generic;

public class WaterPumpsRepairs : MonoBehaviour
{
    private bool isRepairing = false;
    public bool IsRepairing { set { isRepairing = value; } get { return isRepairing; } }
    [SerializeField] private float repairSpeed = 0.3f;
    private bool isPumping = false;
    public bool IsPumping { set { isPumping = value; } get { return isPumping; } }
    [SerializeField] private float pumpingSpeed = 0.3f;
    private List<RoomScript> selectedRooms = new List<RoomScript>();
    public static WaterPumpsRepairs Instance { get; private set; }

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
    }
    public RoomScript[] GetSelectedRooms()
    {
        return selectedRooms.ToArray();
    }
    public float PumpingSpeedInRoom()
    {
        int floodedSelectedRoomsCount = 0;
        foreach (RoomScript room in selectedRooms)
        {
            if (room.FloodLevel > 0f)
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
    public float RepairingSpeedInRoom()
    {
        int damagedSelectedRoomsCount = 0;
        foreach (RoomScript room in selectedRooms)
        {
            if (room.DamageLevel > 0f)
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
