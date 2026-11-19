using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Unity.VisualScripting;

public class MapPanel : MonoBehaviour
{
    [SerializeField] private Image mapImage;
    [SerializeField] private TMP_Text mapSizeText;
    [SerializeField] private float minMapSize = 700f;
    [SerializeField] private float maxMapSize = 7000f;
    [SerializeField] private GameObject Submarine;
    [SerializeField] private SpotingManager spottingManager;
    [SerializeField] private GameObject redDotPrefab;
    [SerializeField] private GameObject darkRedDotPrefab;
    [SerializeField] private GameObject blueDotPrefab;
    [SerializeField] private GameObject yellowDotPrefab;
    [SerializeField] private GameObject lineObject;
    [SerializeField] private bool showDronesOnMap = true;
    [SerializeField] private bool showTorpedosOnMap = true;
    [SerializeField] private bool updateLineOnMap = false;

    private float mapSize = 1000f;
    private float lineAngleDegrees = 0f;

    private List<GameObject> objectsOnDisplayRed = new List<GameObject>();
    private List<GameObject> objectsOnDisplayDarkRed = new List<GameObject>();
    private List<GameObject> objectsOnDisplayBlue = new List<GameObject>();
    private List<GameObject> objectsOnDisplayYellow = new List<GameObject>();
    private void Start()
    {
        mapSizeText.text = mapSize.ToString("F0") + "m";
        //Debug.Log("map image rect: " + mapImage.rectTransform.rect);
    }
    public void SetLineAngle(float angle)
    {
        lineAngleDegrees = angle;
    }
    public void SetMapSize(float change)
    {
        //Debug.Log($"Changing map size by {change}. Current size: {mapSize}");
        mapSize += change;
        if (mapSize < minMapSize)
        {
            mapSize = minMapSize;
        }
        else if (mapSize > maxMapSize)
        {
            mapSize = maxMapSize;
        }
        mapSizeText.text = mapSize.ToString("F0") + "m";
    }
    private void UpdateObjectsOnDisplay(int spotedObjectsCount, List<GameObject> onDisplay, GameObject prefab)
    {
        if (spotedObjectsCount > onDisplay.Count)
        {
            for (int i = onDisplay.Count; i < spotedObjectsCount; i++)
            {
                GameObject newDot = Instantiate(prefab, mapImage.transform);
                onDisplay.Add(newDot);
            }
        }
        else if (spotedObjectsCount < onDisplay.Count)
        {
            for (int i = onDisplay.Count - 1; i >= spotedObjectsCount; i--)
            {
                Destroy(onDisplay[i]);
                onDisplay.RemoveAt(i);
            }
        }
    }
    private float ConvertRange(float value, float fromMin, float fromMax, float toMin, float toMax)
    {
        return (value - fromMin) / (fromMax - fromMin) * (toMax - toMin) + toMin;
    }
    private void Update()
    {
        List<GameObject> spotedObjects = spottingManager.GetSpotedObjects();
        
        for (int i = spotedObjects.Count - 1; i >= 0; i--){
            GameObject obj = spotedObjects[i];
            if (Vector3.Distance(obj.transform.position, Submarine.transform.position) > mapSize)
            {
                spotedObjects.RemoveAt(i);
            }
        }
        UpdateObjectsOnDisplay(spotedObjects.Count, objectsOnDisplayRed, redDotPrefab);
        for (int i = 0; i < spotedObjects.Count; i++)
        {
            GameObject obj = spotedObjects[i];
            Vector3 objPosition = obj.transform.position;
            objPosition -= Submarine.transform.position;
            Vector3 rotatedPosition = Quaternion.Euler(0, -Submarine.transform.eulerAngles.y, 0) * objPosition;
            float xPos = ConvertRange(rotatedPosition.x, -mapSize, mapSize, -mapImage.rectTransform.rect.width / 2, mapImage.rectTransform.rect.width / 2);
            float yPos = ConvertRange(rotatedPosition.z, -mapSize, mapSize, -mapImage.rectTransform.rect.height / 2, mapImage.rectTransform.rect.height / 2);
            objectsOnDisplayRed[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
        }
        List<RecentlyLostObject> recentlyLostObjects = spottingManager.GetRecentlyLostObjects();
        for (int i = recentlyLostObjects.Count - 1; i >= 0; i--){
            GameObject obj = recentlyLostObjects[i].obj;
            if (Vector3.Distance(obj.transform.position, Submarine.transform.position) > mapSize)
            {
                recentlyLostObjects.RemoveAt(i);
            }
        }
        UpdateObjectsOnDisplay(recentlyLostObjects.Count, objectsOnDisplayDarkRed, darkRedDotPrefab);
        for (int i = 0; i < recentlyLostObjects.Count; i++)
        {
            GameObject obj = recentlyLostObjects[i].obj;
            Vector3 objPosition = obj.transform.position;
            objPosition -= Submarine.transform.position;
            Vector3 rotatedPosition = Quaternion.Euler(0, -Submarine.transform.eulerAngles.y, 0) * objPosition;
            float xPos = ConvertRange(rotatedPosition.x, -mapSize, mapSize, -mapImage.rectTransform.rect.width / 2, mapImage.rectTransform.rect.width / 2);
            float yPos = ConvertRange(rotatedPosition.z, -mapSize, mapSize, -mapImage.rectTransform.rect.height / 2, mapImage.rectTransform.rect.height / 2);
            objectsOnDisplayDarkRed[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
        }
        if (showDronesOnMap){    
            List<GameObject> drones = SubDroneControl.Instance.GetDrones();
            for (int i = drones.Count - 1; i >= 0; i--){
                GameObject obj = drones[i];
                if (Vector3.Distance(obj.transform.position, Submarine.transform.position) > mapSize)
                {
                    drones.RemoveAt(i);
                }
            }
            UpdateObjectsOnDisplay(drones.Count, objectsOnDisplayBlue, blueDotPrefab);
            for (int i = 0; i < drones.Count; i++)
            {
                GameObject obj = drones[i];
                Vector3 objPosition = obj.transform.position;
                objPosition -= Submarine.transform.position;
                Vector3 rotatedPosition = Quaternion.Euler(0, -Submarine.transform.eulerAngles.y, 0) * objPosition;
                float xPos = ConvertRange(rotatedPosition.x, -mapSize, mapSize, -mapImage.rectTransform.rect.width / 2, mapImage.rectTransform.rect.width / 2);
                float yPos = ConvertRange(rotatedPosition.z, -mapSize, mapSize, -mapImage.rectTransform.rect.height / 2, mapImage.rectTransform.rect.height / 2);
                objectsOnDisplayBlue[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
            }
        }
        if (showTorpedosOnMap){    
            List<GameObject> torpedos = TorpedoManager.Instance.GetTorpedos();
            for (int i = torpedos.Count - 1; i >= 0; i--){
                GameObject obj = torpedos[i];
                if (Vector3.Distance(obj.transform.position, Submarine.transform.position) > mapSize)
                {
                    torpedos.RemoveAt(i);
                }
            }
            UpdateObjectsOnDisplay(torpedos.Count, objectsOnDisplayYellow, yellowDotPrefab);
            for (int i = 0; i < torpedos.Count; i++)
            {
                GameObject obj = torpedos[i];
                Vector3 objPosition = obj.transform.position;
                objPosition -= Submarine.transform.position;
                Vector3 rotatedPosition = Quaternion.Euler(0, -Submarine.transform.eulerAngles.y, 0) * objPosition;
                float xPos = ConvertRange(rotatedPosition.x, -mapSize, mapSize, -mapImage.rectTransform.rect.width / 2, mapImage.rectTransform.rect.width / 2);
                float yPos = ConvertRange(rotatedPosition.z, -mapSize, mapSize, -mapImage.rectTransform.rect.height / 2, mapImage.rectTransform.rect.height / 2);
                objectsOnDisplayYellow[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
            }
        }
        if (updateLineOnMap)
        {
            if (lineObject != null)
            {
                lineObject.transform.localRotation = Quaternion.Euler(0f, 0f, -lineAngleDegrees);
            }
        }
    }
}
