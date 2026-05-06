using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class PlayerHeightCheck : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject mountainFloor;
    [SerializeField] private GameObject player;
    [SerializeField] private float maxRayLength = 1000f;

    [Header("Raycast Settings")]
    [SerializeField] private LayerMask mountainLayerMask;

    [Header("Adjusted Height Value")]
    [SerializeField] private float playerHeight;

    [Header("FMOD Stuff")]
    [SerializeField] private EventReference windHeightAudio;

    private EventInstance windEventInstance;
    private bool eventStarted = false;
    private void Start() {
        windEventInstance = RuntimeManager.CreateInstance(windHeightAudio);
    }
    private void Update() {
        if (MountainCheck.isOnMountain) {
            if (!eventStarted) {
                windEventInstance = RuntimeManager.CreateInstance(windHeightAudio);
                windEventInstance.start();
                eventStarted = true;
            }
            CheckDistance();
        }
        else {
            if (eventStarted) {
                windEventInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
                windEventInstance.release();
                eventStarted = false;
            }
        }
    }

    private void CheckDistance() {
        float height = PlayerHeight();
        PlayAudioBasedOnHeight(height); 
    }
    private void PlayAudioBasedOnHeight(float height) {
        // Implement audio logic based on height here
        windEventInstance.setParameterByName("Height", height);
    }
    private float PlayerHeight() {
        Ray ray = new Ray(player.transform.position, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxRayLength, mountainLayerMask, QueryTriggerInteraction.Collide)) {
            Debug.Log("Player height above mountain floor: " + hit.distance);
            Debug.Log("Adjusted player height: " + ReturnAdjustedPlayerHeight(hit.distance));
            playerHeight = ReturnAdjustedPlayerHeight(hit.distance);
            return ReturnAdjustedPlayerHeight(hit.distance);
        }
        //should only run if player is too high above the mountain floor or raycast did not hit
        return -1f;
    }
    private float ReturnAdjustedPlayerHeight(float dist) {
        float temp;
        temp = (dist * 5.0f);
        temp = Mathf.Clamp(temp, 0f, 100f);
        return temp;
    }
    private void OnDrawGizmos() {
        if (player == null) return;
        if (MountainCheck.isOnMountain) return;
        Ray ray = new Ray(player.transform.position, Vector3.down);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxRayLength)) {
            // Green = hit
            Gizmos.color = Color.green;
            Gizmos.DrawLine(player.transform.position, hit.point);

            // Draw a sphere at hit point
            Gizmos.DrawSphere(hit.point, 0.2f);
        }
        else {
            // Red = no hit
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                player.transform.position,
                player.transform.position + Vector3.down * maxRayLength
            );
        }
    }
}
