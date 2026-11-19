using UnityEngine;

public class SonarObject : MonoBehaviour
{
    [SerializeField] private bool isSonarActive = false;
    [SerializeField] private SpotingManager enemySpotingManager;
    [SerializeField] private GameObject submarine;
    Spotter spotter;
    private void Start()
    {
        spotter = GetComponent<Spotter>();
        ChangeState();
    }
    public void SetSonarActive(bool active)
    {
        isSonarActive = active;
        ChangeState();
    }
    private void ChangeState()
    {
        if (isSonarActive)
        {
            spotter.ChangeActiveState(true);
            enemySpotingManager.AddSpotedObject(submarine);
        }
        else
        {
            spotter.ChangeActiveState(false);
            enemySpotingManager.RemoveSpotedObject(submarine);
        }
    }
}
