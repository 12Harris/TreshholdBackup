using StarterAssets;
using UnityEngine;

public class HallwayLoop : MonoBehaviour
{

    [SerializeField]
    private GameObject _hallway1;

    [SerializeField]
    private GameObject _hallway2;

    private TriggerVolume _loopTrigger;

    [SerializeField]
    private HallwayLoop _loopTrigger2;

    [SerializeField]
    private GameObject _hallwayLightingPrefab;

    private Light _hallwayLighting;

    [SerializeField]
    private bool _hasSoundEffect = false;

    private int _triggerCount = 0;

    [SerializeField]
    private Transform _beginningDoorSection;
    
    [SerializeField]
    private Transform _hallwayEndWall;

    private void OnEnable()
    {
        //SoundEffectPlayer.HallwayLoops.Add(this);
    }

    private void OnDisable()
    {
        //SoundEffectPlayer.HallwayLoops.Remove(this);
    }

    private void Awake()
    {
        GameEvents._onTriggerEnter += HandleTriggerEnter;
        _loopTrigger = GetComponent<TriggerVolume>();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {      
        if(_hallwayEndWall != null)
            _hallwayEndWall.gameObject.SetActive(false);
        if (_hallwayLightingPrefab != null)
        {
            var hallWayLightingGo = Instantiate(_hallwayLightingPrefab, FirstPersonController.Instance.transform.position, Quaternion.identity);
            _hallwayLighting = hallWayLightingGo.GetComponent<Light>();
            _hallwayLighting.intensity = 1.0f;
            _hallwayLighting.enabled = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(_hallwayLighting != null)
            _hallwayLighting.transform.position = FirstPersonController.Instance.transform.position;
    }

    private void HandleTriggerEnter(TriggerVolume volume, Collider other)
    {
        if (other.gameObject.tag != "Player")
            return;

        if (volume != _loopTrigger)
            return;

        //the loop trigger must be aligned with the players move direction or it won't trigger

        if (Vector3.Angle(transform.forward, FirstPersonController.Instance.MoveDirection) < 90.0f)
        {
            _triggerCount++;

            RepositionPlayer();

            if (_loopTrigger2 != null && _loopTrigger2.enabled == false)
            {
                _loopTrigger2.enabled = true;
                _loopTrigger2.gameObject.GetComponent<TriggerVolume>().enabled = true;
                //_beginningDoorSection.gameObject.SetActive(false);
                //_hallwayEndWall.gameObject.SetActive(true);
            }
            if (_triggerCount == 1 && _hasSoundEffect)
                //PlaySoundEffect = true;
                SoundManager.PlaySoundEffect("Hallway1");
                
        }
    }

    private void RepositionPlayer()
    {
        //var playerTriggerOffset = _loopTrigger.transform.position - _hallway2.transform.position;
        var playerHallwayOffset = FirstPersonController.Instance.transform.position - _hallway2.transform.position;

        FirstPersonController.Instance.enabled = false;
        FirstPersonController.Instance.gameObject.GetComponent<CharacterController>().enabled = false;
        FirstPersonController.Instance.transform.position = _hallway1.transform.position + playerHallwayOffset;
        FirstPersonController.Instance.enabled = true;
        FirstPersonController.Instance.gameObject.GetComponent<CharacterController>().enabled = true;

    }
}
