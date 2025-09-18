using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlameBar : MonoBehaviour
{
    private TweenManager tweenManager;

    [SerializeField] private GameObject flameBarLD;
    [SerializeField] private GameObject flameBarRD;
    [SerializeField] private GameObject flameBarLU;
    [SerializeField] private GameObject flameBarRU;

    void Start()
    {
        tweenManager = TweenManager.Instance;

        tweenManager.FloatFlameBar(flameBarLU, new Vector3(-0.1f, 0.1f, 0), 1.0f); // 左上から右下へ
        tweenManager.FloatFlameBar(flameBarRU, new Vector3( 0.1f, 0.1f, 0), 1.0f); // 右上から左下へ
        tweenManager.FloatFlameBar(flameBarLD, new Vector3(-0.1f,-0.1f, 0), 1.0f); // 左下から右上へ
        tweenManager.FloatFlameBar(flameBarRD, new Vector3( 0.1f,-0.1f, 0), 1.0f); // 右下から左上へ
    }
}
