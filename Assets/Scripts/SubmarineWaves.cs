using UnityEngine;

public class SubmarineWaves : FloatingObject
{
    private Vector3 lastTransform;
    
    private Quaternion lastRotation;

    [SerializeField] protected float fadeStartDistance = 0f;
    [SerializeField] protected float fadeEndDistance = -10f;
    private Autopilot autopilot;

    public static SubmarineWaves Instance { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
        if (autopilot == null)
        {
            autopilot = GetComponent<Autopilot>();
        }
        if (autopilot != null)
            autopilot.ChangeAutopilotStatus(false);

        rBody.solverIterations = 12;
        rBody.solverVelocityIterations = 8;
    }
    private void Start()
    {
        lastTransform = rBody.position;
        lastRotation = rBody.rotation;
    }
    private void FixedUpdate()
    {
        var (averageWaveHeight, posA, posB, posC, posD) = GetAverageHeight(samplePointA.position, samplePointB.position, samplePointC.position, samplePointD.position);

        if (PowerManager.Instance != null && PowerManager.Instance.IsPowered(PowerCircuit.Engines) && !PortHandler.Instance.IsDocked())
        {
            currentDepth = Mathf.MoveTowards(currentDepth, desiredDepth, Time.fixedDeltaTime * depthChangeSpeed);
            currentSpeed = Mathf.MoveTowards(currentSpeed, desiredSpeed, Time.fixedDeltaTime * speedChangeSpeed);
            currentTurning = Mathf.MoveTowards(currentTurning, desiredTurning, Time.fixedDeltaTime * turningChangeSpeed);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, Time.fixedDeltaTime * speedChangeSpeed);
            currentTurning = Mathf.MoveTowards(currentTurning, 0f, Time.fixedDeltaTime * turningChangeSpeed);
        }
        //Debug.Log("sinking variable: " + GetSinkingVariable());
        float sinkingVariable = GetSinkingVariable();
        if (PowerManager.Instance != null && !PowerManager.Instance.IsPowered(PowerCircuit.Engines))
        {
            sinkingVariable -= 1f;
            if (sinkingVariable < 0f)
            {
                sinkingVariable = 0f;
            }
        }
        currentDepth += Time.fixedDeltaTime * sinkingVariable;

        float waveInfluence = Mathf.InverseLerp(fadeEndDistance, fadeStartDistance, -currentDepth);
        waveInfluence = Mathf.SmoothStep(0f, 1f, waveInfluence);
        
        Vector3 waterNormal = GetWaterNormal(posA, posB, posC, posD, waveInfluence);

        rBody.MoveRotation(RotateFunction(waterNormal));
        Quaternion currentRotation = rBody.rotation;
        Quaternion rotationDelta = currentRotation * Quaternion.Inverse(lastRotation);

        Vector3 newPosition = rBody.position;

        float targetY = Mathf.Lerp(
            rBody.position.y,
            averageWaveHeight * waveInfluence - FloatingOffset - currentDepth,
            speedOfTargetYChange * Time.fixedDeltaTime);
        //Debug.Log("submarine current depth: " + currentDepth + " sinking variable: " + sinkingVariable);

        newPosition.y = Mathf.Lerp(
            newPosition.y,
            targetY,
            Time.fixedDeltaTime * 2f);

        newPosition += rBody.rotation * Vector3.forward 
                    * currentSpeed 
                    * Time.fixedDeltaTime;
        //Debug.Log("new Position: " + newPosition);
        //Debug.Log("Submarine Position: " + rBody.position);
        rBody.MovePosition(newPosition); 

        if (PlayerMovement.Instance != null)
            PlayerMovement.Instance.ApplySubRotation(rotationDelta, lastTransform);

        lastRotation = currentRotation;
        Vector3 difference = rBody.position - lastTransform;
        //Debug.Log($"Submarine Position: {rBody.position}, Last Position: {lastTransform}, Difference: {difference}");
        if (PlayerMovement.Instance != null)
            PlayerMovement.Instance.MoveWithSub(difference);
        //Debug.Log($"Sub Movement from sub script: {difference}");
        lastTransform = rBody.position;
    }
    public void ChangePositionByOffset(Vector3 offset)
    {
        lastTransform -= offset;
    }
    public GameObject GetSubmarine()
    {
        return this.gameObject;
    }
}
