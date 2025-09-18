using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossEntrance : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private TweenManager tweenManager;

    void Start()
    {
        saveLoadManager = SaveLoadManager.Instance;
        tweenManager = TweenManager.Instance;

        if (saveLoadManager.LoadEnemyLvMax() % 10 == 0)
        {
            tweenManager.AnimateBossEntrance(this.gameObject);
        }
    }
}
