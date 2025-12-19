using UnityEngine;

public enum InteractionMethod {None,Keyboard, Mouse};
// Implements interacting with Interactable objects
public class Interacting : MonoBehaviour
{

    // The key to press to interact with an object.
    [SerializeField] protected KeyCode interactionKey = KeyCode.E;

    private float _maxInteractingRange = 1000.0f;

    [SerializeField]
    protected InteractionMethod _interactionMethod = InteractionMethod.None;

    private Interactable _interactable;

    private bool _interacting = false;

    void Update()
    {

        // Did the user just press the interaction key?
        if ((_interactionMethod == InteractionMethod.None || _interactionMethod == InteractionMethod.Keyboard ) && Input.GetKeyDown(interactionKey))
        {
            // Then attempt to interact.
            _interactionMethod = AttemptKeyboardInteraction();
        }

        //Get any nearby interactable objects, if any was found then attempt interaction with it
        if (_interactionMethod == InteractionMethod.None || _interactionMethod == InteractionMethod.Mouse)
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, _maxInteractingRange);

            foreach (var col in hitColliders)
            {
                if (col.gameObject.TryGetComponent<Interactable>(out Interactable interactable))
                {

                    _interactionMethod = AttemptMouseInteraction();
                    break;
                }
            }
        }
    }

    public virtual InteractionMethod AttemptKeyboardInteraction()
    {
        
        InteractionMethod method = InteractionMethod.None;
        // Create a ray from the current position and forward direction
        var ray = new Ray(transform.position, transform.forward);

        // Store information about the hit in this variable
        RaycastHit hit;

        // Create a layer mask that represents every layer except the
        // players
        var everythingExceptPlayers =
            ~(1 << LayerMask.NameToLayer("Player"));

        // Combine this layer mask with the one that raycasts usually
        // use; this has the effect of removing the player layer from
        // the list of layers to raycast against
        var layerMask = Physics.DefaultRaycastLayers
                            & everythingExceptPlayers;

        

        // Perform the raycast out, hitting only objects that are on
        // layers described by the layer mask we just assembled
        if (Physics.Raycast(ray, out hit, 2.5f,
                                        layerMask))
        {
            var interactingRange = 2.0f;

            // Try to get the Interactable component on the object
            // we hit
            _interactable = hit.collider
                                .GetComponent<Interactable>();

            // Does it exist?
            if (_interactable != null && Vector3.Distance(_interactable.transform.position, transform.position) < interactingRange)
            {

                // Signal that it was interacted with.
                _interactable.Interact(this.gameObject);
                method = InteractionMethod.Keyboard;
            }
        }
        else
        {
            _interactable = null;
        }
        return method;
    }

    public virtual InteractionMethod AttemptMouseInteraction()
    {

        InteractionMethod method = InteractionMethod.None;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (_interactable == null)
        {
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log("ray hit: " + hit.collider.gameObject);
                _interactable = hit.collider.GetComponent<Interactable>();

            }
        }

        if (_interactable != null &&
                    Vector3.Distance(_interactable.transform.position, transform.position) < _interactable.InteractionRange
                    && InputManager.LeftmouseDown)
        {

            _interactable.Interact(this.gameObject);
            method = InteractionMethod.Mouse;
        }
        else if(_interactable != null && InputManager.MouseReleasedThisFrame)
        {

            _interactable.StopInteract(this.gameObject);
            _interactable = null;
        }

        Debug.Log("interactable is: " + _interactable);

        return method;
    }
    
}

