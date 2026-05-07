using UnityEngine;
using FMODUnity;

public class EmperorLines : MonoBehaviour
{
    
    public EventReference VoiceA;
    public EventReference VoiceB;

    private bool hasSpoken = false;
    

    // Simple method to check if the NPC has spoken before, plays voiceA first time
    // and then VoiceB every time after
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


    // Plays the Oneshots upon entering the collider
   private void OnTriggerEnter(Collider other)
   {
        if (other.CompareTag("Player"))
        {
            PlayVoice();
        }
   }
}
