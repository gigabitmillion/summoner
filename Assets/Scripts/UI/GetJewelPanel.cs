using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GetJewelPanel : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private ParamCalculator paramCalculator;
    private AdmobManager admobManager;

    [SerializeField] private Button getBtn;
    [SerializeField] private Button adBtn;

    [SerializeField] private GameObject parentObj;
    [SerializeField] private TextMeshProUGUI jewelName;
    private string[] jewelNames = {"ガーネット","アメジスト","アクアマリン","ダイヤモンド","エメラルド",
        　　　　　　　　　　　　　 "パール","ルビー","ペリドット","サファイア","オパール",
                                   "トパーズ","ターコイズ","ラピスラズリ","レッドトパーズ","ムーンストーン",
                                   "ジルコン","インペリアルトパーズ"};
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI lvText;
    [SerializeField] private TextMeshProUGUI subText;
    [SerializeField] private TextMeshProUGUI paramText;

    [SerializeField] private Sprite[] jewelImage;

    private int lot;
    private bool isPushed;

    private void OnEnable()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;
        if (admobManager == null) admobManager = AdmobManager.Instance;

        saveLoadManager.isActiveBonusPanel = 2;
        gameManager.SetIsOpeningPanel(true);
        //gameManager.isOpeningPanel = true;
        adBtn.gameObject.SetActive(true);
        isPushed = false;

        LotJewel();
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
        if(saveLoadManager.isBossJewel)　//ボス討伐時
        {
            saveLoadManager.isBossJewel = false;
            saveLoadManager.isActiveBonusPanel = 0;
            gameManager.SetIsOpeningPanel(false);
            //gameManager.isOpeningPanel = false;
            parentObj.SetActive(false);
            //gameManager.ReloadSceneShort();
        }
        else if(saveLoadManager.isPrestigeJewel) //転生パネルから開いた場合
        {
            saveLoadManager.isPrestigeJewel = false;
            saveLoadManager.isActiveBonusPanel = 0;
            gameManager.SetIsOpeningPanel(false);
            //gameManager.isOpeningPanel = false;
            parentObj.SetActive(false);
        }
        else if (saveLoadManager.isBoxJewel) //ブーストパネルの魔石ボックスかジュエルスタックから開いた場合
        {
            saveLoadManager.isBoxJewel = false;
            saveLoadManager.isActiveBonusPanel = 0;
            gameManager.SetIsOpeningPanel(false);
            //gameManager.isOpeningPanel = false;
            parentObj.SetActive(false);
        }
        else //フェアリーパネルから開いた場合
        {
            saveLoadManager.isActiveBonusPanel = 0;
            gameManager.SetIsOpeningPanel(false);
            //gameManager.isOpeningPanel = false;
            parentObj.SetActive(false);
        }
    }

    private void GoToAd()
    {
        gameManager.SetIsPlayingAd(true);
        admobManager.OnReward();
    }

    private void Update()
    {
        if (isPushed==false) return;

        if (saveLoadManager.isErrorReword)
        {
            saveLoadManager.isErrorReword = false;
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
            if (saveLoadManager.LoadJewelLevel(i) < saveLoadManager.jewelMaxLv[i]) //jewel LvがMax Lvを超えていなければ
            {
                if(i > 15) //jewel noが16以上の場合
                {
                    if (saveLoadManager.LoadEnemyLvMax() < 200) continue; //敵レベルが200以下なら除外
                }
                else if(i > 12) // jewel noが13以上の場合
                {
                    if (saveLoadManager.LoadEnemyLvMax() < 100) continue; //敵レベルが100以下なら除外
                }

                availableJewels.Add(i);
            }
        }

        if (availableJewels.Count > 0)
        {
            soundManager.PlaySound(soundManager.get);
            //lot = Random.Range(0, 13);
            lot = availableJewels[Random.Range(0, availableJewels.Count)];

            if (saveLoadManager.LoadEnemyLvMax() == 11) lot = 0; //最初のBossから落ちるのは必ずガーネット、スキップ発動時以外

            saveLoadManager.SaveJewelLevel(lot, saveLoadManager.LoadJewelLevel(lot) + 1);
            UpdateUI(lot);
        }
        else
        {
            // ここに全てのジュエルがMaxLvの場合の処理を書く
            parentObj.SetActive(false);
        }
    }

    private void AddJewel()
    {
        soundManager.PlaySound(soundManager.get);
        saveLoadManager.SaveJewelLevel(lot, saveLoadManager.LoadJewelLevel(lot)+1);
        UpdateUI(lot);
    }

    private void UpdateUI(int i)
    {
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