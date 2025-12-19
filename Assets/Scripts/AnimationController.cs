using UnityEngine;
using System.Collections.Generic;
using JetBrains.Annotations;

public class AnimationClipOverrides : List<KeyValuePair<AnimationClip, AnimationClip>>
{
    public AnimationClipOverrides(int capacity) : base(capacity) { }

    public AnimationClip this[string name]
    {
        get { return this.Find(x => x.Key.name.Equals(name)).Value; }
        set
        {
            int index = this.FindIndex(x => x.Key.name.Equals(name));
            if (index != -1)
                this[index] = new KeyValuePair<AnimationClip, AnimationClip>(this[index].Key, value);
        }
    }
}

public class AnimationController : MonoBehaviour
{

    protected Animator animator;
    protected AnimatorOverrideController animatorOverrideController;

    protected AnimationClipOverrides clipOverrides;

    public bool Enable = false;
    private void Start()
    {

        animator = GetComponent<Animator>();

        animatorOverrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
        animator.runtimeAnimatorController = animatorOverrideController;

        clipOverrides = new AnimationClipOverrides(animatorOverrideController.overridesCount);
        animatorOverrideController.GetOverrides(clipOverrides);

        Debug.Log("clip override 0: " + clipOverrides[0]);
        Debug.Log("clip override 1: " + clipOverrides[1]);
        Debug.Log("clip override 2: " + clipOverrides[2]);
    }

    public AnimationClip FindClip(string name)
    {
        foreach (var animClip in animator.runtimeAnimatorController.animationClips)
        {
            if (animClip.name == name)
            {
                return animClip;
            }
        }
        return null;
    }

    public void UpdateAnimationClip(string animationName, string newClipName)
    {
        UpdateAnimationClip(animationName, FindClip(newClipName));
    }

    public void UpdateAnimationClip(string animationName, AnimationClip newClip)
    {
        clipOverrides[animationName] = newClip;
        animatorOverrideController.ApplyOverrides(clipOverrides);
        /*for (int i = 0; i < clipOverrides.Count; i++)
        {
            if (clipOverrides[i].Key.name == animationName)
            {
                clipOverrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(clipOverrides[i].Key, newClip);
                break;
            }
        }
        animatorOverrideController.ApplyOverrides(clipOverrides);*/
    }

    public void Update()
    {

    }
}