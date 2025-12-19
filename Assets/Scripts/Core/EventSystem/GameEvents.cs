using UnityEngine;
using System;
using SceneManagement;
using UnityEditor;
using PixelCrushers.SceneStreamer;

public class GameEvents
{
    // Declare the event using EventHandler or a custom delegate
    public static event Action OnGameStart;

    public static event Action _onSceneTransitionStartAnimStart;
    public static event Action _onSceneTransitionStartAnimEnd;
    public static event Action _onSceneTransitionEndAnimStart;
    public static event Action _onSceneTransitionEndAnimEnd;

    public static event Action<MagicMirrorTransition, float> _onMagicMirrorTransitionFinished;

    public static event Action<TriggerVolume, Collider> _onTriggerEnter;
    public static event Action<TriggerVolume, Collider> _onTriggerExit;

    public static event Action<string> _onTriggerPlayerSoundEffect;



    public static void StartGame()
    {
        Debug.Log("Game is starting...");

        // Raise the event
        OnGameStart?.Invoke();
    }

    public static void OnTriggerEnter(TriggerVolume volume, Collider other)
    {
        _onTriggerEnter?.Invoke(volume, other);
    }

    public static void MagicMirrorTransitionFinished(MagicMirrorTransition transition)
    {
        _onMagicMirrorTransitionFinished?.Invoke(transition, 1);
    }

    public static void MagicMirrorTransitionMid(MagicMirrorTransition transition)
    {
        _onMagicMirrorTransitionFinished?.Invoke(transition, .5f);
    }

    public static void OnTriggerExit(TriggerVolume volume, Collider other)
    {
        if (volume.gameObject.TryGetComponent<SceneEdge>(out SceneEdge edge) && edge.enabled == false && edge.EnableOnLeave)
        {
            edge.enabled = true;
        }
        _onTriggerExit?.Invoke(volume, other);
    }


    public static void OnSceneTransitionEndAnimEnd()
    {
        // Raise the event
        _onSceneTransitionEndAnimEnd?.Invoke();
    }


    public static void OnSceneTransitionStartAnimEnd()
    {
        // Raise the event
        _onSceneTransitionStartAnimEnd?.Invoke();
    }

    public static void OnSceneTransitionEndAnimStart()
    {
        // Raise the event
        _onSceneTransitionEndAnimStart?.Invoke();
    }


    public static void OnSceneTransitionStartAnimStart()
    {
        // Raise the event
        _onSceneTransitionStartAnimStart?.Invoke();
    }

    public static void TriggerPlayerSoundEffect(string soundName)
    {
        _onTriggerPlayerSoundEffect?.Invoke(soundName);
    }

    public static void OpenedSettingsPanel()
    {

    }

    public static void ClosedSettingsPanel()
    {
        
    }

}