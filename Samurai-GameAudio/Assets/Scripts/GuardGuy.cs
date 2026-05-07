using UnityEngine;
using FMODUnity;
using System.Collections;

public class GuardGuy : MonoBehaviour
{
    [Header("FMOD")]
    [SerializeField]
    private EventReference YapLoop;
    public EventReference Greeting;

    [Header("Timing")]
    [SerializeField]
    private float repeatDelay = 10f;

    [SerializeField]
    private float randomVariance = 3f;

    private bool playerInside = false;
    private Coroutine chatterRoutine;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;

        Greet();

        chatterRoutine = StartCoroutine(ChatterLoop());
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;

        if (chatterRoutine != null)
        {
            StopCoroutine(chatterRoutine);
            chatterRoutine = null;
        }
    }

    private IEnumerator ChatterLoop()
    {
        while (playerInside)
        {
            float waitTime = repeatDelay + Random.Range(
                -randomVariance,
                randomVariance
            );

            yield return new WaitForSeconds(waitTime);

            if (playerInside)
            {
                Yap();
            }
        }
    }

    private void Yap()
    {
        RuntimeManager.PlayOneShotAttached(
            YapLoop,
            gameObject
        );
    }

    private void Greet()
    {
        RuntimeManager.PlayOneShotAttached(
            Greeting,
            gameObject
        );
    }
}
