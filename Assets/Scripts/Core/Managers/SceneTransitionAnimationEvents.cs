using UnityEngine;

public class SceneTransitionAnimationEvents : MonoBehaviour
{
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
}
