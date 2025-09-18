using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HelpInfoPanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private ParamCalculator paramCalculator;
    private NumConverter numConverter;

    [SerializeField] private Button closeBtn;
    [SerializeField] private TextMeshProUGUI helpText;

    [SerializeField] private GameObject parentObj;

    private int helpInfoIndex;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;
        if (numConverter == null) numConverter = NumConverter.Instance;

        saveLoadManager.ifActiveHelpInfoPanel = true;
        helpInfoIndex = saveLoadManager.isActiveHelpInfoPanel;

        UpdateHelpText();
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.ifActiveHelpInfoPanel = false;
            parentObj.SetActive(false);
        });
    }

    private void UpdateHelpText()
    {
        if (saveLoadManager.languageJpn) UpdateJpnHelpText();
        else UpdateEnHelpText();
    }

    //helpInfoIndex 0:BuffPanelJewel, 2:BuffPanelBoost

    private void UpdateJpnHelpText()
    {
        switch(helpInfoIndex)
        {
            case 0: helpText.text = "魔石：\n転生後も永続強化効果\n入手方法：\nレベル10ごとのボス、\nデイリーボーナス、\nフェアリーボーナス"; break;
          //case 1: helpText.text = "クリスタル：\nブーストメニューの機能解放に使用\n入手方法：\nボスからのランダムドロップ、\nデイリーボーナス、\nバレンタインイベントで獲得したチョコに応じて配布"; break;
            case 1: helpText.text = "クリスタル：\nブーストメニューの機能解放に使用\n入手方法：\nボスからのランダムドロップ、\nデイリーボーナス、\nシーズナルイベント報酬に応じて配布"; break;
            case 2: helpText.text = "Lv1:魔女タップでファイヤーアロー攻撃\nLv2:長押しで継続攻撃\nLv3:長押しでより速く攻撃"; break;
        }
    }

    private void UpdateEnHelpText()
    {
        switch (helpInfoIndex)
        {
            case 0: helpText.text = "Jewel：\n Way of getting: \nBoss、Daily Bonus、Fairy Bonus"; break;
            case 1: helpText.text = "Crystal：\n Use for unlocked features in the boost menu\nWay of Getting：\nBoss、Daily Bonus、\nSeasonal event item"; break;
            case 2: helpText.text = "Lv1:Tap the witch for Fire Arrow attack\nLv2:Hold down for continuous attack\nLv3:Hold down for faster attacks"; break;
        }
    }
}
