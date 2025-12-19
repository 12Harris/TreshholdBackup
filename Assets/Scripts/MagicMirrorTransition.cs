using UnityEngine;

public class MagicMirrorTransition : MonoBehaviour
{
    public void Finished()
    {
        Debug.Log("finished magic mirror transition");
        GameEvents.MagicMirrorTransitionFinished(this);
    }

    public void OnTransitionMid()
    {
        Debug.Log("magic mirror transition mid reached");
        GameEvents.MagicMirrorTransitionMid(this);
    }
}
