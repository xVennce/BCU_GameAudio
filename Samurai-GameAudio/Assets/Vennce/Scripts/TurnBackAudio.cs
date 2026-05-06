using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class TurnBackAudio : MonoBehaviour {
    private EventInstance turnbackSnapshot;
    private void Start() {
        turnbackSnapshot = RuntimeManager.CreateInstance("snapshot:/VEB-TurnBackUi");
        turnbackSnapshot.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            turnbackSnapshot.start();
            print("Enabled");
        }
    }
    private void OnTriggerExit(Collider other) {
        if (other.CompareTag("Player")) {
            turnbackSnapshot.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            print("Disabled");
        }
    }
}
