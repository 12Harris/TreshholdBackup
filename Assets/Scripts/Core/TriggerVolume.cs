using UnityEngine;

public class TriggerVolume : MonoBehaviour
{

    private void Awake()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if (!enabled)
            return;
        Debug.Log($"{other.name} entered the trigger.");
        // You can check tags/layers here
        // if (other.CompareTag("Player")) { ... }

        GameEvents.OnTriggerEnter(this, other);
    }

    private void OnTriggerStay(Collider other)
    {
        // Called every frame while inside the trigger
        // Debug.Log($"{other.name} is inside the trigger.");
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log($"{other.name} exited the trigger.");
        GameEvents.OnTriggerExit(this, other);
    }
}