using System.Collections.Generic;
using PixelCrushers.SceneStreamer;
using UnityEditor.SearchService;
using UnityEngine;
using StarterAssets;
using System;
using AYellowpaper.SerializedCollections;

[System.Serializable]
public class Sound
{

    [SerializeField]
    private List<AudioClip> _audioClips;

    public List<AudioClip> AudioClips => _audioClips;

    private List<AudioSource> _audioSources = new List<AudioSource>();
    
    public List<AudioSource> AudioSources { get => _audioSources; set => _audioSources = value; }

    [SerializeField]
    private int _maxInstances = 1;
    public int MaxInstances => _maxInstances;

    public int CurrentInstances { get; set; } = 0;

    public bool IsPlaying = true;

}

class SoundManager :MonoBehaviour
{

    [SerializeField]
    private SerializedDictionary<string, Sound> _sounds = new SerializedDictionary<string, Sound>();
    public SerializedDictionary<string, Sound> Sounds => _sounds;


    public static SoundManager Instance;

    private void Awake()
    {
        Instance = this;

    }

    private void Start()
    {

        RegisterAudioSource(GetComponent<AudioSource>(), "SceneTransition");
        RegisterAudioSource(GetComponent<AudioSource>(), "Hallway1");
    }

    public static void RegisterAudioSource(AudioSource source, string soundName)
    {
        Instance.Sounds[soundName].AudioSources.Add(source);
    }

    public  static void PlaySoundEffect(string soundName, int index = 0)
    {

        TryPlaySound(Instance.Sounds[soundName], index);

    }

    private static void TryPlaySound(Sound sound, int index)
    {
        foreach (var audioSource in sound.AudioSources)
        {
            if (!audioSource.isPlaying && sound.CurrentInstances < sound.MaxInstances)
            {
                audioSource.PlayOneShot(sound.AudioClips[index]);
                sound.CurrentInstances++;
                break;
            }
        }
    }

    private void Update()
    {
        foreach (KeyValuePair<string, Sound> kvp in _sounds)
        {
            Sound sound = kvp.Value;
            foreach (var audioSource in sound.AudioSources)
            {
                if (!audioSource.isPlaying && sound.CurrentInstances > 0)
                {
                    sound.CurrentInstances--;
                }
            }
        }
    }
}

/*public class SoundEffectPlayer : MonoBehaviour
{

    private static List<HallwayLoop> _hallwayLoops = new List<HallwayLoop>();
    public static List<HallwayLoop> HallwayLoops { get => _hallwayLoops; set => _hallwayLoops = value; }


    private void Awake()
    {
        SceneEdge._onSceneTransition += TryPlaySceneTransitionAudioEffect;
        GameEvents._onTriggerPlayerSoundEffect += TriggerPlayerSoundEffect;
    }
    // Call this method to play the sound
    public void TryPlaySceneTransitionAudioEffect(SceneEdge edge, string oldScene, string newScene, float transitionTime)
    {
        if (edge.SoundEffect != null)
        {
            Debug.Log("horror audio effect played");
            GetComponent<AudioSource>().PlayOneShot(edge.SoundEffect);
        }
    }

    private void Update()
    {
        foreach (var hallwayLoop in _hallwayLoops)
        {
            if (hallwayLoop.PlaySoundEffect)
            {
                GetComponent<AudioSource>().PlayOneShot(hallwayLoop.SoundEffect);
                hallwayLoop.PlaySoundEffect = false;
            }
        }
    }

    public void TriggerPlayerSoundEffect(string soundName)
    {
        if (soundName == "Falling_Collision")
        {
            GetComponent<AudioSource>().PlayOneShot(FirstPersonController.Instance.PlayerSoundEffects.Dict[soundName]);
        }
    }
}
*/