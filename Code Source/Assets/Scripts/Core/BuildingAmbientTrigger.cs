using UnityEngine;

public class BuildingAmbientTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Players")) return;

        PlayerAmbientAudio playerAmbient = other.GetComponent<PlayerAmbientAudio>();
        if (playerAmbient != null)
            playerAmbient.SetInsideAmbient();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer != LayerMask.NameToLayer("Players")) return;

        PlayerAmbientAudio playerAmbient = other.GetComponent<PlayerAmbientAudio>();
        if (playerAmbient != null)
            playerAmbient.SetOutsideAmbient();
    }
}
