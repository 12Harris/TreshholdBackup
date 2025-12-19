using System;
using StarterAssets;
using TMPro;
using UnityEngine;

public class EndlessSpace : MonoBehaviour
{
    [SerializeField]
    private float _resetDistance = 200;

    [SerializeField]
    private GameObject _spaceInFront;

    [SerializeField]
    private GameObject _spaceBehind;

    private GameObject _currentSpace;

    private Vector3 _startSpaceInFront;

    private Vector3 _startSpaceBehind;

    private Vector3 _startSpaceBehindRelative;

    private Vector3 _startSpaceInFrontRelative;

    void Start()
    {
        _startSpaceBehind = FirstPersonController.Instance.transform.position;
        _startSpaceBehindRelative = _startSpaceBehind;
        var startOffset = _startSpaceBehind - _spaceBehind.transform.position;
        _startSpaceInFront = _spaceInFront.transform.position + startOffset;
        _startSpaceInFrontRelative = _startSpaceInFront;
    }

    // Update is called once per frame
    void Update()
    {

        GetCurrentSpace();

        Vector3 pos = FirstPersonController.Instance.transform.position;

        //var start = _currentSpace == _spaceBehind ? _startSpaceBehind : _startSpaceInFront;
        var start = _startSpaceBehind;

        if ((pos - start).magnitude > _resetDistance)
        {
            /*foreach (GameObject obj in FindObjectsByType<GameObject>(FindObjectsSortMode.None))
            {
                if (obj.transform == FirstPersonController.Instance.transform || obj.transform == FirstPersonController.Instance.MainCamera )
                    continue;
                obj.transform.position -= pos;
            }*/

            transform.position -= pos - start;
            _startSpaceBehindRelative -= pos - start;
            _startSpaceInFrontRelative -= pos - start;

            FirstPersonController.Instance.enabled = false;
            FirstPersonController.Instance.gameObject.GetComponent<CharacterController>().enabled = false;


            FirstPersonController.Instance.transform.position = start;
            if (_currentSpace == _spaceInFront)
            {
                var playerOffset = start - _startSpaceInFrontRelative;
                Debug.Log("PLAYER OFFSET: " + playerOffset);
                FirstPersonController.Instance.transform.position = _startSpaceBehindRelative + playerOffset;
                _startSpaceBehind = FirstPersonController.Instance.transform.position;
            }
            FirstPersonController.Instance.enabled = true;
            FirstPersonController.Instance.gameObject.GetComponent<CharacterController>().enabled = true;
        }

        Debug.Log("Player Dist From Start: " + (pos - start).magnitude);
    }

    private void GetCurrentSpace()
    {
        if(Physics.Raycast(FirstPersonController.Instance.transform.position + FirstPersonController.Instance.transform.forward * 0.5f, -Vector3.up, out RaycastHit hitInfo, 3))
        {
            _currentSpace = hitInfo.collider.gameObject.transform.parent.gameObject;
            Debug.Log("Current Space: " + _currentSpace);
        }
    }
}
