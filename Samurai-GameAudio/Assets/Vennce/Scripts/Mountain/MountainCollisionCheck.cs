using UnityEngine;

public class MountainCollisionCheck : MonoBehaviour {
    [SerializeField] private int colliderCount = 0;
    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            colliderCount++;
            MountainCheck.isOnMountain = true;
        }
    }
    private void OnTriggerExit(Collider other) {
        if (other.CompareTag("Player")) {
            colliderCount--;
            if (colliderCount <= 0) {
                colliderCount = 0;
                MountainCheck.isOnMountain = false;
            }
        }
    }
}
