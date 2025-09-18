using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Info : MonoBehaviour
{
    private TweenManager tweenManager;

    private RectTransform thisT;
    private Vector3 currenctScale;

    void OnEnable()
    {
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (thisT == null) thisT = GetComponent<RectTransform>();
        currenctScale = Vector3.one;

        tweenManager.InfoAnimation(thisT, currenctScale);
    }

    private void OnDisable()
    {
        thisT.localScale = currenctScale;
    }
}
