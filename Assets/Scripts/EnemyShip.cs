using UnityEngine;

public class EnemyShip : FloatingObject
{
    [SerializeField] private SimplifiedEnemyShipData simplifiedData;
    [SerializeField] private Vector3 shipSize = new Vector3(10f, 5f, 30f);
    private Autopilot autopilot;
    public Vector3 SpawnCheckSize => shipSize;
    public float SpawnFloatOffset => FloatingOffset;
    private AudioSource engineSound;
    private SonarObject sonarObject;
    private bool manualSonar = false;
    [SerializeField] private SpotingManager spotingManager;

    public void Initialize(SimplifiedEnemyShipData data, SpotingManager manager)
    {
        simplifiedData = data;
        spotingManager = manager;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, shipSize);
    }
    public SimplifiedEnemyShipData GetSimplifiedData()
    {
        return simplifiedData;
    }
    private void Awake()
    {
        autopilot = GetComponent<Autopilot>();
        sonarObject = GetComponentInChildren<SonarObject>();
    }
    private void Start()
    {
        if (aliance == Aliance.friendly)
        {
            logoProjector.material = friendlyMaterial;
        }
        else if (aliance == Aliance.hostile)
        {
            logoProjector.material = hostileMaterial;
        }
        //EnableSonar();
    }
    public void ReceivedHit(Vector2 directionOfHit)
    {
        sonarObject.SetSonarActive(true);
        autopilot.SetTargetDirection(directionOfHit);
    }
    public void EnableSonar()
    {
        sonarObject.SetSonarActive(true);
        manualSonar = true;
    }
    public bool IsSonarActive()
    {
        return sonarObject.IsSonarActive();
    }
    public void DisableSonar()
    {
        sonarObject.SetSonarActive(false);
    }
    private void Update()
    {
        if (engineSound != null)
        {
            engineSound.pitch = TimeControl.Instance.GetTimeScale();
        }
        if (spotingManager != null && sonarObject != null && !manualSonar && sonarObject.IsSonarActive())
        {
            if (!spotingManager.HasSpottedSubmarine() || Vector3.Distance(transform.position, SubmarineWaves.Instance.GetSubmarine().transform.position) > 3000f)
            {
                sonarObject.SetSonarActive(false);
            }
        }
    }
    private void FixedUpdate()
    {

        currentSpeed = Mathf.MoveTowards(currentSpeed, desiredSpeed, Time.fixedDeltaTime * speedChangeSpeed);
        currentTurning = Mathf.MoveTowards(currentTurning, desiredTurning, Time.fixedDeltaTime * turningChangeSpeed);

        var (averageWaveHeight, posA, posB, posC, posD) = GetAverageHeight(samplePointA.position, samplePointB.position, samplePointC.position, samplePointD.position);

        Vector3 waterNormal = GetWaterNormal(posA, posB, posC, posD);
        rBody.MoveRotation(RotateFunction(waterNormal));

        Vector3 newPosition = rBody.position;

        float sinkingVariable = GetSinkingVariable();
        //Debug.Log("current depth: " + currentDepth + " sinking variable: " + sinkingVariable);
        currentDepth = Mathf.MoveTowards(currentDepth, desiredDepth, Time.fixedDeltaTime * depthChangeSpeed);
        currentDepth += Time.fixedDeltaTime * sinkingVariable;
        float targetY = Mathf.Lerp(
            rBody.position.y,
            averageWaveHeight - FloatingOffset - currentDepth,
            speedOfTargetYChange * Time.fixedDeltaTime);


        newPosition.y = Mathf.Lerp(
            newPosition.y,
            targetY,
            Time.fixedDeltaTime * 2f);

        newPosition += rBody.rotation * Vector3.forward 
                    * currentSpeed 
                    * Time.fixedDeltaTime;
        rBody.MovePosition(newPosition);

        Vector3 offset = FloatingOrigin.Instance.GetOffsetPosition();
        simplifiedData.Position = new Vector2(transform.position.x + offset.x, transform.position.z + offset.z);
        simplifiedData.route = autopilot.GetAllTargetPositions();
        EnemyShipCreator.Instance.UpdateSimplifiedEnemyShipData(simplifiedData);
    }
}
