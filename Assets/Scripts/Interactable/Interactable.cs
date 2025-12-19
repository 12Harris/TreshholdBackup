using UnityEngine;
// Implements being interacted with by an Interacting component.
// Requires a collider, because Interacting objects find their targets
// by casting rays that hit colliders.
//[RequireComponent(typeof(Collider))]
public class Interactable : MonoBehaviour
{

    [SerializeField]
    protected float _interactionRange;

    public float InteractionRange => _interactionRange;

    public virtual void Interact(GameObject fromObject)
    {
        Debug.LogFormat("I've been interacted with by {0}!", fromObject);
    }

    public virtual void StopInteract(GameObject fromObject)
    {

    }
}
