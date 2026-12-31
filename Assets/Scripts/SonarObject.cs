using UnityEngine;

public class SonarObject : MonoBehaviour
{
    [SerializeField] private bool isSonarActive = false;
    [SerializeField] private SpotingManager enemySpotingManager;
    [SerializeField] private GameObject self;
    Spotter spotter;
    private void Start()
    {
        spotter = GetComponent<Spotter>();
        ChangeState();
    }
    public void Initialize(SpotingManager manager, GameObject selfObject)
    {
        enemySpotingManager = manager;
        self = selfObject;
    }
    public void SetSonarActive(bool active)
    {
        isSonarActive = active;
        ChangeState();
    }
    public bool IsSonarActive()
    {
        return isSonarActive;
    }
    private void ChangeState()
    {
        if (isSonarActive)
        {
            spotter.ChangeActiveState(true);
            enemySpotingManager.AddSpotedObject(self);
        }
        else
        {
            spotter.ChangeActiveState(false);
            enemySpotingManager.RemoveSpotedObject(self);
        }
    }
}
