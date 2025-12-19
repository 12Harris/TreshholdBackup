using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using StarterAssets;
using System.Collections.Generic;
using System;
using PixelCrushers.SceneStreamer;
using System.Linq;
using AYellowpaper.SerializedCollections;


//Dont need to register audio source, already registered...

public enum SceneTransitionType { DEFAULT, THE_FLICKER }

[System.Serializable]
public class SceneTransition //: ISerializationCallbackReceiver
{

    [SerializeField]
    private string _id;

    public string ID => _id;

    [SerializeField]
    private SceneTransitionData _data;

    public SceneTransitionData Data => _data;

    private SceneEdge _sceneEdge;
    public SceneEdge SceneEdge => _sceneEdge;

    public static int SceneTransitionCount = 0;

    public SceneTransition(SceneTransitionData data, SceneEdge sceneEdge, bool editorMode = false)
    {

        _id = "SceneTransition_" + SceneTransitionCount;
        _data = data;
        _sceneEdge = sceneEdge;

        if (sceneEdge == null)
            Debug.Log("adding a null scene edge to transition...");
        else
            Debug.Log("adding a VALID scene edge to transition...");
        SceneTransitionCount++;
    }


    ~SceneTransition()
    {
        Debug.Log("scene transition destroyed... with sceneEdge: " + _sceneEdge.ID);
        if (SceneTransitionCount > 0)
            SceneTransitionCount--;
    }
}
public class TransitionManager : MonoBehaviour
{
    public static TransitionManager Instance = null;

    [SerializeField]
    private List<SceneTransition> _sceneTransitions = new List<SceneTransition>();

    public List<SceneTransition> SceneTransitions { get => _sceneTransitions; set => _sceneTransitions = value; }

    [SerializeField]
    private List<SceneTransitionData> _sceneTransitionData;
    public List<SceneTransitionData> SceneTransitionData => _sceneTransitionData;
    private int _currentTransition = 0;

    public int CurrentTransition => _currentTransition;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;

        SceneEdge._onCreation += SceneEdgeCreated;
    }

    private void SceneEdgeCreated(SceneEdge sceneEdge)
    {
        AddSceneTransition(sceneEdge);

    }

    public bool AddSceneTransition(SceneEdge sceneEdge)
    {
        bool has = _sceneTransitions.Any(x => x.SceneEdge == sceneEdge);

        if (!has)
        {
            
            var data = new SceneTransitionData();
            data.TransitionStartAnimation = sceneEdge.TransitionStartAnimation;
            data.TransitionEndAnimation = sceneEdge.TransitionEndAnimation;
            data.TransitionTime = sceneEdge.TransitionTime;
            _sceneTransitions.Add(new SceneTransition(data, sceneEdge));
            sceneEdge.ID = data.ID;
            return true;
        }

        Debug.Log("Error adding scene transition!");
        return false;
    }

    //Get scene transition by id
    public SceneTransition GetSceneTransition(SceneEdge sceneEdge)
    {
        var found = _sceneTransitions.Find(x => x.SceneEdge == sceneEdge);
        if (found == null)
            Debug.Log("couldnt find scene edge???");

        foreach (var transition in _sceneTransitions)
        {
            Debug.Log("Transition->SceneEdge: " + transition.SceneEdge);
        }
        return _sceneTransitions.Find(x => x.SceneEdge == sceneEdge);
    }

    public void OnSceneTransitionEndAnimEnd()
    {
        GameEvents.OnSceneTransitionEndAnimEnd();
    }

    public void OnSceneTransitionStartAnimEnd()
    {
        GameEvents.OnSceneTransitionStartAnimEnd();
    }

    public void OnSceneTransitionStartAnimStart()
    {
        GameEvents.OnSceneTransitionStartAnimStart();
    }

    public void OnSceneTransitionEndAnimStart()
    {
        GameEvents.OnSceneTransitionEndAnimStart();
    }

    public void StartTransition()
    {
        //StartCoroutine(TransitionSequence());
    }

    /*IEnumerator TransitionSequence()
    {
        // 1. Lock player movement
        FirstPersonController.Instance.enabled = false;

        // 2. Flicker visual + sound
        float timer = 0f;
        while (timer < flickerDuration)
        {
            fadeImage.color = new Color(0, 0, 0, Random.Range(0f, 1f)); // flicker alpha
            audioSource.PlayOneShot(flickerSound);
            yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
            timer += Time.deltaTime;
        }

        // 3. Final blackout + scream
        fadeImage.color = Color.black;
        audioSource.PlayOneShot(screamSound);
        yield return new WaitForSeconds(1.5f);

        // 4. Load new scene
        SceneManager.LoadScene("SceneB"); // Use scene name or build index
    }*/
}
