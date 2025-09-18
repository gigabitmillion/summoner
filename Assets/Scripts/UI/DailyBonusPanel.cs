using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyBonusPanel : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private ParamCalculator paramCalculator;
    private AdmobManager admobManager;

    //[SerializeField] private JewelParam jewelParam;

    [SerializeField] private Button getBtn;
    [SerializeField] private Button adBtn;

    //魔石
    [SerializeField] private GameObject parentObj;
    [SerializeField] private TextMeshProUGUI jewelName;
    private string[] jewelNames = { "ガーネット", "アメジスト", "アクアマリン", "ダイヤモンド", "エメラルド", "パール", "ルビー", "ペリドット", "サファイア", "オパール", "トパーズ", "ターコイズ", "ラピスラズリ" };
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI lvText;
    [SerializeField] private TextMeshProUGUI subText;
    [SerializeField] private TextMeshProUGUI paramText;

    [SerializeField] private Sprite[] jewelImage;

    private int lot;

    //クリスタル
    [SerializeField] private CrystalField crystalField;
    [SerializeField] private TextMeshProUGUI crystalText;
    [SerializeField] private TextMeshProUGUI loginCountText;
    private int loginCount;
    private int loginCrystalBonusNum;

    //Ad
    [SerializeField] private TextMeshProUGUI errorAdText;


    private bool isPushed;

    private void OnEnable()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;
        if (admobManager == null) admobManager = AdmobManager.Instance;

        saveLoadManager.isActiveBonusPanel = 3;
        gameManager.SetIsOpeningPanel(true);
        //gameManager.isOpeningPanel = true;

        CheckLoginDays();

        if (saveLoadManager.isFinishedDailyBonusAd)
        {
            adBtn.gameObject.SetActive(false);
            lot = saveLoadManager.dailyBonusLot;
            loginCrystalBonusNum *= 2;
            UpdateUI(lot);
        }
        else if (saveLoadManager.isFinishedDailyBonusLot)
        {
            adBtn.gameObject.SetActive(true);
            lot = saveLoadManager.dailyBonusLot;
            UpdateUI(lot);
        }
        else
        {
            adBtn.gameObject.SetActive(true);
            LotJewel();
        }

        errorAdText.gameObject.SetActive(false);

        isPushed = false;
    }

    void Start()
    {
        getBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            GoNext();
        });

        adBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            GoToAd();
        });
    }

    private void GoNext()
    {
        saveLoadManager.SavelastGetDailyBonusDay();
        saveLoadManager.isActiveBonusPanel = 0;
        saveLoadManager.isFinishedDailyBonusLot = false;
        saveLoadManager.isFinishedDailyBonusAd = false;
        gameManager.SetIsOpeningPanel(false);
        //gameManager.isOpeningPanel = false;
        parentObj.SetActive(false);
    }

    private void GoToAd()
    {
        gameManager.SetIsPlayingAd(true);
        admobManager.OnReward();
    }

    private void Update()
    {
        if (isPushed == false) return;

        if (saveLoadManager.isErrorReword)
        {
            saveLoadManager.isErrorReword = false;
            errorAdText.gameObject.SetActive(true);
            gameManager.SetIsPlayingAd(false);
            isPushed = false;
        }

        if (saveLoadManager.isFinishedReword)
        {
            saveLoadManager.isFinishedReword = false;
            AddJewel();
            adBtn.gameObject.SetActive(false);
            gameManager.SetIsPlayingAd(false);
            isPushed = false;
        }
    }

    private void LotJewel()
    {
        // MaxLvに達していないジュエルのみを抽選対象にする
        var availableJewels = new List<int>();
        for (int i = 0; i < saveLoadManager.jewelMaxLv.Length; i++)
        {
            if (saveLoadManager.LoadJewelLevel(i) < saveLoadManager.jewelMaxLv[i]-1) //アクアマリンボーナスで2個の可能性があるのでMaxから2確保
            {
                availableJewels.Add(i);
            }
        }

        if (availableJewels.Count > 0)
        {
            soundManager.PlaySound(soundManager.get);
            //lot = Random.Range(0, 13);
            lot = availableJewels[Random.Range(0, availableJewels.Count)];
            int lv = saveLoadManager.LoadJewelLevel(lot) + paramCalculator.FetchDailyBonus();
            saveLoadManager.SaveJewelLevel(lot, lv); //アクアマリンボーナス含めた個数ぶんレベルアップ
            UpdateUI(lot);
        }
        else
        {
            // ここに全てのジュエルがMaxLvの場合の処理を書く
            parentObj.SetActive(false);
        }

        saveLoadManager.SaveAddCrystal(loginCrystalBonusNum);
        crystalField.UpdateCrystalText();

        saveLoadManager.isFinishedDailyBonusLot = true;
        saveLoadManager.dailyBonusLot = lot;
    }

    private void AddJewel()
    {
        soundManager.PlaySound(soundManager.get);
        saveLoadManager.SaveJewelLevel(lot, saveLoadManager.LoadJewelLevel(lot) + 1);
        saveLoadManager.SaveAddCrystal(loginCrystalBonusNum);
        crystalField.UpdateCrystalText();
        loginCrystalBonusNum *= 2;
        saveLoadManager.isFinishedDailyBonusAd = true;
        UpdateUI(lot);
    }

    private void UpdateUI(int i)
    {
        //魔石関連
        jewelName.text = jewelNames[i];
        iconImage.sprite = jewelImage[i];

        if (saveLoadManager.LoadJewelLevel(i) >= saveLoadManager.jewelMaxLv[i])
        {
            lvText.text = "Lv.Max";
            adBtn.gameObject.SetActive(false); // MaxLvなら広告ボタンを非アクティブにする
        }
        else
        {
            lvText.text = $"Lv.{saveLoadManager.LoadJewelLevel(i)}";
        }

        subText.text = FetchSubText(i);
        paramText.text = paramCalculator.FetchParamText(i);

        //クリスタル関連
        crystalText.text = $"{loginCrystalBonusNum}";
        loginCountText.text = $"連続ログイン{loginCount}日目";
    }

    private void CheckLoginDays()
    {
        loginCount = saveLoadManager.LoadConsecutiveLoginDays();

        // 連続ログイン日数が2日未満の場合は1に設定
        if (loginCount < 2)
        {
            loginCrystalBonusNum = 1;
        }        
        else if (loginCount % 7 == 0)　// 7の倍数の日（7日、14日、21日...）はボーナスが5
        {
            loginCrystalBonusNum = 5;
        }
        else　// それ以外の日はボーナスが2
        {
            loginCrystalBonusNum = 2;
        }
    }

    private string FetchSubText(int i)
    {
        switch (i)
        {
            case 0: return "ファイヤーアローの攻撃力が増加";
            case 1: return "モンスターのHPが減少";
            case 2: return "転生時に保有しているコインが増加";
            case 3: return "フェアリーから一定確率で魔石を獲得";
            case 4: return "オフライン時のコイン獲得が上昇";
            case 5: return "デイリーボーナスの報酬が増加";
            case 6: return "ファイヤーアローのクリティカルダメージ上昇";
            case 7: return "幻獣のレベルアップに必要なコインが減少";
            case 8: return "ファイヤーアローのクリティカル発生率上昇";
            case 9: return "ファイヤーアローのレベルアップに必要なコインが減少";
            case 10: return "幻獣の攻撃力が増加";
            case 11: return "モンスターからの獲得コインが増加";
            case 12: return "フェアリーからの報酬量が増加";
            case 13: return "レベル500の幻獣の攻撃力が増加";
            case 14: return "レベル500の幻獣のサイズがアップ";
            case 15: return "クリスタル保有数に応じて幻獣の攻撃力が増加";
            case 16: return "レベル1000の幻獣の攻撃力が増加";
            default: return "";
        }
    }
}