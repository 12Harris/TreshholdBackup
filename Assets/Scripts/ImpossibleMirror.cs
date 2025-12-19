using StarterAssets;
using TMPro;
using UnityEngine;

public class ImpossibleMirror : MonoBehaviour
{

    private bool _initialized = false;

    [SerializeField]
    private MirrorCameraScript _remoteMirror;

    private MirrorCameraScript _thisMirror;

    private TriggerVolume _magicMirrorTrigger;

    private bool _update = false;

    [SerializeField]
    private GameObject _playerReflection;

    [SerializeField]
    private Transform _offsetPoint;

    [SerializeField]
    private GameObject _mirrorTransition;
    
    [SerializeField]
    private GameObject _magicMirrorScene;

    private TriggerVolume[] _fallingTriggers = new TriggerVolume[4];

    private bool _switchMirrorMode = false;

    private Vector3 _playerDistanceToMirrorVec = Vector3.zero;

    public Vector3 PlayerDistanceToMirrorVec => _playerDistanceToMirrorVec;

    private void Awake()
    {
        _magicMirrorTrigger = transform.Find("MagicMirrorTrigger").gameObject.GetComponent<TriggerVolume>();
        _thisMirror = transform.Find("MirrorCamera").gameObject.GetComponent<MirrorCameraScript>();
        GameEvents._onTriggerEnter += HandleTriggerEnter;
        GameEvents._onTriggerExit += HandleTriggerExit;
        GameEvents._onMagicMirrorTransitionFinished += UpdateMagicMirror;
    }

    private void HandleTriggerEnter(TriggerVolume volume, Collider other)
    {
        if (volume == _magicMirrorTrigger)
        {
            Debug.Log("Entered magic mirror trigger");
            //_mirrorTransition.SetActive(true);
            _mirrorTransition.GetComponent<Animator>().enabled = true;
            _mirrorTransition.GetComponent<Animator>().SetTrigger("Triggered");
            _switchMirrorMode = true;
        }

    }

    private void HandleTriggerExit(TriggerVolume volume, Collider other)
    {
        if (volume != _magicMirrorTrigger)
            return;

        Debug.Log("Exited magic mirror trigger");
        //_thisMirror.MirrorObject.GetComponent<MirrorReflectionScript>().enabled = true;

        //_mirrorTransition.SetActive(true);
        _mirrorTransition.GetComponent<Animator>().enabled = true;
        _mirrorTransition.GetComponent<Animator>().SetTrigger("Triggered");
        _switchMirrorMode = false;
    }

    private void UpdateMagicMirror(MagicMirrorTransition transition, float normalizedTime)
    {
        if (transition == _mirrorTransition.GetComponent<MagicMirrorTransition>() && normalizedTime == 0.5f)
        {
            if (_switchMirrorMode)
            {
                _thisMirror.enabled = false;
                _playerReflection.GetComponent<PlayerReflection>().Update = true;
            }

            else
            {
                _thisMirror.enabled = true;
                _playerReflection.GetComponent<PlayerReflection>().Update = false;
            }

        }

        if (normalizedTime == 1.0f)
        {
            //_mirrorTransition.SetActive(false);
            _mirrorTransition.GetComponent<Animator>().enabled = false;
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {

        if (_playerReflection.GetComponent<PlayerReflection>().Update)
        {

            _thisMirror.MirrorMaterial.mainTexture = _remoteMirror.MirrorMaterial.mainTexture;

            _playerDistanceToMirrorVec = FirstPersonController.Instance.transform.position - transform.position;

        }
    }
}
