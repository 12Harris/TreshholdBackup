using System;
using StarterAssets;
using UnityEngine;

public class OpenSpaceLoop : MonoBehaviour
{
    [SerializeField]
    private GameObject _groundInFront;

    [SerializeField]
    private GameObject _groundBehind;

    [SerializeField]
    private TriggerVolume _loopTriggerMid1;

    [SerializeField]
    private TriggerVolume _loopTriggerMid2;

    [SerializeField]
    private TriggerVolume _loopTriggerSouth;
    //[SerializeField]
    //private TriggerVolume _loopTriggerSouth;


    private void Awake()
    {
        GameEvents._onTriggerEnter += HandleTriggerEnter;
    }

    private void HandleTriggerEnter(TriggerVolume volume, Collider other)
    {
        if (other.gameObject.tag != "Player")
            return;

        //if (volume != _loopTriggerNorth && volume != _loopTriggerSouth)

        if (volume != _loopTriggerMid1 && volume != _loopTriggerMid2 && volume != _loopTriggerSouth)
            return;


        //the loop trigger must be aligned with the players move direction or it won't trigger
        if (Vector3.Angle(volume.transform.forward, FirstPersonController.Instance.MoveDirection) < 90.0f)
        {
            RepositionPlayer(volume);
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    private void RepositionPlayer(TriggerVolume trigger)
    {

        Vector3 playerGroundOffset = Vector3.zero;
        
        FirstPersonController.Instance.enabled = false;
        FirstPersonController.Instance.gameObject.GetComponent<CharacterController>().enabled = false;

        if (trigger == _loopTriggerMid1 || trigger == _loopTriggerMid2)
        {
            playerGroundOffset = FirstPersonController.Instance.transform.position - _groundInFront.transform.position;
            FirstPersonController.Instance.transform.position = _groundBehind.transform.position + playerGroundOffset;
        }
        else
        {
            playerGroundOffset = FirstPersonController.Instance.transform.position - _groundBehind.transform.position;
            FirstPersonController.Instance.transform.position = _groundInFront.transform.position + playerGroundOffset;
        }

        FirstPersonController.Instance.enabled = true;
        FirstPersonController.Instance.gameObject.GetComponent<CharacterController>().enabled = true;

    }
}
