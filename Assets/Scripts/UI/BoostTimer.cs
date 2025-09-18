using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BoostTimer : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private ParamCalculator paramCalculator;

    [SerializeField] private BuffPanelBoost buffPanelBoost;
    [SerializeField] private FooterBtn footerBtn;

    [SerializeField] private GameObject reloadCircleObj;
    [SerializeField] private Image reloadCircle;

    private float lastUpdateTime = 0f;
    private readonly int maxCountdownTime = 600; // 10分を秒単位に変換

    private bool _isBoost;
    //private bool[] _isBoostByNum = new bool[3]; 

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        _isBoost = saveLoadManager.LoadIsBoost();
        //_isBoostByNum = saveLoadManager.LoadIsBoostByNum();

        if (_isBoost) reloadCircleObj.SetActive(true);
        else         reloadCircleObj.SetActive(false);
    }

    public void StartBoostTimerCount()
    {
        saveLoadManager.SaveIsBoost(true);
        _isBoost = true;
        reloadCircleObj.SetActive(true);
        footerBtn.ShowInfo(3, false);
    }

    public void StartBoostTimerCountByNum(int num)
    {
        //_isBoostByNum[num] = true;
        saveLoadManager.SaveIsBoostByNum(num, true);
        reloadCircleObj.SetActive(true);
        footerBtn.ShowInfo(3, false);
        saveLoadManager.SaveIsBoost(true);
        _isBoost = true;
    }

    void Update()
    {
        if (_isBoost == false) return;

        if (Time.time - lastUpdateTime < 1f) return; // 1秒ごとに処理を実行
        lastUpdateTime = Time.time;

        CheckIfFinishedBoost();
    }

    public void CheckIfFinishedBoost()
    {
        DateTime[] _endTimeBoostByNum = saveLoadManager.LoadEndTimeBoostByNum();
        int _boostCount = 0;

        //for (int i = 0; i < _isBoostByNum.Length; i++)
        for (int i = 0; i < saveLoadManager.LoadIsBoostByNum().Length; i++)
        {
            var currentTime = DateTime.UtcNow;
            var endTime = _endTimeBoostByNum[i];

            if (endTime == null) continue;

            if (currentTime >= endTime)
            {
                //_isBoostByNum[i] = false;
                saveLoadManager.SaveIsBoostByNum(i, false);

                if (buffPanelBoost.gameObject.activeSelf) //バフパネルのテキスト、ボタン更新
                {
                    buffPanelBoost.FinishBoost(i);
                }
            }
            else
            {
                // カウントダウン中
                var remainingTime = endTime - currentTime;
                var seconds = (int)remainingTime.TotalSeconds;
                reloadCircle.fillAmount = (float)seconds / maxCountdownTime; // reloadCircleのfillAmountを更新

                if(buffPanelBoost.gameObject.activeSelf)　 //バフパネルのテキスト、ボタン更新
                {
                    buffPanelBoost.ContinueBoost(i, seconds);
                }
            }

            if (saveLoadManager.LoadIsBoostSomeNum(i)) _boostCount++;
        }

        if(_boostCount == 0)
        {
            // カウントダウン終了
            reloadCircleObj.SetActive(false);
            _isBoost = false;
            saveLoadManager.SaveIsBoost(false);

            //saveLoadManager.SaveBoostNum(0);

            if (saveLoadManager.LoadIfHyperBoost())
            {
                saveLoadManager.SaveIfHyperBoost(false);
            }

            footerBtn.ShowInfo(3, true);

            if (buffPanelBoost.gameObject.activeSelf)  //バフパネルのテキスト、ボタン更新
            {
                buffPanelBoost.FinishAllBoost();
            }
        }

        paramCalculator.UpdateParam();

        /*
        var currentTime = DateTime.UtcNow;
        var endTime = saveLoadManager.LoadEndTimeBoost();

        if (currentTime >= endTime)
        {
            // カウントダウン終了
            reloadCircleObj.SetActive(false);
            saveLoadManager.SaveIsBoost(false);
            _isBoost = false;
            saveLoadManager.SaveBoostNum(0);

            if (saveLoadManager.LoadIfHyperBoost())
            {
                saveLoadManager.SaveIfHyperBoost(false);
            }

            footerBtn.ShowInfo(3, true);
        }
        else
        {
            // カウントダウン中
            var remainingTime = endTime - currentTime;
            var seconds = (int)remainingTime.TotalSeconds;
            reloadCircle.fillAmount = (float)seconds / maxCountdownTime; // reloadCircleのfillAmountを更新
        }
        */
    }
}
