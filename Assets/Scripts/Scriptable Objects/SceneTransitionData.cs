using UnityEngine;
using System;
//[CreateAssetMenu(fileName = "SceneTransitionData", menuName = "Scriptable Objects/SceneTransitionData")]

[System.Serializable]
public class SceneTransitionData
{

    [SerializeField]
    private string _id;

    public string ID => _id;

    public string TransitionStartAnimation;

    public string TransitionEndAnimation;

    public float TransitionTime;

    [SerializeField]
    private int _soundIndex;

}
