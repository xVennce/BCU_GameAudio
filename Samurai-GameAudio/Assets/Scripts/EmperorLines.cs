using UnityEngine;
using FMODUnity;

public class EmperorLines : MonoBehaviour
{
    
    public EventReference VoiceA;
    public EventReference VoiceB;

    private bool hasSpoken = false;
    
   public void PlayVoice()
   {
        if (!hasSpoken)
        {
            RuntimeManager.PlayOneShot(VoiceA, transform.position);
            hasSpoken = true;
        }
        else 
        {
            RuntimeManager.PlayOneShot(VoiceB, transform.position);
        }

   }

   private void OnTriggerEnter(Collider other)
   {
        if (other.CompareTag("Player"))
        {
            PlayVoice();
        }
   }
}
