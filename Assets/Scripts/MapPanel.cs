using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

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
    [SerializeField] private GameObject greenDotPrefab;
    [SerializeField] private GameObject lineObject;
    [SerializeField] private GameObject passiveSpotedPrefab;
    [SerializeField] private GameObject selectedTargetHighlight;
    [SerializeField] private bool showEnemyShipsOnMap = true;
    [SerializeField] private bool showDronesOnMap = true;
    [SerializeField] private bool showTorpedosOnMap = true;
    [SerializeField] private bool updateLineOnMap = false;
    [SerializeField] private bool showPassiveSpottedObjects = false;
    [SerializeField] private bool showBuildingsOnMap = false;
    [SerializeField] private bool showRocketsOnMap = false;

    [SerializeField] private float mapSize = 1000f;
    [SerializeField] private TorpedoManager torpedoManager;
    private float lineAngleDegrees = 0f;
    private GameObject selectedTarget;

    private List<GameObject> objectsOnDisplayRed = new List<GameObject>();
    private List<GameObject> objectsOnDisplayDarkRed = new List<GameObject>();
    private List<GameObject> objectsOnDisplayBlue = new List<GameObject>();
    private List<GameObject> objectsOnDisplayYellow = new List<GameObject>();
    private List<GameObject> objectsOnDisplayGreen = new List<GameObject>();
    private List<GameObject> objectsOnDisplayPassive = new List<GameObject>();
    private void Start()
    {
        mapSizeText.text = mapSize.ToString("F0") + "m";
        //Debug.Log("map image rect: " + mapImage.rectTransform.rect);
        
        if (selectedTargetHighlight != null){
            selectedTargetHighlight.SetActive(false);
        }
    }
    public float GetMapSize()
    {
        return mapSize;
    }
    public void SetSelectedTarget(GameObject target)
    {
        selectedTarget = target;
        if (selectedTargetHighlight != null){
            selectedTargetHighlight.SetActive(true);
        }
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
        if (showEnemyShipsOnMap)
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
            List<GameObject> torpedos = torpedoManager.GetTorpedos();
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
        if (showPassiveSpottedObjects)
        {
            List<Vector3> passiveSpotedObjects = spottingManager.GetPassiveSpotedObjects();
            //Debug.Log("Passive spotted objects count: " + passiveSpotedObjects.Count);
            //return;
            UpdateObjectsOnDisplay(passiveSpotedObjects.Count, objectsOnDisplayPassive, passiveSpotedPrefab);
            Vector3 floatingOriginOffset = FloatingOrigin.Instance.GetOffsetPosition();
            Vector3 submarinePosition = Submarine.transform.position;
            for (int i = 0; i < passiveSpotedObjects.Count; i++)
            {
                Vector3 obj = passiveSpotedObjects[i];
                Vector3 directionToObj = new Vector3(
                    obj.x - submarinePosition.x - floatingOriginOffset.x,
                    0f,
                    obj.y - submarinePosition.z - floatingOriginOffset.z);
                Vector3 targetPosition = submarinePosition + directionToObj.normalized * (mapSize / 3);
                Vector3 objPosition = targetPosition;
                objPosition -= Submarine.transform.position;
                Vector3 rotatedPosition = Quaternion.Euler(0, -Submarine.transform.eulerAngles.y, 0) * objPosition;
                float xPos = ConvertRange(rotatedPosition.x, -mapSize, mapSize, -mapImage.rectTransform.rect.width / 2, mapImage.rectTransform.rect.width / 2);
                float yPos = ConvertRange(rotatedPosition.z, -mapSize, mapSize, -mapImage.rectTransform.rect.height / 2, mapImage.rectTransform.rect.height / 2);
                objectsOnDisplayPassive[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
                float angleToSubmarine = Mathf.Atan2(directionToObj.x, directionToObj.z) * Mathf.Rad2Deg;
                objectsOnDisplayPassive[i].transform.localRotation = Quaternion.Euler(0f, 0f, -angleToSubmarine + 90f + Submarine.transform.eulerAngles.y);
            }
        }
        if (showBuildingsOnMap)
        {
            List<GameObject> enemyBuildings = BuildingManager.Instance.GetEnemyBuildings();
            //Debug.Log("Enemy buildings count: " + enemyBuildings.Count);
            for (int i = enemyBuildings.Count - 1; i >= 0; i--){
                if (Vector3.Distance(enemyBuildings[i].transform.position, Submarine.transform.position) > mapSize)
                {
                    enemyBuildings.RemoveAt(i);
                }
            }
            //Debug.Log("Enemy buildings count after filtering: " + enemyBuildings.Count);
            UpdateObjectsOnDisplay(enemyBuildings.Count, objectsOnDisplayRed, redDotPrefab);
            bool selectedTargetStillExists = false;
            for (int i = 0; i < enemyBuildings.Count; i++)
            {
                GameObject obj = enemyBuildings[i];
                Vector3 objPosition = obj.transform.position;
                objPosition -= Submarine.transform.position;
                Vector3 rotatedPosition = Quaternion.Euler(0, -Submarine.transform.eulerAngles.y, 0) * objPosition;
                float xPos = ConvertRange(rotatedPosition.x, -mapSize, mapSize, -mapImage.rectTransform.rect.width / 2, mapImage.rectTransform.rect.width / 2);
                float yPos = ConvertRange(rotatedPosition.z, -mapSize, mapSize, -mapImage.rectTransform.rect.height / 2, mapImage.rectTransform.rect.height / 2);
                objectsOnDisplayRed[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
                //Debug.Log("Selected target: "+ selectedTarget);
                if (selectedTarget == obj)
                {
                    selectedTargetStillExists = true;
                    if (selectedTargetHighlight != null){
                        selectedTargetHighlight.GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
                    }
                }
            }
            if (!selectedTargetStillExists)
            {
                if (selectedTargetHighlight != null){
                    selectedTargetHighlight.SetActive(false);
                }
            }
            List<GameObject> friendlyBuildings = BuildingManager.Instance.GetFriendlyBuildings();
            //Debug.Log("Friendly buildings count: " + friendlyBuildings.Count);
            for (int i = friendlyBuildings.Count - 1; i >= 0; i--){
                if (Vector3.Distance(friendlyBuildings[i].transform.position, Submarine.transform.position) > mapSize)
                {
                    friendlyBuildings.RemoveAt(i);
                }
            }
            //Debug.Log("Friendly buildings count after filtering: " + friendlyBuildings.Count);
            UpdateObjectsOnDisplay(friendlyBuildings.Count, objectsOnDisplayGreen, greenDotPrefab);
            for (int i = 0; i < friendlyBuildings.Count; i++)
            {
                Vector3 objPosition = friendlyBuildings[i].transform.position;
                objPosition -= Submarine.transform.position;
                Vector3 rotatedPosition = Quaternion.Euler(0, -Submarine.transform.eulerAngles.y, 0) * objPosition;
                float xPos = ConvertRange(rotatedPosition.x, -mapSize, mapSize, -mapImage.rectTransform.rect.width / 2, mapImage.rectTransform.rect.width / 2);
                float yPos = ConvertRange(rotatedPosition.z, -mapSize, mapSize, -mapImage.rectTransform.rect.height / 2, mapImage.rectTransform.rect.height / 2);
                objectsOnDisplayGreen[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
            }
        }
        if (showRocketsOnMap)
        {
            List<GameObject> rockets = RocketsManager.Instance.GetRockets();
            for (int i = rockets.Count - 1; i >= 0; i--){
                GameObject obj = rockets[i];
                if (Vector3.Distance(obj.transform.position, Submarine.transform.position) > mapSize)
                {
                    rockets.RemoveAt(i);
                }
            }
            UpdateObjectsOnDisplay(rockets.Count, objectsOnDisplayBlue, blueDotPrefab);
            for (int i = 0; i < rockets.Count; i++)
            {
                GameObject obj = rockets[i];
                Vector3 objPosition = obj.transform.position;
                objPosition -= Submarine.transform.position;
                Vector3 rotatedPosition = Quaternion.Euler(0, -Submarine.transform.eulerAngles.y, 0) * objPosition;
                float xPos = ConvertRange(rotatedPosition.x, -mapSize, mapSize, -mapImage.rectTransform.rect.width / 2, mapImage.rectTransform.rect.width / 2);
                float yPos = ConvertRange(rotatedPosition.z, -mapSize, mapSize, -mapImage.rectTransform.rect.height / 2, mapImage.rectTransform.rect.height / 2);
                objectsOnDisplayBlue[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(xPos, yPos);
            }
        }
    }
}
