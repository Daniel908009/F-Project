using UnityEngine;
using UnityEngine.UI;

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

public class PumpRepairScreen : MonoBehaviour
{
    [SerializeField] private Color DoorOpenColor = Color.red;
    [SerializeField] private Color DoorClosedColor = Color.green;
    [SerializeField] private DoorButton[] doorButtons;
    [SerializeField] private RoomPanel[] roomPanels;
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
                waterLevelPanelGO.transform.localPosition = pos;
                Image waterLevelImage = waterLevelPanelGO.AddComponent<Image>();
                waterLevelImage.color = Color.blue;
                RectTransform rt = waterLevelPanelGO.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 0f);
                rt.anchorMax = new Vector2(1f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.sizeDelta = new Vector2(0f, 0f);
                rt.anchoredPosition = new Vector2(0f, 0f);
                rt.localScale = Vector3.one;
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
    private void Update()
    {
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
    }
}
