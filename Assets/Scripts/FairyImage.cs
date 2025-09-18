using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FairyImage : MonoBehaviour
{
    private TweenManager tweenManager;

    private RectTransform thisT;

    private void OnEnable()
    {
        if (tweenManager == null) tweenManager = TweenManager.Instance;

        thisT = GetComponent<RectTransform>();

        tweenManager.FloatUI(thisT);
    }
}
