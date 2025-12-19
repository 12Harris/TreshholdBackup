using UnityEngine;
using StarterAssets;
using TMPro;
using SceneManagement;
using UnityEditor;
using System;

public class PlayerReflection : MonoBehaviour
{
    [SerializeField]
    private PlayerData _playerData;

    private bool _update = false;

    public bool Update { get => _update; set => _update = value; }

    [SerializeField]
    private Transform _offsetPoint;

    [SerializeField]
    private ImpossibleMirror _magicMirror;

    public static event Action<PlayerReflection> _onGroundCollision;

    private void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
        SoundManager.RegisterAudioSource(GetComponent<AudioSource>(), "Player_Falling_Collision");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        GetComponent<Animator>().SetFloat("MotionSpeed", .75f);

    }

    // Update is called once per frame
    void LateUpdate()
    {
        _playerData.currentPosition = transform.position;

        if (_update)
        {
            transform.rotation = Quaternion.Euler(0, FirstPersonController.Instance.transform.rotation.eulerAngles.y, 0);
            var y = transform.position.y;
            transform.position = new Vector3(_offsetPoint.position.x + _offsetPoint.transform.forward.x * 5.8f + _magicMirror.PlayerDistanceToMirrorVec.x * 0.2f, y, _offsetPoint.position.z + _offsetPoint.transform.forward.z * 5.8f + _magicMirror.PlayerDistanceToMirrorVec.z * 0.2f);
            GetComponent<Animator>().SetFloat("Speed", FirstPersonController.Instance.Speed);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "MainFloor")
        {
            Debug.Log("saving player data(position)...");
            SceneManager.SavePlayerData(_playerData);
            _onGroundCollision?.Invoke(this);
            SoundManager.PlaySoundEffect("Player_Falling_Collision");
        }
    }
}
