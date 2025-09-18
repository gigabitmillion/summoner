using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffPanelJewel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private TweenManager tweenManager;
    private ParamCalculator paramCalculator;
    private NumConverter numConverter;

    [SerializeField] private Button closeBtn;

    [SerializeField] private CoinField coinField;

    [SerializeField] private TextMeshProUGUI[] lvText;
    [SerializeField] private TextMeshProUGUI[] paramText;
    [SerializeField] private GameObject[] secretPanel;

    private List<int> jewelLv = new List<int>();  //魔石の数
    private List<float> jewelParam = new List<float>();  //魔石のパラメータ
    private List<string> jewelParamText = new List<string>();  //魔石のパラメータ表記

    [SerializeField] private ScrollView2 scroll;

    [SerializeField] private GameObject helpInfoObj;
    [SerializeField] private Button helpInfoBtn;

    private bool isPushed;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;
        if (numConverter == null) numConverter = NumConverter.Instance;

        isPushed = false;

        UpdateJewelParam();
        UpdateBuffContentUIAll();
    }

    void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveBuffPanel = 0;
            coinField.CheckIfShowInfo();
            isPushed = false;
            this.gameObject.SetActive(false);
        });

        helpInfoBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveHelpInfoPanel = 0;
            helpInfoObj.SetActive(true);
        });
    }

    private void UpdateJewelParam()
    {
        jewelLv = new List<int>();      //魔石のレベル
        jewelParam = new List<float>();  //魔石のダメージ初期化
        jewelParamText = new List<string>(); //魔石のパラメータテキスト 

        for (int i = 0; i < lvText.Length; i++)
        {
            jewelLv.Add(saveLoadManager.LoadJewelLevel(i));
            jewelParam.Add(paramCalculator.FetchJewelRate(i));
            jewelParamText.Add(paramCalculator.FetchParamText(i));

            if(i >= 13)
            {
                secretPanel[i - 13].SetActive(jewelLv[i] == 0);
            }
        }
    }

    public void UpdateBuffContentUIAll()
    {
        double coin = saveLoadManager.LoadCoin();

        for (int i = 0; i < lvText.Length; i++)
        {
            int index = i;
            UpdateBuffContentUI(index);
        }
    }

    private void UpdateBuffContentUI(int i)
    {
        if (jewelLv[i] >= saveLoadManager.jewelMaxLv[i]) lvText[i].text = "Lv.MAX";
        else lvText[i].text = $"Lv.{jewelLv[i]}";
        paramText[i].text = jewelParamText[i];
    }
}