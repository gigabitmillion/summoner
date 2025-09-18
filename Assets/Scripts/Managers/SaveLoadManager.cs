using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Linq;

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance { get; private set; }

    private GameManager gameManager;
    private ParamCalculator paramCalculator;

    public bool bgmOn;
    public bool seOn;
    public bool vibOn;
    public float bgmVolume;
    public float seVolume;

    public double coin;
    public double coinHighScore; 　//最大獲得コイン
    public double damageHighScore; //最大ダメージ
    public int crystal;
    public int crystalSum;
    private bool ifExchangedChocoToCrystal; //チョコとクリスタルの交換チェック

    //バレンタインイベント
    public int choco; //バレンタインイベントのハートチョコ数
    public int chocoSum; //累計チョコ獲得数
    public int bahamutLv; //バハムートのレベル
    public int bahamutSizeLv; //バハムートサイズのレベル
    public int bahamutSpeedLv; //バハムートスピードのレベル
    public int fastFairyLv; //いきなりフェアリーのレベル
    public int fairyFashionChocoLv; //フェアリーファッション・チョコのレベル
    public int fairyFashionIndex;   //フェアリーファッションインデックス
    
    public bool openedBahamut;      //召喚獣　とろけるチョコバハムート
    public bool openedFastFairy;    //いきなりフェアリー
    public bool openedTargetRock;   //ターゲットロック
    public bool openedfairyFashionChoco; //フェアリーファッション・チョコレートワンピース
    public bool openedHeartChoco;   //チョコの心の解放チェック
    public bool openedOverkillSkip;  //オーバーキルスキップの解放チェック

    //レガシーチェック ver1.30以前のプレイヤー
    public bool isLegacy;
    public bool ifCheckLegacy;

    //fireArrowパラメータ
    public int  fireArrowLv;          //基礎レベル　ダメージbase　1.1 ^ Lv 　
    public int  fireArrowCriLv;       //クリティカル発生率レベル　 発生確率 4f+level 最大レベル20f
    public int  fireArrowCriDamageLv; //クリティカルダメージレベル ダメージ base + ( 1.00f + ( 10 * level))

    //Enemy Lv
    public int enemyLvMax; //出現するモンスターのMAXレベル　→　Maxレベルを倒すとMaxレベルアップ
    public int enemyLvMaxHighScore; //最大討伐敵レベル
    public int skipHighScore; //オーバーキル最大レベル
    public int skipHighScore2; //オーバーキル最大レベル スキップ2
    public int skipHighScore3; //オーバーキル最大レベル スキップ3
    public int enemyLvMin; //出現するモンスターのMixレベル　→　モンスター封印でMixレベルアップ
    public int sealLv;     //Lv × 10のMinレベル以降のモンスターが出なくなる
    //Enemy Lv HardMode
    public int enemyLvMaxHighScoreHard;
    public int skipHighScoreHard;
    public int skipHighScore2Hard;
    public int skipHighScore3Hard;

    //召喚獣のパラメータ
    public List<bool>  openedSummon = new List<bool>(); //召喚獣解放チェック
    public List<int>   summonedLv =   new List<int>();  //召喚獣のレベル
    public List<float> summonedHeart = new List<float>();  //幻獣の心のレベル

    //フェアリーコール
    public int fairyLv;
    public bool isLoadingFairy;
    public DateTime endTimeLoadingFairy;

    //ブースト
    public int boostNum;        //ブーストNo 1:攻撃力、2:コイン、3:クリティカル確率
    public bool isBoost;
    public bool[] isBoostByNum = new bool[3]; //ブーストNoごとのブースト有無　0:攻撃力、1:コイン、2:クリティカル確率
    public DateTime endTimeBoost;
    public DateTime[] endTimeBoostByNum = new DateTime[3]; //ブーストNoごとのブースト終了時間　　0:攻撃力、1:コイン、2:クリティカル確率
    public bool isFirstBoostOpened;

    //アタックバフ
    public int attackBuffLv;

    //幻獣の祝福
    public int blessLv;

    //ジュエルのレベル
    public List<int> jewelLv = new List<int>();  //魔石のレベル
    public readonly int[] jewelMaxLv = new int[] { 999999, 50, 999, 25, 30, 1, 99999, 35, 25, 35, 
                                                   99999, 9999, 30, 10, 2, 10, 10 };
    //転生
    public int prestigeCount;
    public bool isActiveHeartPanel;
    public bool isFinishedHeartAd;
    public bool isFinishedReviewRequest;

    //ハードモード
    public bool ifUnlockedHardMode;
    public bool ifShownHardInfoPanel;
    public bool isHardMode;


    //アチーブテキストの段階
    public int achieveFhase;
    public Vector2[] savedScrollPositions; // スクロール位置を保存する配列

    //パネル系  EasySave3に保存はせず、各パネルから呼び出される。if系はBattleSceneManagerで呼び出される
    public int isActiveBuffPanel;  //Buffパネルをどこを開いているか 1:Magic、2:Summon、3:Jewel、4:Boost
    public int isActiveBonusPanel; //1:fairyPanel、2:JewelPanel、3:DailyBonusPanel、4:MemoryPanel、5:SettingPanel、6:EventPanel、7:PrestigePanel
    public bool isBossJewel; 　　  //ボスを倒した後のGetJewelPanel
    public bool ifActiveHelpPanelSummon; //幻獣ヘルプパネルが開いているかどうか
    public int  isActiveHelpPanelSummon;  //幻獣ヘルプパネルの幻獣No
    public bool ifActiveHelpInfoPanel;    //ヘルプインフォパネルを開いているかどうか
    public int  isActiveHelpInfoPanel;    //ヘルプインフォパネルのIndex 0:jewel、1:crystal

    public bool ifActiveHardInfoPanel;    //ハードモード情報パネルを開いているかどうか
    public bool ifActiveHardModePanel;    //ハードモード突入パネルを開いているかどうか

    public bool isFinishedDailyBonusLot; //デイリーボーナスパネルの1回目のロット完
    public int  dailyBonusLot;           //デイリーボーナスパネルで獲得された魔石のナンバー
    public bool isFinishedDailyBonusAd;  //デイリーボーナスパネルの広告視聴完

    public bool isFinishedFairyAd; //フェアリーパネルの広告視聴済
    public double fairyBonus;      //フェアリーパネルの広告視聴済の場合のキャスト
    public double offlineBonus;    //フェアリーパネルの広告視聴済の場合のキャスト
    public int eventBonus;         //フェアリーパネルの広告視聴済の場合のキャスト
    public bool isGetJewel;        //フェアリーパネルの広告視聴済の場合のキャスト

    public bool isPrestigeJewel;   //転生パネルのGetJewelPanel
    public bool isBoxJewel;   //ブーストパネルのGetJewelPanel
    public bool isFinishedPrestigeJewelAd;  //転生パネルのGetJewelPanel獲得済
    public int  isUnitUpNum = 1;   //UnitUpBtn 1倍 or 10倍 or 100倍

    //言語設定
    public bool languageJpn; //日本語かどうか

    //FirebaseユーザーID
    public string userId;

    //機能解放
    public int hyperBoostLv;
    public bool isHyperBoost;
    public int targetRockLv;
    public int overkillSkipLv;
    public bool isOffOverKillSkip; //オーバーキルスキップのオンオフ　デフォルトのfalseはオン
    public int jewelStackLv;
    public int jewelStackCount; //ジュエルスタックカウント
    public int connectTimeLv;
    public int helpBahamutLv;
    public int whimBoosterLv;
    public int[] whimBoosterIndices = new int[3];
    public int fairyFashionPareoLv;

    //wait変数 (WaitForSecondsの秒数指定用　メモリー節約のため変数化
    public WaitForSeconds wait04 = new WaitForSeconds(0.04f);
    public WaitForSeconds wait1  = new WaitForSeconds(0.1f);
    public WaitForSeconds wait2  = new WaitForSeconds(0.2f);
    public WaitForSeconds wait3  = new WaitForSeconds(0.3f);
    public WaitForSeconds wait5  = new WaitForSeconds(0.5f);
    public WaitForSeconds wait10 = new WaitForSeconds(1.0f);
    public WaitForSeconds wait20 = new WaitForSeconds(2.0f);
    public WaitForSeconds wait30 = new WaitForSeconds(3.0f);

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する

        SetLanguage();
        LoadData();
    }

    private void Start()
    {
        gameManager = GameManager.Instance;
        paramCalculator = ParamCalculator.Instance;

        SetScrollInitial();
    }

    private void SetLanguage()
    {
        languageJpn = Application.systemLanguage == SystemLanguage.Japanese;
    }

    public void LoadData()
    {
        bgmOn = ES3.Load<bool>("bgmOn", defaultValue: true);
        seOn =  ES3.Load<bool>("seOn",  defaultValue: true);
        vibOn = ES3.Load<bool>("vibOn", defaultValue: true);
        bgmVolume = ES3.Load<float>("bgmVolume", defaultValue: 0.4f);
        seVolume  = ES3.Load<float>("seVolume",  defaultValue: 0.8f);
        isActiveBuffPanel = 0;
        enemyLvMaxHighScore = LoadEnemyLvMaxHighScore();
        enemyLvMaxHighScoreHard = LoadEnemyLvMaxHighScoreHard();
        coinHighScore = LoadCoinHighScore();
        skipHighScore = LoadSkipHighScore();
        skipHighScore2 = LoadSkipHighScore2();
        skipHighScore3 = LoadSkipHighScore3();
        skipHighScoreHard = LoadSkipHighScoreHard();
        skipHighScore2Hard = LoadSkipHighScore2Hard();
        skipHighScore3Hard = LoadSkipHighScore3Hard();

        // openedSummonの初期化処理
        if (!ES3.KeyExists("openedSummon"))
        {
            SetSummonedInitial();
        }
        else
        {
            openedSummon = ES3.Load<List<bool>>("openedSummon", defaultValue: new List<bool>());
        }

        // SummonedHeartの初期化処理
        if (!ES3.KeyExists("summonedHeart"))
        {
            SetSummonedHeartInitial();
        }
        else
        {
            summonedHeart = ES3.Load<List<float>>("summonedHeart", defaultValue: new List<float>());
        }

        //Jewelの初期化処理
        if (!ES3.KeyExists("jewelLv"))
        {
            SetJewelInitial();
        }
        else
        {
            jewelLv = ES3.Load<List<int>>("jewelLv", defaultValue: new List<int>());

            int jewelLvCountVer150 = 17; // 既存の13個に新たに4つ追加

            // jewelLvリストが期待する要素数より少ない場合、不足分を追加
            while (jewelLv.Count < jewelLvCountVer150)
            {
                jewelLv.Add(0); // 新しい要素を追加（ここでは初期値を0としています）
            }
            // 更新されたリストを保存
            ES3.Save("jewelLv", jewelLv);
        }

        // 保有チョコをクリスタルに変換。100個につき1個、最大10個
        if (LoadIfExchangedChocoToCrystal()==false)
        {
            SaveIfExchangedChocoToCrystal(true);
            int choco = LoadChocoSum();
            int exCrystal = choco / 100;
            if (exCrystal > 10) exCrystal = 10;
            SaveAddCrystal(exCrystal);
        }
        else
        {
            //何もしない
        }
    }

    public void SaveSetting()
    {
        ES3.Save("bgmOn", bgmOn);
        ES3.Save("seOn", seOn);
        ES3.Save("vibOn", vibOn);
        ES3.Save("bgmVolume", bgmVolume);
        ES3.Save("seVolume", seVolume);
    }

    //レガシーチェック//////////////////////////////////////////////////////////////////////////////////////////////////////

    //ver1.30  1/20リリース版以前のプレイヤーかどうか

    public void SaveIsLegacy(bool boolian) { isLegacy = boolian; ES3.Save("isLegacy", isLegacy); }
    public bool LoadIsLegacy() { isLegacy = ES3.Load<bool>("isLegacy", defaultValue: false); return isLegacy; }
    public void SaveIfCheckLegacy(bool boolian) { ifCheckLegacy = boolian; ES3.Save("ifCheckLegacy", ifCheckLegacy); }
    public bool LoadIfCheckLegacy() { ifCheckLegacy = ES3.Load<bool>("ifCheckLegacy", defaultValue: false); return ifCheckLegacy; }


    //ファイヤーアロー関連　基本レベル、クリティカル率レベル、クリティカル倍率レベル////////////////////////////////////////

    public void SaveFireArrowLv(int Lv) 
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        fireArrowLv = Lv;
        ES3.Save("fireArrowLv", fireArrowLv);
        paramCalculator.UpdateParam();
    }

    public int  LoadFireArrowLv() { fireArrowLv = ES3.Load<int>("fireArrowLv", defaultValue: 1); return fireArrowLv; }

    public void SaveFireArrowCriLv(int lv)
    {
        fireArrowCriLv = lv;
        ES3.Save("fireArrowCriLv", fireArrowCriLv);
        paramCalculator.UpdateParam();
    }

    public int LoadFireArrowCriLv() { fireArrowCriLv = ES3.Load<int>("fireArrowCriLv", defaultValue: 0); return fireArrowCriLv; }

    public void SaveFireArrowCriDamageLv(int lv)
    {
        fireArrowCriDamageLv = lv;
        ES3.Save("fireArrowCriDamageLv", fireArrowCriDamageLv);
        paramCalculator.UpdateParam();
    }

    public int LoadFireArrowCriDamageLv() { fireArrowCriDamageLv = ES3.Load<int>("fireArrowCriDamageLv", defaultValue: 0); return fireArrowCriDamageLv; }


    //エネミーレベル//////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveEnemyLvMax(int level){ enemyLvMax = level; ES3.Save("enemyLvMax", enemyLvMax); }

    public void UpdateEnemyLvMaxHighScore(int level)
    {
        if(LoadIsHardMode())
        {
            if (level > enemyLvMaxHighScoreHard)
            {
                enemyLvMaxHighScoreHard = level;
                ES3.Save("enemyLvMaxHighScoreHard", enemyLvMaxHighScoreHard);
            }
        }
        else
        {
            if (level > enemyLvMaxHighScore)
            {
                enemyLvMaxHighScore = level;
                ES3.Save("enemyLvMaxHighScore", enemyLvMaxHighScore);
            }
        }
    }

    public void UpdateSkipHighScore(int level)
    {
        if (LoadIsHardMode())
        {
            if (level > skipHighScoreHard)
            {
                skipHighScoreHard = level;
                ES3.Save("skipHighScoreHard", skipHighScoreHard);
            }
        }
        else
        {
            if (level > skipHighScore)
            {
                skipHighScore = level;
                ES3.Save("skipHighScore", skipHighScore);
            }
        }
    }

    public void UpdateSkipHighScore2(int level)
    {
        if (LoadIsHardMode())
        {
            if (level > skipHighScore2Hard)
            {
                skipHighScore2Hard = level;
                ES3.Save("skipHighScore2Hard", skipHighScore2Hard);
            }
        }
        else
        {
            if (level > skipHighScore2)
            {
                skipHighScore2 = level;
                ES3.Save("skipHighScore2", skipHighScore2);
            }
        }
    }

    public void UpdateSkipHighScore3(int level)
    {
        if (LoadIsHardMode())
        {
            if (level > skipHighScore3Hard)
            {
                skipHighScore3Hard = level;
                ES3.Save("skipHighScore3Hard", skipHighScore3Hard);
            }
        }
        else
        {
            if (level > skipHighScore3)
            {
                skipHighScore3 = level;
                ES3.Save("skipHighScore3", skipHighScore3);
            }
        }
    }

    public void SaveSealLv(int lv)
    {
        sealLv = lv;
        ES3.Save("sealLv", sealLv);
        if (lv == 0) SaveEnemyLvMin(1);
        else SaveEnemyLvMin(sealLv * 10);
    }

    private void SaveEnemyLvMin(int level) { enemyLvMin = level; ES3.Save("enemyLvMin", enemyLvMin); }


    public int LoadEnemyLvMax() { enemyLvMax = ES3.Load<int>("enemyLvMax", defaultValue: 1); return enemyLvMax; }

    public int LoadEnemyLvMaxHighScore() { enemyLvMaxHighScore = ES3.Load<int>("enemyLvMaxHighScore", defaultValue: 1); return enemyLvMaxHighScore; }
    public int LoadSkipHighScore() { skipHighScore = ES3.Load<int>("skipHighScore", defaultValue: 0); return skipHighScore; }
    public int LoadSkipHighScore2() { skipHighScore2 = ES3.Load<int>("skipHighScore2", defaultValue: 0); return skipHighScore2; }
    public int LoadSkipHighScore3() { skipHighScore3 = ES3.Load<int>("skipHighScore3", defaultValue: 0); return skipHighScore3; }

    public int LoadEnemyLvMaxHighScoreHard() { enemyLvMaxHighScoreHard = ES3.Load<int>("enemyLvMaxHighScoreHard", defaultValue: 1); return enemyLvMaxHighScoreHard; }
    public int LoadSkipHighScoreHard() { skipHighScoreHard = ES3.Load<int>("skipHighScoreHard", defaultValue: 0); return skipHighScoreHard; }
    public int LoadSkipHighScore2Hard() { skipHighScore2Hard = ES3.Load<int>("skipHighScore2Hard", defaultValue: 0); return skipHighScore2Hard; }
    public int LoadSkipHighScore3Hard() { skipHighScore3Hard = ES3.Load<int>("skipHighScore3Hard", defaultValue: 0); return skipHighScore3Hard; }



    public int LoadSealLv() { sealLv = ES3.Load<int>("sealLv", defaultValue: 0); return sealLv; }

    public int LoadEnemyLvMin() { enemyLvMin = ES3.Load<int>("enemyLvMin", defaultValue: 1); return enemyLvMin; }


    //コイン///////////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveAddCoin(double addCoinValue)
    {
        coin += addCoinValue;
        ES3.Save("coin", coin);

        if(coin > coinHighScore)
        {
            coinHighScore = coin;
            ES3.Save("coinHighScore", coinHighScore);
        }
    }

    public double LoadCoin() { coin = ES3.Load<double>("coin", defaultValue: 0.0f); return coin; }

    public double LoadCoinHighScore() { coinHighScore = ES3.Load<double>("coinHighScore", defaultValue: 0.0f); return coinHighScore; }

    public void ResetCoin() { coin = 0; ES3.Save("coin", coin); }

    //クリスタル////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveAddCrystal(int addCrystalValue)
    {
        crystal = LoadCrystal();
        crystal += addCrystalValue;
        ES3.Save("crystal", crystal);

        if (addCrystalValue > 0)
        {
            crystalSum = LoadCrystalSum();
            crystalSum += addCrystalValue;
            ES3.Save("crystalSum", crystalSum);
        }
    }

    public int LoadCrystal() { crystal = ES3.Load<int>("crystal", defaultValue: 0); return crystal; }
    public int LoadCrystalSum() { crystalSum = ES3.Load<int>("crystalSum", defaultValue: 0); return crystalSum; }

    public void SaveIfExchangedChocoToCrystal(bool boolian) { ifExchangedChocoToCrystal = boolian; ES3.Save("ifExchangedChocoToCrystal", ifExchangedChocoToCrystal); }
    private bool LoadIfExchangedChocoToCrystal() { ifExchangedChocoToCrystal = ES3.Load<bool>("ifExchangedChocoToCrystal", defaultValue: false); return ifExchangedChocoToCrystal; }



    //最大ダメージ/////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveDamageHighScore(double damage) { damageHighScore = damage; ES3.Save("damageHighScore", damageHighScore); }

    public double LoadDamageHighScore() { damageHighScore = ES3.Load<double>("damageHighScore", defaultValue: 0.0f); return damageHighScore; }


    //召喚獣////////////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SetSummonedInitial()
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        openedSummon = new List<bool>(); //初期化
        summonedLv = new List<int>();  　//初期化

        for (int i = 0; i < 11; i++) // 0から10までの11つの要素を設定
        {
            openedSummon.Add(false);
            summonedLv.Add(0);
            ES3.Save("openedSummon",  openedSummon);
            ES3.Save("summonedLevel", summonedLv);
        }
    }

    public void SetSummonedHeartInitial()
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        summonedHeart = new List<float>(); //初期化

        for (int i = 0; i < 11; i++) // 0から10までの11つの要素を設定
        {
            summonedHeart.Add(0);
            ES3.Save("summonedHeart", summonedHeart);
        }
    }


    public void SaveSummonedLevel(int summonNo, int level)
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        if (level == 1) openedSummon[summonNo] = true;

        summonedLv[summonNo] = level;

        ES3.Save("openedSummon",  openedSummon);
        ES3.Save("summonedLevel", summonedLv);
        paramCalculator.UpdateParam();
    }

    public void AddSummonedHeart(int summonNo, float qty)
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        float addQty = qty / 100f;
        summonedHeart[summonNo] = LoadSummonedHeart(summonNo);

        if (summonedHeart[summonNo] < 999.99f) //幻獣の心上限999.99 (表示*100=99999)を越えていなければ足す
        {
            summonedHeart[summonNo] += addQty;
        }

        ES3.Save("summonedHeart", summonedHeart);
        paramCalculator.UpdateParam();
    }


    public void SaveOpendSummon(int summonNo, bool boolian) //デバッグ用
    {
        openedSummon[summonNo] = boolian;
        ES3.Save("openedSummon", openedSummon);
    }


    public List<bool> LoadOpenedSummon() 
    {
        openedSummon = ES3.Load<List<bool>>("openedSummon", defaultValue: new List<bool>());
        return openedSummon;
    }

    public bool LoadIfOpenedSummon(int summonNo)
    {
        openedSummon = ES3.Load<List<bool>>("openedSummon", defaultValue: new List<bool>());
        return openedSummon[summonNo];
    }

    public int LoadSummonedLevel(int summonNo)  
    {
        summonedLv = ES3.Load<List<int>>("summonedLevel", defaultValue: new List<int>());
        return summonedLv[summonNo];
    }

    public float LoadSummonedHeart(int summonNo)
    {
        summonedHeart = ES3.Load<List<float>>("summonedHeart", defaultValue: new List<float>());
        return summonedHeart[summonNo];
    }


    //フェアリーコール///////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveFairyCallLv(int Lv)
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        fairyLv = Lv;
        ES3.Save("fairyLv", fairyLv);
        paramCalculator.UpdateParam();
    }

    public int LoadFairyCallLv() { fairyLv = ES3.Load<int>("fairyLv", defaultValue: 0); return fairyLv; }

    public void SaveIsLoadingFairy(bool boolian) { isLoadingFairy = boolian; ES3.Save("isLoadingFairy", isLoadingFairy); }
    public bool LoadIsLoadingFairy() { isLoadingFairy = ES3.Load<bool>("isLoadingFairy", defaultValue:false); return isLoadingFairy; }

    public void SaveEndTimeLoadingFairy(DateTime endTime) { endTimeLoadingFairy = endTime; ES3.Save("endTimeLoadingFairy", endTimeLoadingFairy); }

    public DateTime LoadEndTimeLoadingFairy() { endTimeLoadingFairy = ES3.Load<DateTime>("endTimeLoadingFairy", defaultValue: DateTime.UtcNow); return endTimeLoadingFairy; }

    //ブースト///////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveBoostNum(int num)
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        boostNum = num;
        ES3.Save("boostNum", boostNum);
        paramCalculator.UpdateParam();
    }
    public int LoadBoostNum() { boostNum = ES3.Load<int>("boostNum", defaultValue: 0); return boostNum; }

    public void SaveIsBoost(bool boolian) { isBoost = boolian; ES3.Save("isBoost", isBoost); }
    public void SaveIsBoostByNum(int num, bool boolian) { isBoostByNum[num] = boolian; ES3.Save("isBoostByNum", isBoostByNum); }
    public bool LoadIsBoost() { isBoost = ES3.Load<bool>("isBoost", defaultValue: false); return isBoost; }
    public bool[] LoadIsBoostByNum() { isBoostByNum = ES3.Load<bool[]>("isBoostByNum", defaultValue: new bool[3]); return isBoostByNum; }
    public bool LoadIsBoostSomeNum(int i) { isBoostByNum = ES3.Load<bool[]>("isBoostByNum", defaultValue: new bool[3]); return isBoostByNum[i]; }

    public void SaveEndTimeBoost(DateTime endTime) { endTimeBoost = endTime; ES3.Save("endTimeBoost", endTimeBoost); }
    public void SaveEndTimeBoostByNum(int num,DateTime endTime) { endTimeBoostByNum[num] = endTime; ES3.Save("endTimeBoostByNum", endTimeBoostByNum); }

    public DateTime LoadEndTimeBoost() { endTimeBoost = ES3.Load<DateTime>("endTimeBoost", defaultValue: DateTime.UtcNow); return endTimeBoost; }
    public DateTime[] LoadEndTimeBoostByNum() { endTimeBoostByNum = ES3.Load<DateTime[]>("endTimeBoostByNum", defaultValue: new DateTime[3]); return endTimeBoostByNum; }
    public DateTime LoadEndTimeBoostSomeNum(int i) { endTimeBoostByNum = ES3.Load<DateTime[]>("endTimeBoostByNum", defaultValue: new DateTime[3]); return endTimeBoostByNum[i]; }

    public void ResetBoost()
    {
        SaveBoostNum(0);
        SaveIsBoost(false);
        isBoostByNum = new bool[3];
        ES3.Save("isBoostByNum", isBoostByNum);
        SaveEndTimeBoost(DateTime.UtcNow);
        endTimeBoostByNum = new DateTime[3];
        ES3.Save("endTimeBoostByNum", endTimeBoostByNum);
    }

    //アタックバフ///////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveAttackBuffLv(int Lv)
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        attackBuffLv = Lv;
        ES3.Save("attackBuffLv", attackBuffLv);
        paramCalculator.UpdateParam();
    }

    public int LoadAttackBuffLv() { attackBuffLv = ES3.Load<int>("attackBuffLv", defaultValue: 0); return attackBuffLv; }


    //幻獣の祝福///////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveBlessLv(int Lv)
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        blessLv = Lv;
        ES3.Save("blessLv", blessLv);
        paramCalculator.UpdateParam();
    }

    public int LoadBlessLv() { blessLv = ES3.Load<int>("blessLv", defaultValue: 0); return blessLv; }

    //レベルアップ//////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveMagicLv(int index, int lv)
    {
        switch(index)
        {
            case 0: SaveFireArrowLv(lv); break;
            case 1: SaveSealLv(lv); break;
            case 2: SaveFireArrowCriLv(lv); break;
            case 3: SaveFireArrowCriDamageLv(lv); break;
            case 4: SaveFairyCallLv(lv); break;
            case 5: SaveAttackBuffLv(lv); break;
            case 6: SaveBlessLv(lv); break;
        }
    }

    //魔石///////////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SetJewelInitial()
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        //for (int i = 0; i < 13; i++) // 0から12までの13個の要素を設定
        for (int i = 0; i < 17; i++) // 0から16までの17個の要素を設定 ver1.50で4つの魔石追加
        {
            jewelLv.Add(0);
            ES3.Save("jewelLv", jewelLv);
        }
    }

    public void SaveJewelLevel(int No, int lv)
    {
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        jewelLv[No] = lv;

        ES3.Save("jewelLv", jewelLv);
        paramCalculator.UpdateParam();
    }

    public int LoadJewelLevel(int No)
    {
        jewelLv = ES3.Load<List<int>>("jewelLv", defaultValue: new List<int>());
        return jewelLv[No];
    }

    public List<int> LoadJewelLevelList()
    {
        jewelLv = ES3.Load<List<int>>("jewelLv", defaultValue: new List<int>());
        return jewelLv;
    }

    public int FetchJewelLevelTotal()
    {
        jewelLv = LoadJewelLevelList();
        return jewelLv.Sum();
    }


    //転生(プレステージ)/////////////////////////////////////////////////////////////////////////////////////////////

    public void SavePrestigeCountUp()
    {
        prestigeCount = LoadPrestigeCount();
        prestigeCount++;
        ES3.Save("prestigeCount", prestigeCount);
    }

    public void SaveIsActiveHeartPanel(bool boolean)
    {
        isActiveHeartPanel = boolean;
        ES3.Save("isActiveHeartPanel", isActiveHeartPanel);
    }

    public void SaveIsFinishedHeartAd(bool boolean)
    {
        isFinishedHeartAd = boolean;
        ES3.Save("isFinishedHeartAd", isFinishedHeartAd);
    }

    public bool LoadIsActiveHeartPanel() { isActiveHeartPanel = ES3.Load<bool>("isActiveHeartPanel", defaultValue:false); return isActiveHeartPanel; }
    public bool LoadIsFinishedHeartAd() { isFinishedHeartAd = ES3.Load<bool>("isFinishedHeartAd", defaultValue: false); return isFinishedHeartAd; }


    public int LoadPrestigeCount() { prestigeCount = ES3.Load<int>("prestigeCount", defaultValue: 0); return prestigeCount; }

    public void ExecutePrestige()
    {
        gameManager.CloseBattleScene();
        SavePrestigeCountUp();
        ResetCoin();
        SaveFireArrowLv(1);
        SaveFireArrowCriLv(0);
        SaveFireArrowCriDamageLv(0);
        SaveEnemyLvMax(1);
        SaveSealLv(0);
        SetSummonedInitial();
        SaveFairyCallLv(0);
        SaveIsLoadingFairy(false);
        SaveEndTimeLoadingFairy(DateTime.UtcNow);
        SaveAttackBuffLv(0);
        SaveBlessLv(0);
        ResetBoost();
        SetScrollInitial();
        isActiveBuffPanel = 0;
        isActiveBonusPanel = 0;
        isBossJewel = false;
        isPrestigeJewel = false;
        isBoxJewel = false;
        isFinishedPrestigeJewelAd = false;
        SaveHasClaimedOfflineBonus(false);
        SaveIsActiveHeartPanel(false);
        SaveIsFinishedHeartAd(false);
        ResetHardModeBoostMenu();
        StartCoroutine(GoToGameReset());
    }

    private IEnumerator GoToGameReset()
    {
        yield return wait2;
        gameManager.GameReset();
    }

    public void SaveIsFinishedReviewRequest(bool boolean)
    {
        isFinishedReviewRequest = boolean;
        ES3.Save("isFinishedReviewRequest", isFinishedReviewRequest);
    }

    public bool LoadIsFinishedReviewRequest() { isFinishedReviewRequest = ES3.Load<bool>("isFinishedReviewRequest", defaultValue: false); return isFinishedReviewRequest; }


    //ハードモード///////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveIfUnlockedHardMode(bool boolian) { ifUnlockedHardMode = boolian; ES3.Save("ifUnlockedHardMode", ifUnlockedHardMode); }
    public bool LoadIfUnlockedHardMode() { ifUnlockedHardMode = ES3.Load<bool>("ifUnlockedHardMode", defaultValue: false); return ifUnlockedHardMode; }
    public void SaveIfShownHardInfoPanel(bool boolian) { ifShownHardInfoPanel = boolian; ES3.Save("ifShownHardInfoPanel", ifShownHardInfoPanel); }
    public bool LoadIfShownHardInfoPanel() { ifShownHardInfoPanel = ES3.Load<bool>("ifShownHardInfoPanel", defaultValue: false); return ifShownHardInfoPanel; }
    public void SaveIsHardMode(bool boolian) { isHardMode = boolian; ES3.Save("isHardMode", isHardMode); }
    public bool LoadIsHardMode() { isHardMode = ES3.Load<bool>("isHardMode", defaultValue: false); return isHardMode; }


    //アチーブメント/////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveAchievePhase(int index) { achieveFhase = index; ES3.Save("achieveFhase", achieveFhase); }

    public int LoadAchievePhase() { achieveFhase = ES3.Load<int>("achieveFhase", defaultValue: 0); return achieveFhase; }


    //スクロールビュー///////////////////////////////////////////////////////////////////////////////////////////////////

    public void SetScrollInitial()
    {
        savedScrollPositions = new Vector2[4]; // スクロール位置を保存する配列

        // 初期値を一番上（new Vector2(0, 1)）に設定
        for (int i = 0; i < savedScrollPositions.Length; i++)
        {
            savedScrollPositions[i] = new Vector2(0, 1);
        }        
    }

    public void SaveScrollPosition(int index, Vector2 position)
    {
        if (index >= 0 && index < savedScrollPositions.Length)
        {
            savedScrollPositions[index] = position;
        }
    }

    public Vector2 LoadScrollPosition(int index)
    {
        if (index >= 0 && index < savedScrollPositions.Length)
        {
            return savedScrollPositions[index];
        }
        return new Vector2(0, 1); // デフォルト値を一番上に設定
    }

    //タイムマネージャー関係//////////////////////////////////////////////////////////////////////////////////////////////

    public DateTime lastDateTime;         //ゲーム終了時に保存した現在の時間
    public DateTime lastGetDailyBonusDay; //最後にデイリーボーナスを獲得した時間
    public bool hasClaimedOfflineBonus;
    public int consecutiveLoginDays; // 連続ログイン日数
    public DateTime lastLoginDate; // 最後にログインした日

    public DateTime lastGoHardModeDay; //最後にHardModeに突入した時間


    public void SaveLastDateTime() //アプリ終了時の時間を保存
    {
        lastDateTime = DateTime.UtcNow;
        ES3.Save("lastDateTime", lastDateTime);
    }

    public DateTime LoadLastDateTime() { lastDateTime = ES3.Load<DateTime>("lastDateTime", defaultValue: DateTime.UtcNow); return lastDateTime; }


    public void SaveHasClaimedOfflineBonus(bool hasClaimed)
    {
        hasClaimedOfflineBonus = hasClaimed;
        ES3.Save("hasClaimedOfflineBonus", hasClaimedOfflineBonus);
    }

    public bool LoadHasClaimedOfflineBonus()
    {
        hasClaimedOfflineBonus = ES3.Load<bool>("hasClaimedOfflineBonus", defaultValue: false);
        return hasClaimedOfflineBonus;
    }

    public void SavelastGetDailyBonusDay() //最後にデイリーボーナスを獲得した時間を保存
    {
        lastGetDailyBonusDay = DateTime.UtcNow;
        ES3.Save("lastGetDailyBonusDay", lastGetDailyBonusDay);
    }
    public DateTime LoadlastGetDailyBonusDay() { lastGetDailyBonusDay = ES3.Load<DateTime>("lastGetDailyBonusDay", defaultValue: new DateTime(2023,12,1)); return lastGetDailyBonusDay; }

    public void SaveLastGoHardModeDay() //最後にHardModeに突入した時間を保存
    {
        lastGoHardModeDay = DateTime.UtcNow;
        ES3.Save("lastGoHardModeDay", lastGoHardModeDay);
    }
    public DateTime LoadLastGoHardModeDay() { lastGoHardModeDay = ES3.Load<DateTime>("lastGoHardModeDay", defaultValue: new DateTime(2023, 12, 1)); return lastGoHardModeDay; }


    //連続ログインボーナス関係
    public void SaveConsecutiveLoginDays(int days)
    {
        consecutiveLoginDays = days;
        ES3.Save("consecutiveLoginDays", consecutiveLoginDays);
    }

    public int LoadConsecutiveLoginDays() { consecutiveLoginDays = ES3.Load<int>("consecutiveLoginDays", defaultValue: 0); return consecutiveLoginDays; }

    public void SaveLastLoginDate(DateTime date)
    {
        lastLoginDate = date;
        ES3.Save("lastLoginDate", lastLoginDate);
    }

    public DateTime LoadLastLoginDate() 
    {
        lastLoginDate = ES3.Load<DateTime>("lastLoginDate", defaultValue: DateTime.UtcNow.AddDays(-1)); // デフォルト値は昨日
        return lastLoginDate;
    }

    //広告関係/////////////////////////////////////////////////////////////////////////////////////////////////////////

    public int  adCount; //インタースティシャルのカウント
    public bool isFinishedInterstitial;
    public bool isErrorReword;
    public bool isFinishedReword;

    /*
    public void SaveAdCount()
    {
        adCount = ES3.Load<int>("adCount", defaultValue: 0);
        adCount++;
        ES3.Save("adCount", adCount);
    }

    public void ResetAdCount()
    {
        adCount = 0;
        ES3.Save("adCount", adCount);
    }
    */

    //Firebase/////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveUserID(string id) { userId = id; ES3.Save("userId", userId); }
    public string LoadUserID() { userId = ES3.Load<string>("userId", defaultValue: string.Empty); return userId; }


    //機能解放/////////////////////////////////////////////////////////////////////////////////////////////////////

    public void SaveHyperBoostLv(int lv) { hyperBoostLv = lv; ES3.Save("hyperBoostLv", hyperBoostLv); }
    public int LoadHyperBoostLv() { hyperBoostLv = ES3.Load<int>("hyperBoostLv", defaultValue: 0); return hyperBoostLv; }

    public void SaveIfHyperBoost(bool boolian) { isHyperBoost = boolian; ES3.Save("isHyperBoost", isHyperBoost); }
    public bool LoadIfHyperBoost() { isHyperBoost = ES3.Load<bool>("isHyperBoost", defaultValue: false); return isHyperBoost; }


    public void SaveTargetRockLv(int lv) { targetRockLv = lv; ES3.Save("targetRockLv", targetRockLv); }
    public int LoadTargetRockLv() { targetRockLv = ES3.Load<int>("targetRockLv", defaultValue: 0); return targetRockLv; }

    public void SaveOverkillSkipLv(int lv) { overkillSkipLv = lv; ES3.Save("overkillSkipLv", overkillSkipLv); }
    public int LoadOverkillSkipLv() { overkillSkipLv = ES3.Load<int>("overkillSkipLv", defaultValue: 0); return overkillSkipLv; }

    public void SaveIsOffOverKillSkip(bool boolian) { isOffOverKillSkip = boolian; ES3.Save("isOffOverKillSkip", isOffOverKillSkip); }
    public bool LoadIsOffOverKillSkip() { isOffOverKillSkip = ES3.Load<bool>("isOffOverKillSkip", defaultValue: false); return isOffOverKillSkip; }

    public void SaveJewelStackLv(int lv) { jewelStackLv = lv; ES3.Save("jewelStackLv", jewelStackLv); }
    public int LoadJewelStackLv() { jewelStackLv = ES3.Load<int>("jewelStackLv", defaultValue: 0); return jewelStackLv; }
    public void SaveJewelStackCount(int i) { jewelStackCount = i; ES3.Save("jewelStackCount", jewelStackCount); }
    public int LoadJewelStackCount() { jewelStackCount = ES3.Load<int>("jewelStackCount", defaultValue: 0); return jewelStackCount; }

    public void SaveConnectTimeLv(int lv) { connectTimeLv = lv; ES3.Save("connectTimeLv", connectTimeLv); }
    public int LoadConnectTimeLv() { connectTimeLv = ES3.Load<int>("connectTimeLv", defaultValue: 0); return connectTimeLv; }

    public void SaveHelpBahamutLv(int lv) { helpBahamutLv = lv; ES3.Save("helpBahamutLv", helpBahamutLv); }
    public int LoadHelpBahamutLv() { helpBahamutLv = ES3.Load<int>("helpBahamutLv", defaultValue: 0); return helpBahamutLv; }
    public void SaveWhimBoosterLv(int lv) { whimBoosterLv = lv; ES3.Save("whimBoosterLv", whimBoosterLv); }
    public int LoadWhimBoosterLv() { whimBoosterLv = ES3.Load<int>("whimBoosterLv", defaultValue: 0); return whimBoosterLv; }

    public void SaveFairyFashionPareoLv(int lv) { fairyFashionPareoLv = lv; ES3.Save("fairyFashionPareoLv", fairyFashionPareoLv); }
    public int LoadFairyFashionPareoLv() { fairyFashionPareoLv = ES3.Load<int>("fairyFashionPareoLv", defaultValue: 0); return fairyFashionPareoLv; }


    public void SaveWhimBoosterIndices(int lv, int index)
    {
        whimBoosterIndices[lv - 1] = index; // 配列は0から始まるため、level - 1 でアクセス
        ES3.Save("whimBoosterIndices", whimBoosterIndices);
    }

    public int LoadWhimBoosterIndices(int lv)
    {
        whimBoosterIndices = ES3.Load<int[]>("whimBoosterIndices", defaultValue: new int[3]);
        return whimBoosterIndices[lv];
    }

    public void InitiateWhimBoosterIndices()
    {
        SaveWhimBoosterLv(0);
        whimBoosterIndices = new int[3];
        ES3.Save("whimBoosterIndices", whimBoosterIndices);
    }

    private void ResetHardModeBoostMenu()
    {
        InitiateWhimBoosterIndices();
        SaveIsHardMode(false);
        SaveHelpBahamutLv(0);
    }


    //シーズナルイベント　バレンタイン/////////////////////////////////////////////////////////////////////////////

    //シーズナル　チョコ数

    public void SaveAddChoco(int addChocoValue)
    {
        choco = LoadChoco();
        choco += addChocoValue;
        ES3.Save("choco", choco);

        if (addChocoValue > 0)
        {
            chocoSum = LoadChocoSum();
            chocoSum += addChocoValue;
            ES3.Save("chocoSum", chocoSum);
        }
    }

    public int LoadChoco() { choco = ES3.Load<int>("choco", defaultValue: 0); return choco; }
    public int LoadChocoSum() { chocoSum = ES3.Load<int>("chocoSum", defaultValue: 0); return chocoSum; }


    public void SaveIfOpenedBahamut(bool boolian) { openedBahamut = boolian; ES3.Save("openedBahamut", openedBahamut); }
    public bool LoadIfOpenedBahamut() { openedBahamut = ES3.Load<bool>("openedBahamut", defaultValue: false); return openedBahamut; }

    public void SaveBahamutSizeLv(int lv) { bahamutSizeLv = lv; ES3.Save("bahamutSizeLv", bahamutSizeLv); }
    public int LoadBahamutSizeLv() { bahamutSizeLv = ES3.Load<int>("bahamutSizeLv", defaultValue: 0); return bahamutSizeLv; }

    public void SaveBahamutSpeedLv(int lv) { bahamutSpeedLv = lv; ES3.Save("bahamutSpeedLv", bahamutSpeedLv); }
    public int LoadBahamutSpeedLv() { bahamutSpeedLv = ES3.Load<int>("bahamutSpeedLv", defaultValue: 0); return bahamutSpeedLv; }


    public void SaveIfOpenedFastFairy(bool boolian) { openedFastFairy = boolian; ES3.Save("openedFastFairy", openedFastFairy); }
    public bool LoadIfOpenedFastFairy() { openedFastFairy = ES3.Load<bool>("openedFastFairy", defaultValue: false); return openedFastFairy; }

    public void SaveIfOpenedTargetRock(bool boolian) { openedTargetRock = boolian; ES3.Save("openedTargetRock", openedTargetRock); }
    public bool LoadIfOpendTargetRock() { openedTargetRock = ES3.Load<bool>("openedTargetRock", defaultValue: false); return openedTargetRock; }

    public void SaveIfOpenedFairyFashionChoco(bool boolian) { openedfairyFashionChoco = boolian; ES3.Save("openedfairyFashionChoco", openedfairyFashionChoco); }
    public bool LoadIfOpenedfairyFashionChoco() { openedfairyFashionChoco = ES3.Load<bool>("openedfairyFashionChoco", defaultValue: false); return openedfairyFashionChoco; }

    public void SaveFairyFashionIndex(int index) { fairyFashionIndex = index; ES3.Save("fairyFashionIndex", fairyFashionIndex); }
    public int LoadFairyFashionIndex() { fairyFashionIndex = ES3.Load<int>("fairyFashionIndex", defaultValue: 0); return fairyFashionIndex; }

    public void SaveIfOpenedHeartChoco(bool boolian) { openedHeartChoco = boolian; ES3.Save("openedHeartChoco", openedHeartChoco); }
    public bool LoadIfOpenedHeartChoco() { openedHeartChoco = ES3.Load<bool>("openedHeartChoco", defaultValue: false); return openedHeartChoco; }

    public void SaveIfOpenedOverkillSkip(bool boolian) { openedOverkillSkip = boolian; ES3.Save("openedOverkillSkip", openedOverkillSkip); }
    public bool LoadIfOpenedOverkillSkip() { openedOverkillSkip = ES3.Load<bool>("openedOverkillSkip", defaultValue: false); return openedOverkillSkip; }
}