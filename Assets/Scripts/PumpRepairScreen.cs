using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct DoorButton
{
    public Button button;
    public DoorInteractable doorInteractable;
    public HatchInteractable hatchInteractable;
}
[System.Serializable]
public struct RoomPanel
{
    public Image panel;
    public RoomScript room;
    public Image waterLevelPanel;
    public Image damageLevelPanel;
}
[System.Serializable]
public struct HullHealthBar
{
    public Image hullHealthBar;
    public Image hullHealthFill;
}
public class PumpRepairScreen : MonoBehaviour
{
    [SerializeField] private Color DoorOpenColor = Color.red;
    [SerializeField] private Color DoorClosedColor = Color.green;
    [SerializeField] private DoorButton[] doorButtons;
    [SerializeField] private RoomPanel[] roomPanels;
    [SerializeField] private TMP_Text pumpButtonText;
    [SerializeField] private TMP_Text repairButtonText;
    [SerializeField] private HullHealthBar hullHealthBar;
    [SerializeField] private GameObject Submarine;
    private void Awake()
    {
        for (int i = 0; i < roomPanels.Length; i++)
        {
            if (roomPanels[i].panel != null)
            {
                GameObject waterLevelPanelGO = new GameObject("WaterLevelPanel");
                waterLevelPanelGO.transform.SetParent(roomPanels[i].panel.transform);
                Vector3 pos = waterLevelPanelGO.transform.localPosition;
                pos.z = 0f;
                // the size should be 90 percent of the parent panel
                waterLevelPanelGO.transform.localPosition = pos;
                Image waterLevelImage = waterLevelPanelGO.AddComponent<Image>();
                waterLevelImage.color = Color.blue;
                RectTransform rt = waterLevelPanelGO.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(0f, 0f);
                rt.anchoredPosition = new Vector2(0f, 0f);
                rt.localScale = new Vector3(0.7f, 1f, 1f);
                rt.localRotation = Quaternion.identity;
                roomPanels[i].waterLevelPanel = waterLevelImage;

                GameObject damageLevelPanelGO = new GameObject("DamageLevelPanel");
                damageLevelPanelGO.transform.SetParent(roomPanels[i].panel.transform);
                pos = damageLevelPanelGO.transform.localPosition;
                pos.z = 0f;
                damageLevelPanelGO.transform.localPosition = pos;
                Image damageLevelImage = damageLevelPanelGO.AddComponent<Image>();
                damageLevelImage.color = Color.brown;
                rt = damageLevelPanelGO.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.sizeDelta = new Vector2(0f, 10f);
                rt.anchoredPosition = new Vector2(0f, 0f);
                rt.localScale = Vector3.one;
                rt.localRotation = Quaternion.identity;
                roomPanels[i].damageLevelPanel = damageLevelImage;
            }
            
        }

        if (hullHealthBar.hullHealthBar != null)
        {
            GameObject hullHealthFillGO = new GameObject("HullHealthFill");
            hullHealthFillGO.transform.SetParent(hullHealthBar.hullHealthBar.transform);
            Image hullHealthFillImage = hullHealthFillGO.AddComponent<Image>();
            hullHealthFillImage.color = Color.red;
            RectTransform rt = hullHealthFillGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 0.5f);
            rt.sizeDelta = new Vector2(0f, 0f);
            rt.anchoredPosition = new Vector2(0f, 0f);
            rt.localScale = new Vector3(1f, 0.7f, 1f);
            rt.localRotation = Quaternion.identity;
            Vector3 pos = hullHealthFillGO.transform.localPosition;
            pos.z = 0f;
            hullHealthFillGO.transform.localPosition = pos;
            hullHealthBar.hullHealthFill = hullHealthFillImage;
        }
    }
    public void OpenDoor(Button button)
    {
        //Debug.Log("OpenDoor called");
        foreach (DoorButton doorButton in doorButtons)
        {
            if (doorButton.button == button && doorButton.doorInteractable != null)
            {
                doorButton.doorInteractable.Interact();
                break;
            } else if (doorButton.button == button && doorButton.hatchInteractable != null)
            {
                doorButton.hatchInteractable.Interact();
                break;
            }
        }
    }
    public void ChangeRoomSelected(RoomScript room)
    {
        //Debug.Log("ChangeRoomSelected called for room: " + room.name);
        foreach (RoomPanel roomPanel in roomPanels)
        {
            if (roomPanel.room == room)
            {
                if (roomPanel.panel != null)
                {
                    Color currentColor = roomPanel.panel.color;
                    if (currentColor == Color.white)
                    {
                        roomPanel.panel.color = Color.yellow;
                    }
                    else
                    {
                        roomPanel.panel.color = Color.white;
                    }
                    WaterPumpsRepairs.Instance.ChangeRoomSelected(room);
                }
                break;
            }
        }
    }
    public void RepairHull()
    {
        WaterPumpsRepairs.Instance.RepairingHull();
        if (hullHealthBar.hullHealthBar != null)
        {
            Color currentColor = hullHealthBar.hullHealthBar.color;
            if (currentColor == Color.white)
            {
                hullHealthBar.hullHealthBar.color = Color.yellow;
            }
            else
            {
                hullHealthBar.hullHealthBar.color = Color.white;
            }
        }
    }
    private void Update()
    {
        pumpButtonText.text = PowerManager.Instance.IsPowered(PowerCircuit.Pumps) ? "On" : "Off";
        repairButtonText.text = PowerManager.Instance.IsPowered(PowerCircuit.Repairs) ? "On" : "Off";
        foreach (DoorButton doorButton in doorButtons)
        {
            if (doorButton.doorInteractable != null)
            {
                Image buttonImage = doorButton.button.GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.color = doorButton.doorInteractable.IsDoorOpen() ? DoorOpenColor : DoorClosedColor;
                }
            }
            if (doorButton.hatchInteractable != null)
            {
                Image buttonImage = doorButton.button.GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.color = doorButton.hatchInteractable.IsHatchOpen() ? DoorOpenColor : DoorClosedColor;
                }
            }
        }
        foreach (RoomPanel roomPanel in roomPanels)
        {
            if (roomPanel.room != null && roomPanel.panel != null)
            {
                if (roomPanel.waterLevelPanel != null)
                {
                    RectTransform rt = roomPanel.waterLevelPanel.GetComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(rt.sizeDelta.x, roomPanel.room.FloodLevel * roomPanel.panel.rectTransform.rect.height);
                }
                if (roomPanel.damageLevelPanel != null)
                {
                    RectTransform rt = roomPanel.damageLevelPanel.GetComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(roomPanel.room.DamageLevel * roomPanel.panel.rectTransform.rect.width, rt.sizeDelta.y);
                }
            }
        }
        // updating the hull health bar fill based on the health using the health in the floating object script
        if (hullHealthBar.hullHealthFill != null && Submarine != null)
        {
            FloatingObject floatingObject = Submarine.GetComponent<FloatingObject>();
            if (floatingObject != null)
            {
                float health = floatingObject.HullHealth;
                float damagePercentage = 1f - Mathf.Clamp01(health / floatingObject.MaxHullHealth);

                RectTransform fillRt = hullHealthBar.hullHealthFill.GetComponent<RectTransform>();
                RectTransform barRt = hullHealthBar.hullHealthBar.GetComponent<RectTransform>();

                fillRt.sizeDelta = new Vector2(
                    barRt.rect.width * damagePercentage,
                    fillRt.sizeDelta.y
                );
            }
        }

    }
}
