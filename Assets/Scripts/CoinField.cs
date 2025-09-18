using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class CoinField : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private TweenManager tweenManager;
    private NumConverter numConverter;
    private ParamCalculator paramCalculator;

    [SerializeField] private FooterBtn footerBtn;
    [SerializeField] private BuffPanelMagic buffPanelMagic;
    [SerializeField] private BuffPanelSummon buffPanelSummon;

    private TextMeshProUGUI coinText;
    private Transform coinTextT;
    private double currentCoin;
    private double lastCoin;

    private Transform thisT;

    private bool isCompletedMagic;
    private bool isCompletedSummon;

    private void Start()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (tweenManager    == null) tweenManager = TweenManager.Instance;
        if (numConverter    == null) numConverter = NumConverter.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        currentCoin = saveLoadManager.LoadCoin();

        if (thisT == null) thisT = this.transform;
        if (coinText  == null) coinText  = GetComponentInChildren<TextMeshProUGUI>();
        if (coinTextT == null) coinTextT = coinText.transform;

        coinText.text = numConverter.ConvertFormatJpnNumTextFull(currentCoin);

        CheckIfShowInfo();
        StartCoroutine(UpdateCoinText());
    }

    private IEnumerator UpdateCoinText()
    {
        while (true)
        {
            lastCoin = currentCoin;
            currentCoin = saveLoadManager.LoadCoin();
            if (currentCoin != lastCoin)
            {
                if(currentCoin > lastCoin)
                {
                    StartCoroutine(UpdateCoinTextEffect());
                    CheckIfShowInfo();
                }
                else
                {
                    DecreaseCoinText();
                }
            }
            yield return saveLoadManager.wait10;
        }
    }

    private IEnumerator UpdateCoinTextEffect()
    {
        tweenManager.PushUIEffect(coinTextT);
        yield return saveLoadManager.wait2;
        DOTween.To(() => lastCoin, x => coinText.text = numConverter.ConvertFormatJpnNumTextFull(x), currentCoin, 0.5f);
    }

    private void DecreaseCoinText()
    {
        coinText.text = numConverter.ConvertFormatJpnNumTextFull(currentCoin);
    }

    public void CheckIfShowInfo()
    {
        if(isCompletedSummon==false)
        {
            try
            {
                if (saveLoadManager.LoadIfOpenedSummon(10)) isCompletedSummon = true;
            }
            catch
            {
            }
        }

        switch (saveLoadManager.isActiveBuffPanel)
        {
            case 0: CheckIfShowInfo0(); CheckIfShowInfo1(); break;
            case 1:
                if(buffPanelMagic==null)
                {
                    GameObject buffPanelObj = GameObject.FindGameObjectWithTag("BuffPanelMagic");
                    if (buffPanelObj != null)
                    {
                        buffPanelMagic = buffPanelObj.GetComponent<BuffPanelMagic>();
                        buffPanelMagic.UpdateBuffContentUIAll(); break;
                    }
                    else
                    {
                        CheckIfShowInfo0(); CheckIfShowInfo1(); break;
                    }
                }
                else
                {
                    buffPanelMagic.UpdateBuffContentUIAll(); break;
                }
            case 2:
                if (buffPanelSummon == null)
                {
                    if (isCompletedSummon) break;
                    GameObject buffPanelObj = GameObject.FindGameObjectWithTag("BuffPanelSummon");
                    if (buffPanelObj != null)
                    {
                        buffPanelSummon = buffPanelObj.GetComponent<BuffPanelSummon>();
                        buffPanelSummon.UpdateBuffContentUIAll(); break;
                    }
                    else
                    {
                        CheckIfShowInfo0(); CheckIfShowInfo1(); break;
                    }
                }
                else
                {
                    //if (isCompletedSummon) break;
                    buffPanelSummon.UpdateBuffContentUIAll(); break;
                }
            case 3: CheckIfShowInfo0(); CheckIfShowInfo1(); break;
            case 4: CheckIfShowInfo0(); CheckIfShowInfo1(); break;
        }
    }

    private void CheckIfShowInfo0()
    {
        footerBtn.ShowInfo(0, false);
        if (saveLoadManager.prestigeCount == 0 && saveLoadManager.LoadEnemyLvMax() == 1) return;

        if (saveLoadManager.LoadFireArrowLv() == 1 && currentCoin >= paramCalculator.FetchFireArrowCost())
        { footerBtn.ShowInfo(0, true); return; }
        if (saveLoadManager.LoadSealLv() == 0 && currentCoin >= paramCalculator.CalculateEnemyHPforSeal(21))
        { footerBtn.ShowInfo(0, true); return; }
        if (saveLoadManager.LoadFireArrowCriLv() == 0 && currentCoin >= paramCalculator.FetchFireArrowCriRateCost())
        { footerBtn.ShowInfo(0, true); return; }
        if (saveLoadManager.LoadFireArrowCriDamageLv() == 0 && currentCoin >= paramCalculator.FetchFireArrowCriDamageRateCost())
        { footerBtn.ShowInfo(0, true); return; }
        if (saveLoadManager.LoadFairyCallLv() == 0 && currentCoin >= paramCalculator.FetchFairyCallCost())
        { footerBtn.ShowInfo(0, true); return; }
        if (saveLoadManager.LoadAttackBuffLv() == 0 && currentCoin >= paramCalculator.FetchAttackBuffCost())
        { footerBtn.ShowInfo(0, true); return; }
        if (saveLoadManager.LoadBlessLv() == 0 && currentCoin >= paramCalculator.FetchBlessCost())
        { footerBtn.ShowInfo(0, true); return; }
    }

    private void CheckIfShowInfo1()
    {
        footerBtn.ShowInfo(1, false);

        if (isCompletedSummon) return;
        if (saveLoadManager.prestigeCount == 0 && saveLoadManager.LoadEnemyLvMax() == 1) return;
        if (saveLoadManager.LoadIfOpenedSummon(10)) return;

        for (int i = 0; i < saveLoadManager.summonedLv.Count; i++)
        {
            if (saveLoadManager.openedSummon[i]) continue;

            if (currentCoin >= paramCalculator.FetchSummonedCost(i))
            {
                footerBtn.ShowInfo(1, true); break;
            }
        }
    }
}