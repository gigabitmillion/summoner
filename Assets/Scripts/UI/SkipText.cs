using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkipText : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private TweenManager tweenManager;

    void OnEnable()
    {
        saveLoadManager = SaveLoadManager.Instance;
        tweenManager = TweenManager.Instance;
    }

    public void AnimateSkipText()
    {
        tweenManager.AnimateBossEntrance(this.gameObject);
    }
}
