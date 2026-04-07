using UnityEngine;

public class LandingController : MonoBehaviour
{
    [SerializeField] private FlightExamManager examManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (examManager.IsThreatCleared())
        {
            examManager.CompleteMission();
            Debug.Log("MISSION COMPLETE!");
        }
        else
        {
            Debug.Log("Too early! Go to danger zone first!");
        }
    }
}