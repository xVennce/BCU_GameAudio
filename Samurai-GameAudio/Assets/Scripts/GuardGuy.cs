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
    private Coroutine YapRoutine;

    
    // plays a set oneshot when the player enters the collider
    // starts a coroutine that shuffles random oneshots until collider is exited
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = true;

        Greet();

        YapRoutine = StartCoroutine(Yapper());
    }

    
    // stops the coroutine
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInside = false;

        if (YapRoutine != null)
        {
            StopCoroutine(YapRoutine);
            YapRoutine = null;
        }
    }

    
    // coroutine, waits a random time between each played oneshot
    private IEnumerator Yapper()
    {
        while (playerInside)
        {
            float waitTime = repeatDelay + Random.Range(-randomVariance, randomVariance);

            yield return new WaitForSeconds(waitTime);

            if (playerInside)
            {
                Yap();
            }
        }
    }


    // methods that play the oneshots, Yap plays the shuffled voice lines with the random time
    // Greet plays the set oneshot whenever the player enters the collider
    private void Yap()
    {
        RuntimeManager.PlayOneShotAttached(YapLoop, gameObject);
    }

    private void Greet()
    {
        RuntimeManager.PlayOneShotAttached(Greeting, gameObject);
    }
}
