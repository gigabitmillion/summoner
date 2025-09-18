using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffPanelSummon : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private TweenManager tweenManager;
    private ParamCalculator paramCalculator;
    private NumConverter numConverter;

    [SerializeField] private CoinField coinField;
    [SerializeField] private SummonedGenerator summonedGenerator;

    [SerializeField] private Button unitUpBtn;
    [SerializeField] private TextMeshProUGUI unitUpText;
    [SerializeField] private Button closeBtn;

    [SerializeField] private GameObject[] blocks;
    [SerializeField] private GameObject[] iconBase;
    [SerializeField] private Image[] iconImage;
    [SerializeField] private TextMeshProUGUI[] summonName;
    [SerializeField] private TextMeshProUGUI[] lvText;
    [SerializeField] private TextMeshProUGUI[] paramText;
    [SerializeField] private Button[] lvUpBtn;
    [SerializeField] private TextMeshProUGUI[] costText;
    [SerializeField] private TextMeshProUGUI[] costTitle;
    [SerializeField] private GameObject[] info;
    [SerializeField] private TextMeshProUGUI[] heartText;
    [SerializeField] private Button[] helpBtn;
    [SerializeField] private GameObject helpPanelObj;

    //イベントバハムート
    [SerializeField] private GameObject blockBahamut;
    [SerializeField] private TextMeshProUGUI paramTextBahamut;

    [SerializeField] private ScrollView1 scroll;

    private int unitUpNum; //UnitUpBtnの状態
    private bool[] isOpenedImage;

    private string attackText;

    private bool isPushed;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;
        if (numConverter == null) numConverter = NumConverter.Instance;

        isPushed = false;
        unitUpNum = saveLoadManager.isUnitUpNum;
        unitUpText.text = $"×{unitUpNum}";
        isOpenedImage = new bool[saveLoadManager.openedSummon.Count];

        if (saveLoadManager.languageJpn) attackText = "攻撃力:";
        else attackText = "ATK:";

        UpdateBuffContentUIAll();
    }

    void Start()
    {
        unitUpBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);

            switch(unitUpNum)
            {
                case 1:   unitUpNum = 10;  break;
                case 10:  unitUpNum = 50;  break;
                case 50:  unitUpNum = 100; break;
                case 100: unitUpNum = 1;   break;
            }

            //unitUpNum *= 10;
            //if (unitUpNum == 1000) unitUpNum = 1;
            unitUpText.text = $"×{unitUpNum}";
            saveLoadManager.isUnitUpNum = unitUpNum;
            isPushed = false;
        });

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

        for (int i = 0; i < lvUpBtn.Length; i++)
        {
            int index = i; // Important: create a local copy of the index for the lambda capture
            lvUpBtn[i].onClick.AddListener(() => PushLvUpBtn(index));
        }

        for (int i = 0; i < helpBtn.Length; i++)
        {
            int index = i; // Important: create a local copy of the index for the lambda capture
            helpBtn[i].onClick.AddListener(() => PushHelpBtn(index));
        }
    }

    private void PushLvUpBtn(int i)
    {
        if (isPushed) return;
        if (saveLoadManager.LoadCoin() < paramCalculator.FetchSummonedCost(i)) return;
        isPushed = true;
        soundManager.PlaySound(soundManager.levelup);
        tweenManager.PushUIEffect(iconBase[i].transform);
        tweenManager.PushUIEffect(lvUpBtn[i].transform);
        scroll.SaveScrollPosition();
        LevelUp(i);
    }

    private void PushHelpBtn(int i)
    {
        if (isPushed) return;
        isPushed = true;
        saveLoadManager.ifActiveHelpPanelSummon = true;
        saveLoadManager.isActiveHelpPanelSummon = i;
        soundManager.PlaySound(soundManager.kachi);
        helpPanelObj.SetActive(true);
        isPushed = false;
    }

    private void LevelUp(int i)
    {
        // 現在のレベルとコストを取得
        int summonedLv = saveLoadManager.LoadSummonedLevel(i);
        double cost = paramCalculator.FetchSummonedCost(i);
        double coin = saveLoadManager.LoadCoin();
        double costSum = 0;

        if(summonedLv!=0)
        {
            while (coin >= cost)
            {
                coin -= cost;
                summonedLv++;
                costSum += cost;

                // 次のレベルアップに必要なコストを更新
                cost = paramCalculator.FetchSummonedCostForLvUp(i, summonedLv);

                // 次のレベルが1or10or50or100の倍数に達した場合、ループを抜ける
                if (summonedLv % unitUpNum == 0)
                {
                    break;
                }
            }
        }
        else
        {
            coin -= cost;
            summonedLv++;
            costSum += cost;
        }

        saveLoadManager.SaveAddCoin(-costSum);
        saveLoadManager.SaveSummonedLevel(i, summonedLv);

        UpdateBuffContentUIAll();

        if (summonedLv==1)
        {
            summonedGenerator.InstantiateSummoned();
            StartCoroutine(summonedGenerator.ActivateSummonEffect());
            saveLoadManager.isActiveBuffPanel = 0;
            coinField.CheckIfShowInfo();
            this.gameObject.SetActive(false);
        }
        isPushed = false;
    }

    public void UpdateBuffContentUIAll()
    {
        //バハムート解放チェック
        if (saveLoadManager.LoadHelpBahamutLv() > 0)
        {
            blockBahamut.SetActive(true);
            paramTextBahamut.text = $"{attackText}{numConverter.ConvertFormatJpnNumTextTwoDigit(paramCalculator.FetchSummonedDamage(11))}";
        }
        else
        {
            blockBahamut.SetActive(false);
        }

        /*
        //イベントバハムートの解放チェック
        if(saveLoadManager.LoadIfOpenedBahamut())
        {
            blockBahamut.SetActive(true);
            paramTextBahamut.text = $"{attackText}{numConverter.ConvertFormatJpnNumTextTwoDigit(paramCalculator.FetchSummonedDamage(11))}";
        }
        else
        {
            blockBahamut.SetActive(false);
        }
        */

        // Blockのアクティブ/非アクティブ状態を設定
        for (int i = 0; i < saveLoadManager.openedSummon.Count; i++)
        {
            if (i == 0 && saveLoadManager.openedSummon[0] == false)
            {
                blocks[0].SetActive(true);
                blocks[1].SetActive(true);
                SetBlocksInactiveStartingFrom(2);
                break;
            }

            if (saveLoadManager.openedSummon[i])
            {
                blocks[i].SetActive(true);
                if (i != (saveLoadManager.openedSummon.Count-1)) blocks[i+1].SetActive(true);
            }
            else
            {
                SetBlocksInactiveStartingFrom(i + 1);
            }
        }

        double coin = saveLoadManager.LoadCoin();

        for (int i = 0; i < blocks.Length; i++)
        {            
            if (blocks[i].activeSelf) // Blockがアクティブな場合にのみ処理
            {
                int index = i;

                if(isOpenedImage[index] == false)
                {
                    iconImage[index].color = saveLoadManager.openedSummon[index] ? Color.white : Color.black;
                    //summonName[index].text = saveLoadManager.openedSummon[index] ? FetchName(index) : "？？？？？";
                    isOpenedImage[index] = saveLoadManager.openedSummon[index];
                }

                if (coin < paramCalculator.FetchSummonedCost(index))
                {
                    lvUpBtn[index].colors = SetButtonColor(lvUpBtn[index], Color.black, false);
                }
                else
                {
                    lvUpBtn[index].colors = SetButtonColor(lvUpBtn[index], Color.white, true);
                }
                UpdateBuffContentUI(index);
            }
        }
    }

    // Block配列の指定されたインデックスから全て非アクティブにする
    private void SetBlocksInactiveStartingFrom(int startIndex)
    {
        for (int i = startIndex; i < blocks.Length; i++)
        {
            blocks[i].SetActive(false);
        }
    }

    private void UpdateBuffContentUI(int i)
    {
        double coin = saveLoadManager.LoadCoin();
        int summonedLv = saveLoadManager.LoadSummonedLevel(i);
        lvText[i].text = $"Lv.{summonedLv}";
        costText[i].text = $"{numConverter.ConvertFormatJpnNumTextTopDigitPlus(paramCalculator.FetchSummonedCost(i))}";
        paramText[i].text = $"{attackText}{numConverter.ConvertFormatJpnNumTextTwoDigit(paramCalculator.FetchSummonedDamage(i))}";

        if (saveLoadManager.prestigeCount == 0)
        {
            heartText[i].gameObject.SetActive(false);
        }
        else
        {
            heartText[i].gameObject.SetActive(true);

            float heart = saveLoadManager.LoadSummonedHeart(i);

            /*
            //イベント効果
            if(saveLoadManager.LoadIfOpenedHeartChoco())
            {
                int choco = saveLoadManager.LoadChoco();
                if (choco > 1000) choco = 1000;
                heart += (heart * (float)(choco / 1000f));
            }
            */

            if (heart > 999.99)
            {
                heartText[i].text = "99999%";
            }
            else
            {
                heartText[i].text = $"{(int)Math.Round(heart * 100f)}%";
            }
        }


        if (summonedLv == 0)
        {
            costTitle[i].text = "召喚";
            if (coin < paramCalculator.FetchSummonedCost(i)) info[i].SetActive(false);
            else info[i].SetActive(true);
        }
        else
        {
            costTitle[i].text = "レベルアップ";
            info[i].SetActive(false);
        }
    }

    private ColorBlock SetButtonColor(Button button, Color color, bool interactable)
    {
        ColorBlock colors = button.colors;
        colors.normalColor = color;
        button.interactable = interactable;
        return colors;
    }
}