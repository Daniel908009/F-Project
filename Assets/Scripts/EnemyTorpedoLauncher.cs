using UnityEngine;

public class EnemyTorpedoLauncher : MonoBehaviour
{
    [SerializeField] private GameObject torpedoPrefab;
    [SerializeField] private Transform torpedoSpawnPoint;
    [SerializeField] private float launchInterval = 20f;
    [SerializeField] private SpotingManager spotingManager;
    [SerializeField] private float firingDistance = 4000f;
    [SerializeField] private float holdDepthForSeconds = 18f;
    private float launchTimer = 0f;
    public void Initialize(SpotingManager spottingManager)
    {
        this.spotingManager = spottingManager;
    }
    private void Update()
    {
        if (!spotingManager.HasSpottedSubmarine() || Vector3.Distance(transform.position, SubmarineWaves.Instance.GetSubmarine().transform.position) > firingDistance)
        {
            return;
        }
        Vector3 directionToSubmarine = SubmarineWaves.Instance.GetSubmarine().transform.position - transform.position;
        directionToSubmarine.y = 0;
        Quaternion targetRotation = Quaternion.LookRotation(directionToSubmarine);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 2f);
        launchTimer += Time.deltaTime;
        if (launchTimer >= launchInterval)
        {
            LaunchTorpedo();
            launchTimer = 0f;
        }
    }

    private void LaunchTorpedo()
    {
        GameObject torpedo = Instantiate(torpedoPrefab, torpedoSpawnPoint.position, torpedoSpawnPoint.rotation);
        TorpedoScript torpedoScript = torpedo.GetComponent<TorpedoScript>();
        if (torpedoScript != null)
        {
            torpedoScript.Init(5f, transform.eulerAngles.y, TorpedoManager.Instance, holdDepthForSeconds);
        }
    }
}
