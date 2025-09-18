using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffPanelMagic : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private TweenManager tweenManager;
    private ParamCalculator paramCalculator;
    private NumConverter numConverter;

    [SerializeField] private CoinField coinField;

    [SerializeField] private GameObject prestigePanel;
    [SerializeField] private GameObject fairyField;

    [SerializeField] private Button unitUpBtn;
    [SerializeField] private TextMeshProUGUI unitUpText;
    [SerializeField] private Button closeBtn;

    [SerializeField] private GameObject[] iconBase;
    [SerializeField] private TextMeshProUGUI[] lvText;
    [SerializeField] private TextMeshProUGUI[] paramText;
    [SerializeField] private Button[] lvUpBtn;
    [SerializeField] private TextMeshProUGUI[] costText;
    [SerializeField] private TextMeshProUGUI[] costTitle;
    [SerializeField] private GameObject[] info;
    [SerializeField] private ScrollView0 scroll;
    [SerializeField] private TextMeshProUGUI commentSeal; //エネミー封印の条件文

    private List<int>    magicLv =        new List<int>();  //魔法のレベル
    private List<double> magicParam =     new List<double>();  //魔法のダメージ
    private List<string> magicParamText = new List<string>();  //魔法のパラメータ表記
    private List<double> magicCost  =     new List<double>();  //魔法のコスト

    private string attackText;

    private int unitUpNum; //UnitUpBtnの状態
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

        if (saveLoadManager.languageJpn) attackText = "攻撃力:";
        else attackText = "ATK:";

        UpdateMagicParam();
        UpdateBuffContentUIAll();
    }

    void Start()
    {
        unitUpBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);

            switch (unitUpNum)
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
    }

    private void PushLvUpBtn(int i)
    {
        if (isPushed) return;
        if (saveLoadManager.LoadCoin() < magicCost[i]) return;
        isPushed = true;
        soundManager.PlaySound(soundManager.levelup);
        tweenManager.PushUIEffect(iconBase[i].transform);
        tweenManager.PushUIEffect(lvUpBtn[i].transform);
        scroll.SaveScrollPosition();
        LevelUp(i);
        isPushed = false;
    }

    private void UpdateMagicParam()
    {
        //リストを 毎回初期化してはじめから追加しなおす
        magicLv = new List<int>();      //魔法のレベル
        magicParam = new List<double>();  //魔法のダメージ初期化
        magicParamText = new List<string>(); //魔法のパラメータテキスト 
        magicCost  = new List<double>();  //魔法のコスト初期化

        //0番 ファイヤーアロー
        magicLv.Add(saveLoadManager.LoadFireArrowLv());
        magicParam.Add(paramCalculator.FetchFireArrowDamageBase());
        magicParamText.Add($"{attackText}{numConverter.ConvertFormatJpnNumTextTwoDigit(magicParam[0])}");
        magicCost.Add(paramCalculator.FetchFireArrowCost());
        //1番 モンスター封印
        magicLv.Add(saveLoadManager.LoadSealLv());
        if(magicLv[1]==0)
        {
            magicParam.Add(1);
            magicParamText.Add($"最低モンスターレベル:{magicParam[1]}");
            magicCost.Add(paramCalculator.CalculateEnemyHPforSeal(21));
            commentSeal.text = $"条件:レベル20以上";
        }
        else
        {
            magicParam.Add(magicLv[1] * 10);
            magicParamText.Add($"最低モンスターレベル:{magicParam[1]}");
            magicCost.Add(paramCalculator.CalculateEnemyHPforSeal((((magicLv[1]+2) * 10))+1)); //SealLV1は最低10、Lv31の獲得コインで最低20へ上昇
            commentSeal.text = $"条件:レベル{(magicLv[1] + 2) * 10}以上";
        }
        //2番 ファイヤーアロークリティカル確率
        magicLv.Add(saveLoadManager.LoadFireArrowCriLv());
        magicParam.Add(paramCalculator.FetchFireArrowCriRate());  //int
        magicParamText.Add($"クリティカル確率:{(int)Math.Round(magicParam[2])}％");
        magicCost.Add(paramCalculator.FetchFireArrowCriRateCost());
        //3番 ファイヤーアロークリティカルダメージレート
        magicLv.Add(saveLoadManager.LoadFireArrowCriDamageLv());
        magicParam.Add(paramCalculator.FetchFireArrowCriDamageRate()*100); //float
        magicParamText.Add($"クリティカル加算:+{(int)Math.Round(magicParam[3])}％");
        magicCost.Add(paramCalculator.FetchFireArrowCriDamageRateCost());
        //4番 フェアリーコール  (MaxEnemyLevel÷15=coinの何倍かもらえる)
        magicLv.Add(saveLoadManager.LoadFairyCallLv());
        magicParam.Add((int)Math.Round(paramCalculator.FetchFairyCallRate()*100));
        magicParamText.Add($"フェアリー報酬:+{magicParam[4]}％");
        magicCost.Add(paramCalculator.FetchFairyCallCost());
        //5番 アタックバフ
        magicLv.Add(saveLoadManager.LoadAttackBuffLv());
        magicParam.Add(paramCalculator.FetchAttackBuffRate()*100); //float
        magicParamText.Add($"ダメージ加算:+{(int)Math.Round(magicParam[5])}％");
        magicCost.Add(paramCalculator.FetchAttackBuffCost());
        //6番 幻獣の祝福
        magicLv.Add(saveLoadManager.LoadBlessLv());
        magicParam.Add(paramCalculator.FetchBlessRate()*100); //float
        magicParamText.Add($"幻獣総攻撃力の{(int)Math.Round(magicParam[6])}％加算");
        magicCost.Add(paramCalculator.FetchBlessCost());
        //7番 転生
        magicLv.Add(0);
        magicParam.Add(saveLoadManager.LoadPrestigeCount());
        magicParamText.Add($"転生回数:{(int)Math.Round(magicParam[7])}回目");
        magicCost.Add(5000000);
    }

    private void LevelUp(int i)
    {
        int unit = 1;

        if(i==0) //ファイヤーアロー
        {
            // 現在のレベルとコストを取得
            int faLv = magicLv[i];
            double cost = magicCost[i];
            double coin = saveLoadManager.LoadCoin();
            double costSum = 0;

            while (coin >= cost)
            {
                coin -= cost;
                faLv++;
                costSum += cost;

                // 次のレベルアップに必要なコストを更新
                cost = paramCalculator.FetchFireArrowCostForLvUp(faLv);

                // 次のレベルが1or10or50or100の倍数に達した場合、ループを抜ける
                if (faLv % unitUpNum == 0)
                {
                    break;
                }
            }
            saveLoadManager.SaveAddCoin(-costSum);
            saveLoadManager.SaveFireArrowLv(faLv);
        }
        else if(i==7) //転生魔法
        {
            prestigePanel.SetActive(true);
        }
        else if(i==4) //フェアリーコール
        {
            saveLoadManager.SaveAddCoin(magicCost[i] * -unit);
            saveLoadManager.SaveMagicLv(i, magicLv[i] + unit);
            if(saveLoadManager.LoadFairyCallLv()==1)
            {
                soundManager.PlaySound(soundManager.fairy);
                fairyField.SetActive(true);
            }
        }
        else
        {
            saveLoadManager.SaveAddCoin(magicCost[i] * -unit);
            saveLoadManager.SaveMagicLv(i, magicLv[i] + unit);
        }

        UpdateMagicParam();
        UpdateBuffContentUIAll();
    }

    public void UpdateBuffContentUIAll()
    {
        double coin = saveLoadManager.LoadCoin();

        for (int i = 0; i < lvUpBtn.Length; i++)
        {
            int index = i;
            if (coin < magicCost[index]) //costよりcoinが少ない
            {
                lvUpBtn[index].colors = SetButtonColor(lvUpBtn[i], Color.black, false);
            }
            else //cost以上のcoinを保有
            {
                if (index == 1 && saveLoadManager.LoadEnemyLvMax() < ((magicLv[1]+2) *10)) //モンスター封印が選択され、EnemyLvMaxが封印Lv+2の10倍以下
                {
                    lvUpBtn[index].colors = SetButtonColor(lvUpBtn[i], Color.black, false);
                }
                else if (index == 7 && magicLv[0] < 100) //転生魔法が選択され、ファイヤーアローレベルが100未満
                {
                    lvUpBtn[index].colors = SetButtonColor(lvUpBtn[i], Color.black, false);
                }
                else
                {
                    lvUpBtn[index].colors = SetButtonColor(lvUpBtn[i], Color.white, true);
                }
            }
            UpdateBuffContentUI(index);
        }
    }

    private void UpdateBuffContentUI(int i)
    {
        double coin = saveLoadManager.LoadCoin();
        lvText[i].text    = $"Lv.{magicLv[i]}";
        costText[i].text  = $"{numConverter.ConvertFormatJpnNumTextTopDigitPlus(magicCost[i])}";

        if(i==0) //ファイヤーアロー
        {
            if(magicLv[i] == 1) //ファイヤーアローLv1の時の設定
            {
                if (coin < magicCost[i]) info[i].SetActive(false);
                else info[i].SetActive(true);
            }
            else
            {
                info[i].SetActive(false);
            }

            paramText[i].text = magicParamText[i];
            costTitle[i].text = "レベルアップ";
        }
        else if (i==7) //転生魔法の特別なテキスト設定
        {
            paramText[i].text = "";
            costTitle[i].text = "転生";
            if (coin < magicCost[i] || magicLv[0] < 100) info[i].SetActive(false);
            else info[i].SetActive(true);
        }
        else
        {
            if (magicLv[i] == 0)
            {
                if(i==1 || i==2 || i==3) paramText[i].text = magicParamText[i];
                else paramText[i].text = "";

                costTitle[i].text = "習得";

                if(i==1)
                {
                    if (coin < magicCost[i] || saveLoadManager.LoadEnemyLvMax() < ((magicLv[1] + 2) * 10)) info[i].SetActive(false);
                    else info[i].SetActive(true);
                }
                else
                {
                    if (coin < magicCost[i]) info[i].SetActive(false);
                    else info[i].SetActive(true);
                }
            }
            else
            {
                paramText[i].text = magicParamText[i];
                costTitle[i].text = "レベルアップ";
                info[i].SetActive(false);
            }
        }

        if (i == 2 && magicLv[i] == 20) // ファイヤーアロークリティカル確率がレベル20の場合
        {
            lvText[i].text = "Lv.Max";
            costText[i].text = "Lv.Max";
            lvUpBtn[i].colors = SetButtonColor(lvUpBtn[i], Color.black, false);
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