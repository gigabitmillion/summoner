using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuffPanelBoost : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private TweenManager tweenManager;
    private ParamCalculator paramCalculator;
    private NumConverter numConverter;
    private AdmobManager admobManager;

    [SerializeField] private GameObject getJewelPanel;

    [SerializeField] private Button closeBtn;

    [SerializeField] private TextMeshProUGUI[] paramText;
    [SerializeField] private Button[] boostBtn;

    [SerializeField] private BoostTimer boostTimer;

    private float lastUpdateTime = 0f;
    //private readonly int maxCountdownTime = 600; // 10分を秒単位に変換

    [SerializeField] private GameObject[] blocks;
    [SerializeField] private GameObject[] iconBase;
    [SerializeField] private Image[] iconImage;
    [SerializeField] private TextMeshProUGUI[] lvText;
    [SerializeField] private Button[] lvUpBtn;
    [SerializeField] private TextMeshProUGUI[] costText;
    [SerializeField] private TextMeshProUGUI[] costTitle;

    [SerializeField] private Button overKillSkipSwitch;
    [SerializeField] private GameObject overKillSkipSwitchOn;
    [SerializeField] private GameObject overKillSkipSwitchOff;

    [SerializeField] private GameObject helpInfoObj;
    [SerializeField] private Button helpInfoBtn;

    [SerializeField] private ScrollView3 scroll;

    private int[] buffCosts = new int[] { 3, 2, 5, 5, 10, 10, 3, 2, 20 };

    [SerializeField] private CrystalField crystalField;

    [SerializeField] private GameObject whimBoostPanelObj;
    [SerializeField] private GameObject[] hitSummonImages;
    [SerializeField] private SummonedGenerator summonedGenerator;

    private int _pushedIndex;
    //private bool isBoost;
    //private bool[] _isBoostByNum = new bool[3];
    private bool _isPushed;

    private void OnEnable()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;
        if (numConverter == null) numConverter = NumConverter.Instance;
        if (admobManager == null) admobManager = AdmobManager.Instance;

        /*
        if (isBoost)
        {
            pushedIndex = saveLoadManager.LoadBoostNum()-1;
            BoostBtnSetting(false);
        }
        else
        {
            pushedIndex = 0;
            saveLoadManager.SaveBoostNum(0);
            BoostBtnSetting(true);
        }
        */

        //ハードモードならアクティブ
        blocks[6].SetActive(saveLoadManager.LoadIsHardMode());
        blocks[7].SetActive(saveLoadManager.LoadIsHardMode());

        _isPushed = false;

        boostTimer.CheckIfFinishedBoost();

        UpdateBuffContentUIAll();
    }

    void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            if (_isPushed) return;
            _isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveBuffPanel = 0;
            _isPushed = false;
            this.gameObject.SetActive(false);
        });

        overKillSkipSwitch.onClick.AddListener(() =>
        {
            if (_isPushed) return;
            _isPushed = true;
            soundManager.PlaySound(soundManager.kachi);

            if (saveLoadManager.LoadIsOffOverKillSkip()) saveLoadManager.SaveIsOffOverKillSkip(false);
            else saveLoadManager.SaveIsOffOverKillSkip(true);

            UpdateOverkillSwitch();

            _isPushed = false;
        });

        for (int i = 0; i < boostBtn.Length; i++)
        {
            int index = i; // Important: create a local copy of the index for the lambda capture
            boostBtn[i].onClick.AddListener(() => PushBoostBtn(index));
        }

        for (int i = 0; i < lvUpBtn.Length; i++)
        {
            int index = i; // Important: create a local copy of the index for the lambda capture
            lvUpBtn[i].onClick.AddListener(() => PushLvUpBtn(index));
        }

        helpInfoBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveHelpInfoPanel = 2;
            helpInfoObj.SetActive(true);
        });
    }

    private void PushBoostBtn(int i)
    {
        if (_isPushed) return;
        _isPushed = true;
        soundManager.PlaySound(soundManager.levelup);
        tweenManager.PushUIEffect(boostBtn[i].transform);
        _pushedIndex = i;
        GoToAd();
    }

    private void GoToAd()
    {
        gameManager.SetIsPlayingAd(true);
        //gameManager.isPlayingAd = true;
        admobManager.OnReward();
    }

    private void StartBoost()
    {
        //BoostBtnSetting(false);
        BoostBtnSettingByNum(_pushedIndex,false);
        var startTime = DateTime.UtcNow;
        var endTime = startTime.AddMinutes(10);
        //saveLoadManager.SaveEndTimeBoost(endTime);
        saveLoadManager.SaveEndTimeBoostByNum(_pushedIndex,endTime);

        //既に発動しているブーストがあれば効果時間を1分延長する
        for (int i = 0; i < saveLoadManager.LoadIsBoostByNum().Length; i++)
        {
            if (saveLoadManager.LoadIsBoostSomeNum(i))
            {
                DateTime time = saveLoadManager.LoadEndTimeBoostSomeNum(i);
                time = time.AddMinutes(1);
                saveLoadManager.SaveEndTimeBoostByNum(i,time);
            }
        }

        //isBoost = true;
        //saveLoadManager.SaveBoostNum(pushedIndex + 1);
        //_isBoostByNum[_pushedIndex] = true;
        if (saveLoadManager.LoadHyperBoostLv() > 0 && _pushedIndex != 2) //ハイパーブースト適用チェック boost3には適用しない
        {
            saveLoadManager.SaveIfHyperBoost(true);
            saveLoadManager.SaveHyperBoostLv(0);
        }
        boostTimer.StartBoostTimerCountByNum(_pushedIndex);
        paramCalculator.UpdateParam(); //パラメータ更新
        UpdateBuffContentUIAll();
        gameManager.SetIsPlayingAd(false);
        //gameManager.isPlayingAd = false;
    }

    private void Update()
    {
        if (_isPushed)
        {
            if (saveLoadManager.isErrorReword)
            {
                saveLoadManager.isErrorReword = false;
                _isPushed = false;
                gameManager.SetIsPlayingAd(false);
                //gameManager.isPlayingAd = false;
            }

            if (saveLoadManager.isFinishedReword)
            {
                saveLoadManager.isFinishedReword = false;
                StartBoost();
                _isPushed = false;
            }
        }

        /* Updateの中に

        if (isBoost == false) return; //ブースト中でない

        if (Time.time - lastUpdateTime < 1f) return; // 1秒ごとに処理を実行
        lastUpdateTime = Time.time;
     
        var currentTime = DateTime.UtcNow;
        var endTime = saveLoadManager.LoadEndTimeBoost();

        if (currentTime >= endTime)
        {
            // カウントダウン終了
            for (int i = 0; i < boostBtn.Length; i++)
            {
                boostBtn[i].gameObject.SetActive(true);
                paramText[i].text = "効果時間: 600秒";
                if (saveLoadManager.languageJpn==false) paramText[i].text = "Effect time: 600sec";
            }
            isBoost = false;

            if (saveLoadManager.LoadIfHyperBoost())
            {
                saveLoadManager.SaveIfHyperBoost(false);
            }
        }
        else
        {
            // カウントダウン中
            var remainingTime = endTime - currentTime;
            var seconds = (int)remainingTime.TotalSeconds;
            paramText[pushedIndex].text = $"ブースト中　残り時間:{seconds}秒";
            if (saveLoadManager.languageJpn == false) paramText[pushedIndex].text = $"Active　Remaining time:{seconds}sec";
        }
        */

    }

    public void FinishBoost(int num)
    {
        // カウントダウン終了
        BoostBtnSettingByNum(num, true);
        //_isBoostByNum[num] = false;
        UpdateBuffContentUIAll();
    }

    public void ContinueBoost(int num, int seconds)
    {
        paramText[num].text = $"ブースト中　残り時間:{seconds}秒";
        if (saveLoadManager.languageJpn == false) paramText[num].text = $"Active　Remaining time:{seconds}sec";
    }

    public void FinishAllBoost()
    {
        //isBoost = false;
        UpdateBuffContentUIAll();
    }

    private void BoostBtnSettingByNum(int num, bool boolean)
    {
        boostBtn[num].gameObject.SetActive(boolean);

        if (boolean)
        {
            paramText[num].text = "効果時間: 600秒";
            if (saveLoadManager.languageJpn == false) paramText[num].text = "Effect time: 600sec";
        }
    }

    private void BoostBtnSetting(bool boolian)
    {
        for (int i = 0; i < boostBtn.Length; i++)
        {
            boostBtn[i].gameObject.SetActive(boolian);

            if(boolian)
            {
                paramText[i].text = "効果時間: 600秒";
                if (saveLoadManager.languageJpn == false) paramText[i].text = "Effect time: 600sec";
            }
        }
    }

    private void PushLvUpBtn(int i)
    {
        if (_isPushed) return;
        if (saveLoadManager.LoadCrystal() < buffCosts[i]) return;
        _isPushed = true;
        soundManager.PlaySound(soundManager.levelup);
        tweenManager.PushUIEffect(iconBase[i].transform);
        tweenManager.PushUIEffect(lvUpBtn[i].transform);
        scroll.SaveScrollPosition();
        LevelUp(i);
    }

    private int CalculateCost(int i)
    {
        int cost = 0;

        if (i == 2) //TargetRockの場合
        {
            cost = buffCosts[i];
            if (saveLoadManager.LoadTargetRockLv() >= 1) cost *= 4;
        }
        else if (i == 3)//OverkillSkipの場合
        {
            cost = buffCosts[i] * (saveLoadManager.LoadOverkillSkipLv() + 1);
        }
        else if (i == 7)//きまぐれブースターの場合
        {
            cost = buffCosts[i] + (saveLoadManager.LoadWhimBoosterLv());
        }
        else
        {
            cost = buffCosts[i];
        }

        return cost;
    }

    private void LevelUp(int i)
    {
        saveLoadManager.SaveAddCrystal(-CalculateCost(i));
        crystalField.UpdateCrystalText();

        switch(i)
        {
            case 0:
                saveLoadManager.SaveHyperBoostLv(saveLoadManager.LoadHyperBoostLv()+1); break;
            case 1:
                saveLoadManager.isBoxJewel = true;
                getJewelPanel.SetActive(true); break;
            case 2:
                saveLoadManager.SaveTargetRockLv(saveLoadManager.LoadTargetRockLv() + 1); break;
            case 3:
                saveLoadManager.SaveOverkillSkipLv(saveLoadManager.LoadOverkillSkipLv() + 1); break;
            case 4:
                saveLoadManager.SaveJewelStackLv(saveLoadManager.LoadJewelStackLv() + 1); break;
            case 5:
                saveLoadManager.SaveConnectTimeLv(saveLoadManager.LoadConnectTimeLv() + 1); break;
            case 6:
                saveLoadManager.SaveHelpBahamutLv(saveLoadManager.LoadHelpBahamutLv() + 1); UnrockBahamut(); break;
            case 7:
                saveLoadManager.SaveWhimBoosterLv(saveLoadManager.LoadWhimBoosterLv() + 1); LotWhimBooster(); break;
            case 8:
                saveLoadManager.SaveFairyFashionPareoLv(saveLoadManager.LoadFairyFashionPareoLv() + 1); break;
        }

        UpdateBuffContentUIAll();

        _isPushed = false;
    }

    private void UnrockBahamut()
    {
        paramCalculator.UpdateParam();
        summonedGenerator.InstantiateSummoned();
        StartCoroutine(summonedGenerator.ActivateSummonEffect());
        saveLoadManager.isActiveBuffPanel = 0;
        this.gameObject.SetActive(false);
    }

    private void LotWhimBooster()
    {
        List<int> availableSummonIndices = new List<int>();

        for (int i = 0; i < saveLoadManager.LoadOpenedSummon().Count; i++)
        {
            if (saveLoadManager.LoadSummonedLevel(i) > 0) // レベルが0より大きい場合のみリストに追加
            {
                availableSummonIndices.Add(i);
            }
        }

        // リストのiからランダムにひとつ選ぶ
        int selectedSummonIndex = availableSummonIndices[UnityEngine.Random.Range(0, availableSummonIndices.Count)];
        // ランダムに選ばれたiを保存
        saveLoadManager.SaveWhimBoosterIndices(saveLoadManager.LoadWhimBoosterLv(), selectedSummonIndex);

        paramCalculator.UpdateParam();

        StartCoroutine(showHitSummonImage(selectedSummonIndex));
    }

    private IEnumerator showHitSummonImage(int index)
    {
        whimBoostPanelObj.SetActive(true);
        gameManager.SetIsOpeningPanel(true);

        for (int i = 0; i < hitSummonImages.Length; i++)
        {
            if (i == index) hitSummonImages[i].SetActive(true);
            else hitSummonImages[i].SetActive(false);
        }

        tweenManager.ShakeCamera();

        yield return saveLoadManager.wait20;

        gameManager.SetIsOpeningPanel(false);
        whimBoostPanelObj.SetActive(false);
    }


    public void UpdateBuffContentUIAll()
    {
        //isBoost = saveLoadManager.LoadIsBoost();
        //_isBoostByNum = saveLoadManager.LoadIsBoostByNum();
        for (int i = 0; i < saveLoadManager.LoadIsBoostByNum().Length; i++)
        {
            if (saveLoadManager.LoadIsBoostSomeNum(i))
            {
                BoostBtnSettingByNum(i, false);
            }
            else
            {
                //_pushedIndex = 0;
                BoostBtnSettingByNum(i, true);
            }
        }

        int crystal = saveLoadManager.LoadCrystal();

        for (int i = 0; i < lvUpBtn.Length; i++)
        {
            if (crystal < CalculateCost(i))
            {
                lvUpBtn[i].colors = SetButtonColor(lvUpBtn[i], Color.black, false);
            }
            else
            {
                lvUpBtn[i].colors = SetButtonColor(lvUpBtn[i], Color.white, true);
            }
            UpdateBuffContentUI(i);
        }

        //オーバーキルスキップのスイッチ表示
        UpdateOverkillSwitch();
    }

    private void UpdateOverkillSwitch()
    {
        if (saveLoadManager.LoadOverkillSkipLv() > 0)
        {
            overKillSkipSwitch.gameObject.SetActive(true);

            if (saveLoadManager.LoadIsOffOverKillSkip())
            {
                overKillSkipSwitchOff.SetActive(true);
                overKillSkipSwitchOn.SetActive(false);
            }
            else
            {
                overKillSkipSwitchOff.SetActive(false);
                overKillSkipSwitchOn.SetActive(true);
            }
        }
        else
        {
            overKillSkipSwitch.gameObject.SetActive(false);
        }
    }


    private void UpdateBuffContentUI(int i)
    {
        int lv = 0;

        switch (i)
        {
            case 0: lv = saveLoadManager.LoadHyperBoostLv(); break;
            case 1: lv = 0; break;
            case 2: lv = saveLoadManager.LoadTargetRockLv(); break;
            case 3: lv = saveLoadManager.LoadOverkillSkipLv(); break;
            case 4: lv = saveLoadManager.LoadJewelStackLv(); break;
            case 5: lv = saveLoadManager.LoadConnectTimeLv(); break;
            case 6: lv = saveLoadManager.LoadHelpBahamutLv(); break;
            case 7: lv = saveLoadManager.LoadWhimBoosterLv(); break;
            case 8: lv = saveLoadManager.LoadFairyFashionPareoLv(); break;
        }

        lvText[i].text = $"Lv.{lv}";
        costText[i].text = $"{CalculateCost(i)}";

        if(i == 7 && saveLoadManager.LoadSummonedLevel(0)==0) //きまぐれブースター　かつ　ドラゴンパピーがレベル0
        {
            costTitle[i].text = "未開放";
            lvUpBtn[i].colors = SetButtonColor(lvUpBtn[i], Color.black, false);
        }
        else if (lv == 0)
        {
            costTitle[i].text = "獲得";
        }
        else if (i == 2 && lv <= 2) //ターゲットロック
        {
            costTitle[i].text = "レベルアップ";
        }
        else if (i == 3 && lv <= 2) //オーバーキルスキップ
        {
            costTitle[i].text = "レベルアップ";
        }
        else if (i == 7 && lv <= 2) //きまぐれブースター
        {
            costTitle[i].text = "獲得";
        }
        else
        {
            costTitle[i].text = "獲得済";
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