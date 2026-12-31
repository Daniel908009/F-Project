using System;
using UnityEngine;

using System.Collections.Generic;

public class Autopilot : MonoBehaviour
{
    [SerializeField] private List<Vector2> TargetPositions;
    [SerializeField] private Vector2 TargetDirection;
    [SerializeField] private GameObject CastOrigin;
    [SerializeField] private float SphereCastRadius = 5f;
    [SerializeField] private float SphereCastDistance = 150f;
    [SerializeField] private float MarginOfError = 150f;
    private FloatingObject floatingObject;
    [SerializeField] private bool isAutopilotEnabled = true;
    [SerializeField] private bool positionSet = false;
    [SerializeField] private bool directionSet = false;
    [SerializeField] private bool TargetAchieved = false;
    [SerializeField] private bool onlyOneTargetAllowed = false;
    private float WorldWidth;
    private float WorldHeight;
    private void Awake()
    {
        floatingObject = GetComponent<FloatingObject>();
    }
    private void Start()
    {
        WorldWidth = ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksX();
        WorldHeight = ChunkManager.Instance.GetChunkSize() * ChunkManager.Instance.GetNumberOfChunksZ();
    }
    public void ChangeAutopilotStatus(bool status)
    {
        isAutopilotEnabled = status;
    }
    public bool GetAutopilotStatus()
    {
        return isAutopilotEnabled;
    }
    public void SetTargetDirection(Vector2 direction)
    {
        directionSet = true;
        positionSet = false;
        TargetDirection = direction;
        isAutopilotEnabled = true;
    }
    public void SetTargetPosition(Vector2 position)
    {
        positionSet = true;
        directionSet = false;
        TargetAchieved = false;
        if (onlyOneTargetAllowed)
        {
            TargetPositions.Clear();
        }
        TargetPositions.Add(position);
    }
    public void SetTargetPositions(Vector2[] positions)
    {
        TargetPositions.Clear();
        if (positions != null)
        {
            TargetPositions.AddRange(positions);
        }

        positionSet = TargetPositions.Count > 0;
        directionSet = false;
        TargetAchieved = !positionSet;
        if (positionSet)
        {
            isAutopilotEnabled = true;
        }
    }
    public Vector2 GetTargetPosition()
    {
        if (TargetPositions.Count > 0)
        {
            return TargetPositions[0];
        }
        else
        {
            return Vector2.zero;
        }
    }
    public Vector2[] GetAllTargetPositions()
    {
        return TargetPositions.ToArray();
    }
    private int collisionCheckResult = 0;
    private void FixedUpdate()
    {
        if (floatingObject != null && isAutopilotEnabled)
        {
            collisionCheckResult = CollisionCheck();
        }
    }
    private void OnDrawGizmos()
    {
        if (CastOrigin == null)
        {
            return;
        }
        Gizmos.color = Color.red;
        Vector3 origin = CastOrigin.transform.position;
        Vector3 direction = CastOrigin.transform.forward;
        Gizmos.DrawWireSphere(origin, SphereCastRadius);
        Gizmos.DrawLine(origin, origin + direction * SphereCastDistance);
        Gizmos.DrawWireSphere(origin + direction * SphereCastDistance, SphereCastRadius);
        Vector3 rightDirection = Quaternion.Euler(0, 45, 0) * direction;
        Gizmos.DrawWireSphere(origin, SphereCastRadius);
        Gizmos.DrawLine(origin, origin + rightDirection * SphereCastDistance);
        Gizmos.DrawWireSphere(origin + rightDirection * SphereCastDistance, SphereCastRadius);
        Vector3 leftDirection = Quaternion.Euler(0, -45, 0) * direction;
        Gizmos.DrawWireSphere(origin, SphereCastRadius);
        Gizmos.DrawLine(origin, origin + leftDirection * SphereCastDistance);
        Gizmos.DrawWireSphere(origin + leftDirection * SphereCastDistance, SphereCastRadius);
    }
    private int CollisionCheck()
    {
        float distanceToHit = Mathf.Infinity;
        int returnValue = 0;
        Vector3 origin = CastOrigin.transform.position;
        Vector3 direction = CastOrigin.transform.forward;
        RaycastHit[] hitsS = Physics.SphereCastAll(origin, SphereCastRadius, direction, SphereCastDistance, ~LayerMask.GetMask("Water"));
        RaycastHit[] hits = System.Array.FindAll(hitsS, hit => hit.collider.transform.root != floatingObject.transform.root);
        if (hits.Length > 0){
            distanceToHit = hits[0].distance;
            returnValue = 1;
        }
        
        Vector3 rightDirection = Quaternion.Euler(0, 45, 0) * direction;
        RaycastHit[] hitsSR = Physics.SphereCastAll(origin, SphereCastRadius, rightDirection, SphereCastDistance, ~LayerMask.GetMask("Water"));
        RaycastHit[] hitsR = System.Array.FindAll(hitsSR, hit => hit.collider.transform.root != floatingObject.transform.root);
        hitsR = System.Array.FindAll(hitsR, hit => hit.distance < distanceToHit);
        if (hitsR.Length > 0 && hitsR[0].distance < distanceToHit){
            returnValue = 1;
        }

        Vector3 leftDirection = Quaternion.Euler(0, -45, 0) * direction;
        RaycastHit[] hitsSL = Physics.SphereCastAll(origin, SphereCastRadius, leftDirection, SphereCastDistance, ~LayerMask.GetMask("Water"));
        RaycastHit[] hitsL = System.Array.FindAll(hitsSL, hit => hit.collider.transform.root != floatingObject.transform.root);
        hitsL = System.Array.FindAll(hitsL, hit => hit.distance < distanceToHit);
        if (hitsL.Length > 0 && hitsL[0].distance < distanceToHit){
            returnValue = 2;
            //Debug.LogError("Left side is close to something");
        }
        if (distanceToHit < 50f)
        {
            returnValue = 3;
        }
        return returnValue;
    }
    /*private Vector2 GetWrappedDirection(Vector2 current,Vector2 target)
    {
        Vector2 direction = target - current;

        direction.x = Mathf.Repeat(
            direction.x + WorldWidth * 0.5f,
            WorldWidth
        ) - WorldWidth * 0.5f;

        direction.y = Mathf.Repeat(
            direction.y + WorldHeight * 0.5f,
            WorldHeight
        ) - WorldHeight * 0.5f;

        return direction;
    }*/
    private void Update()
    {
        if (floatingObject != null && isAutopilotEnabled && (positionSet || directionSet) && !TargetAchieved)
        {
            floatingObject.SetDesiredSpeed(floatingObject.MaximumSpeed);
            if (collisionCheckResult == 0){
                //Debug.Log("Autopilot: No collision detected. Maintaining course.");
                float currentYRotation = floatingObject.GetCurrentYRotation();
                float targetAngle;
                if (directionSet){
                    targetAngle = Mathf.Atan2(TargetDirection.x, TargetDirection.y) * Mathf.Rad2Deg;
                }else if (positionSet){
                    Vector3 currentPosition = transform.position + FloatingOrigin.Instance.GetOffsetPosition();
                    Vector2 currentPosition2D = new Vector2(currentPosition.x, currentPosition.z);
                    Vector2 directionToTarget = WorldUtils.GetWrappedDirection(currentPosition2D, TargetPositions[0], WorldWidth, WorldHeight);
                    targetAngle = Mathf.Atan2(directionToTarget.x, directionToTarget.y) * Mathf.Rad2Deg;
                    if (directionToTarget.magnitude < MarginOfError){
                        TargetPositions.RemoveAt(0);
                        if (TargetPositions.Count == 0){
                            floatingObject.SetDesiredSpeed(0f);
                            floatingObject.SetDesiredTurning(0f);
                            TargetAchieved = true;
                            positionSet = false;
                            isAutopilotEnabled = false;
                            return;
                        }
                    }
                }else{
                    return;
                }
                float angleDifference = Mathf.DeltaAngle(currentYRotation, targetAngle);
                if (Mathf.Abs(angleDifference) > 1f)
                {
                    if (angleDifference < 0)
                    {
                        floatingObject.SetDesiredTurning(-floatingObject.MaximumTurning);
                    }
                    else
                    {
                        floatingObject.SetDesiredTurning(floatingObject.MaximumTurning);
                    }
                }
                else
                {
                    floatingObject.SetDesiredTurning(0f);
                }
            }else
            {
                if (collisionCheckResult == 1)
                {
                    floatingObject.SetDesiredTurning(-floatingObject.MaximumTurning);
                    //Debug.LogError("Autopilot: Collision detected on the right side. Turning left.");
                }
                else if (collisionCheckResult == 2)
                {
                    floatingObject.SetDesiredTurning(floatingObject.MaximumTurning);
                    //Debug.LogError("Autopilot: Collision detected on the left side. Turning right.");
                }else if (collisionCheckResult == 3)
                {
                    floatingObject.SetDesiredSpeed(0f);
                }
            }
        }
    }
}
