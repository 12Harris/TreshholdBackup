using UnityEngine;

public class FallingTriggers : MonoBehaviour
{

    private TriggerVolume[] _fallingTriggers = new TriggerVolume[4];

    [SerializeField]
    private PlayerReflection _playerReflection;


    private void Awake()
    {
        _fallingTriggers[0] = transform.Find("FallingTrigger1").gameObject.GetComponent<TriggerVolume>();
        _fallingTriggers[1] = transform.Find("FallingTrigger2").gameObject.GetComponent<TriggerVolume>();
        _fallingTriggers[2] = transform.Find("FallingTrigger3").gameObject.GetComponent<TriggerVolume>();
        _fallingTriggers[3] = transform.Find("FallingTrigger4").gameObject.GetComponent<TriggerVolume>();

        GameEvents._onTriggerEnter += HandleTriggerEnter;
    }

    private void HandleTriggerEnter(TriggerVolume volume, Collider other)
    {
        if (volume == _fallingTriggers[0] || volume == _fallingTriggers[1] || volume == _fallingTriggers[2]
            || volume == _fallingTriggers[3])
        {
            _playerReflection.Update = false;
            _playerReflection.GetComponent<Rigidbody>().isKinematic = false;
            _playerReflection.GetComponent<Animator>().SetBool("FreeFall", true);

        }
    }
}
