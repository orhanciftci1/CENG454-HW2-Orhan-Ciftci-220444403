using UnityEngine;
using System.Collections;

public class DangerZoneController : MonoBehaviour
{
    [SerializeField] private FlightExamManager examManager;
    [SerializeField] private MissileLauncher missileLauncher;
    [SerializeField] private float missileDelay = 5f;

    private Coroutine activeCountdown;

    private void OnTriggerEnter(Collider collision)
    {
        if (!collision.CompareTag("Player")) return;

        examManager.EnterDangerZone();

        if (activeCountdown != null)
            StopCoroutine(activeCountdown);

        activeCountdown = StartCoroutine(StartMissileCountdown(collision.transform));
    }

    private void OnTriggerExit(Collider collision)
    {
        if (!collision.CompareTag("Player")) return;

        examManager.ExitDangerZone();

        if (activeCountdown != null)
        {
            StopCoroutine(activeCountdown);
            activeCountdown = null;
        }

        missileLauncher.DestroyActiveMissile();
    }

    private IEnumerator StartMissileCountdown(Transform target)
    {
        yield return new WaitForSeconds(missileDelay);

        missileLauncher.Launch(target);
    }
}