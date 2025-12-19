using UnityEngine;
using StarterAssets;
using UnityEngine.InputSystem;
public class InteractableDoor : Interactable
{

    [SerializeField]
    private GameObject _door;
    private float _openingForce = 20.0f;

    private float _maxOpeningAngle = 110.0f;

    private Vector3 _startDir;
    private Vector3 _maxDir;
    private Vector3 _minDir;

    private void Awake()
    {
        _startDir = _door.transform.forward;
        _maxDir = Quaternion.Euler(0, -_maxOpeningAngle, 0) * _startDir;
        _minDir = Quaternion.Euler(0, _maxOpeningAngle, 0) * _startDir;
    }

    public override void Interact(GameObject fromObject)
    {

        Debug.DrawRay(transform.position, _maxDir, Color.green);
        _interactionRange = Vector3.Distance(fromObject.transform.position, transform.position) + 0.2f;
        if (_interactionRange < 2.0f)
            _interactionRange = 2.0f;

        if (FirstPersonController.Instance.enabled == true)
                FirstPersonController.Instance.enabled = false;

        Debug.LogFormat("I've been interacted with by {0}!", fromObject);

        if (InputManager.MouseDirection.y > 0)
        {
            Debug.Log("Opening Door!");

            if (!MathHelper.ObjectBInFrontOfObjectA(_door.transform, FirstPersonController.Instance.transform)
                    && Vector3.Angle(_door.transform.forward, _maxDir) > 1)
            {
                Debug.Log("Door in Front of Player: " + _door.transform.localEulerAngles.y);
                _door.transform.Rotate(0, -InputManager.MouseDirection.magnitude * 30 * Time.deltaTime, 0);

            }
            else if (MathHelper.ObjectBInFrontOfObjectA(_door.transform, FirstPersonController.Instance.transform) &&
                 Vector3.Angle(_door.transform.forward, _minDir) > 1)
            {
                Debug.Log("Door behind Player: " + _door.transform.localEulerAngles.y);
                _door.transform.Rotate(0, InputManager.MouseDirection.magnitude * 30 * Time.deltaTime, 0);

            }
            //_door.GetComponent<Rigidbody>().AddTorque(_door.transform.forward * _openingForce)
        }
        else if (InputManager.MouseDirection.y < 0)
        {

            if (!MathHelper.ObjectBInFrontOfObjectA(_door.transform, FirstPersonController.Instance.transform)
                && Vector3.Angle(_door.transform.forward, _minDir) > 1)
            {
                Debug.Log("Door in Front of Player: " + _door.transform.localEulerAngles.y);
                _door.transform.Rotate(0, InputManager.MouseDirection.magnitude * 30 * Time.deltaTime, 0);

            }
            else if (MathHelper.ObjectBInFrontOfObjectA(_door.transform, FirstPersonController.Instance.transform) &&
             Vector3.Angle(_door.transform.forward, _maxDir) > 1)
            {
                _door.transform.Rotate(0, -InputManager.MouseDirection.magnitude * 30 * Time.deltaTime, 0);

            }
        }
    }

    public override void StopInteract(GameObject fromObject)
    {
        Debug.Log("Stopped interacting with door");
        FirstPersonController.Instance.enabled = true;
        //fromObject.GetComponent<Interacting>().InteractingRange = 2.0f;
    }

}
