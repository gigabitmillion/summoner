using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HelpPanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private ParamCalculator paramCalculator;
    private NumConverter numConverter;

    [SerializeField] private Button closeBtn;
    [SerializeField] private TextMeshProUGUI helpText;

    [SerializeField] private GameObject parentObj;

    private int helpSummonIndex;

    private List<string> atkTextTitles; //テキストリスト
    private List<string> atkTexts; //テキストリスト

    private int whimBoostCount;
    private int whimBoostLv;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;
        if (numConverter == null) numConverter = NumConverter.Instance;

        helpSummonIndex = saveLoadManager.isActiveHelpPanelSummon;

        atkTextTitles = new List<string>(); //テキストリスト初期化

        //きまぐれブースターチェック
        whimBoostCount = 0;
        whimBoostLv = saveLoadManager.LoadWhimBoosterLv();
        if(whimBoostLv > 0)
        {
            for (int i = 0; i < whimBoostLv; i++)
            {
                if (saveLoadManager.LoadWhimBoosterIndices(i) == helpSummonIndex)
                {
                    whimBoostCount++;
                }
            }
        }

        if (saveLoadManager.languageJpn)
        {
            atkTextTitles.Add("攻撃力:");
            atkTextTitles.Add("魔石トパーズ:+");
            atkTextTitles.Add("アタックバフ:+");
            atkTextTitles.Add("幻獣の心:+");
            atkTextTitles.Add("ブースト:×");
            if (whimBoostCount > 0) atkTextTitles.Add("きまぐれブースト:×");
        }
        else
        {
            atkTextTitles.Add("ATK:");
            atkTextTitles.Add("Topaz:+");
            atkTextTitles.Add("Attack Buff:+");
            atkTextTitles.Add("Summoned Heart:+");
            atkTextTitles.Add("Boost:×");
            if (whimBoostCount > 0) atkTextTitles.Add("WhimBoost:×");
        }

        UpdateHelpText();
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.ifActiveHelpPanelSummon = false;
            parentObj.SetActive(false);
        });
    }

    private void UpdateHelpText()
    {
        atkTexts = new List<string>(); //テキストリスト初期化

        atkTexts.Add($"{atkTextTitles[0]}{numConverter.ConvertFormatJpnNumTextTwoDigit(paramCalculator.FetchSummonedDamage(helpSummonIndex))}");
        atkTexts.Add($"{atkTextTitles[1]}{(int)Math.Round(paramCalculator.FetchJewelRate(10) * 100)}%");
        atkTexts.Add($"{atkTextTitles[2]}{(int)Math.Round(paramCalculator.FetchAttackBuffRate() * 100)}%");

        float heart = saveLoadManager.LoadSummonedHeart(helpSummonIndex);

        /*
        //イベント効果
        if (saveLoadManager.LoadIfOpenedHeartChoco())
        {
            int choco = saveLoadManager.LoadChoco();
            if (choco > 1000) choco = 1000;
            heart += (heart * (float)(choco / 1000f));
        }
        */

        if (heart > 999.99f) heart = 999.99f;

        atkTexts.Add($"{atkTextTitles[3]}{(int)Math.Round(heart * 100f)}%");



        if(saveLoadManager.LoadIsBoostSomeNum(0)) //攻撃ブーストがかかっているか
        {
            if(saveLoadManager.LoadIfHyperBoost()) //ハイパーブースト取得時
            {
                atkTexts.Add($"{atkTextTitles[4]}400%");
            }
            else
            {
                atkTexts.Add($"{atkTextTitles[4]}200%");
            }
        }
        else
        {
            atkTexts.Add($"{atkTextTitles[4]}100%");
        }

        if(whimBoostCount>0)
        {
            atkTexts.Add($"{atkTextTitles[5]}{100 * (Math.Pow(10, whimBoostCount))}%");
            
            helpText.text = $"{atkTexts[0]}\n{atkTexts[1]}\n{atkTexts[2]}\n{atkTexts[3]}\n{atkTexts[4]}\n{atkTexts[5]}";
        }
        else
        {
            helpText.text = $"{atkTexts[0]}\n{atkTexts[1]}\n{atkTexts[2]}\n{atkTexts[3]}\n{atkTexts[4]}";
        }
    }
}
