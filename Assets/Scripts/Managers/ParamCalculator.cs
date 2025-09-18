using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParamCalculator : MonoBehaviour
{
    public static ParamCalculator Instance { get; private set; }

    private SaveLoadManager saveLoadManager;

    private double damageHighScore; //最大ダメージ記録

    //ファイヤーアロー fireArrow fa関連
    private int  faLv;                  //SaveLoadManagerから持ってくる
    private double faDamageBase;
    private double faLvCost;

    private int faCriLv;           //SaveLoadManagerから持ってくる
    private const int faCriRateBase = 4;
    private int faCriRate;       //base + Lv (Max 20) 
    private const int faCriRateBaseCost = 20000;
    private double faCriRateCost;

    private int faCriDamageLv;     //SaveLoadManagerから持ってくる
    private const float faCriDamageRateBase = 1f;
    private float faCriDamageRate; //base + Lv * 0.1
    private const int faCriDamageRateBaseCost = 12000;
    private double faCriDamageRateCost;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
    }

    private void Start()
    {
        saveLoadManager = SaveLoadManager.Instance;
        UpdateParam();
    }

    public void UpdateParam()
    {
        damageHighScore = saveLoadManager.LoadDamageHighScore();
        LoadBoost();              //ブーストの読み出し
        LoadJewelSaveData();      //魔石の効果読み出し
        LoadAttackBuffSaveDate(); //ファイヤーアローと召喚獣にかかるベースダメージ倍率
        LoadSummonedData();       //召喚獣のダメージベース
        LoadBlessSaveDate();      //召喚獣総ダメージの数%が次のファイヤーアローベースダメージにかかる
        LoadFireArrowLvSaveDate(); //ファイヤーアローベースダメージ
        LoadFireArrowCriLvSaveDate();
        LoadFireArrowCriDamageLvSaveDate();
        LoadFairyCallSaveDate();
        damageHighScore = saveLoadManager.LoadDamageHighScore();
    }

    //ファイヤーアロー関連///////////////////////////////////////////////////////////////////////////////////////
    public void LoadFireArrowLvSaveDate() //Lvのセーブデータが更新されると呼ばれてParamCulculatorの値を更新する
    {
        faLv = saveLoadManager.LoadFireArrowLv();

        //ファイヤーアローベースダメージの計算
        faDamageBase = (1 * faLv);

        double add1 = faDamageBase * jewelRate[0];    //ガーネットの効果
        double add2 = faDamageBase * attackBuffRate;　//アタックバフの効果
        faDamageBase = faDamageBase + add1 + add2;
        faDamageBase = faDamageBase * boostAttack;    //ブースト覚醒の効果

        // faLvが20以上の場合、10レベルごとに2倍になる係数を計算
        if (faLv >= 20)
        {
            int overLevel = Math.Max(0, faLv - 20); // 20以上から追加の倍率を適用
            double multiplier  = 2 << (overLevel / 10); // 2のべき乗で増加

            faDamageBase = faDamageBase * multiplier;  //レベル20以上は10ごとに倍になる
        }

        faDamageBase = CalculateFireArrowDamageWithBless(faDamageBase); //幻獣の祝福の効果

        //ファイヤーアローコストの計算
        double tempLvCost;
        if (faLv <= 22) tempLvCost = faLv;
        else tempLvCost = 1 * Math.Pow(1.14, faLv); // 1 * 1.14のfaLv乗
        tempLvCost = tempLvCost * (1f - jewelRate[9]); //オパールの効果
        faLvCost = tempLvCost; //下位の桁切り捨て
    }

    public double FetchFireArrowCostForLvUp(int lv)
    {
        double cost;
        if (lv <= 24) cost = lv;
        else cost = 1 * Math.Pow(1.14, lv); // 1 * 1.14のfaLv乗
        cost = cost * (1f - jewelRate[9]); //オパールの効果
        return cost;
    }

    public double CalculateFireArrowDamageWithBless(double damagebase)
    {
        double totalSummonedDamage = 0;
        for (int i = 0; i < summonedDamage.Count; i++)
        {
            if (summonedLv[i] > 0) // レベルが0より大きい場合のみ加算
            {
                totalSummonedDamage += summonedDamage[i];
            }
        }

        if (saveLoadManager.LoadHelpBahamutLv() > 0) //バハムートのダメージを追加
        {
            totalSummonedDamage += summonedMaxDamage;
        }

        /*
        if(saveLoadManager.LoadIfOpenedBahamut()) //バハムートのダメージを追加
        {
            totalSummonedDamage += summonedMaxDamage;
        }
        */

        double additionalDamage = totalSummonedDamage * blessRate;
        double finalFireArrowDamage = damagebase + additionalDamage;

        return finalFireArrowDamage;
    }


    public double FetchFireArrowDamageBase() { return faDamageBase; } //バフパネルから呼ばれる
    public double FetchFireArrowCost() { return faLvCost; }     //バフパネルから呼ばれる

    public void LoadFireArrowCriLvSaveDate() //セーブデータが更新されると呼ばれる
    {
        faCriLv = saveLoadManager.LoadFireArrowCriLv();
        faCriRate = faCriRateBase + ( 1 * faCriLv);   //faCriRateBase = 4
        faCriRate = faCriRate + (int)(jewelRate[8] * 100);  //サファイアの効果
        faCriRate = faCriRate * boostCriticalRate;          //ブースト3の効果
        if (faCriLv == 0) faCriRateCost = faCriRateBaseCost;
        else faCriRateCost = faCriRateBaseCost * Math.Pow(50, faCriLv);   //faCriRateBaseCost = 20000 Max15
    }

    public int FetchFireArrowCriRate() { return faCriRate; } //バフパネルから呼ばれる
    public double FetchFireArrowCriRateCost() { return faCriRateCost; }     //バフパネルから呼ばれる


    public void LoadFireArrowCriDamageLvSaveDate() //セーブデータが更新されると呼ばれる
    {
        faCriDamageLv = saveLoadManager.LoadFireArrowCriDamageLv();
        faCriDamageRate = faCriDamageRateBase + ( 0.1f * faCriDamageLv); //faCriDamageRateBase = 1f
        faCriDamageRate = faCriDamageRate + jewelRate[6];      //ルビーの効果
        if (faCriDamageLv == 0) faCriDamageRateCost = faCriDamageRateBaseCost;
        else faCriDamageRateCost = faCriDamageRateBaseCost * Math.Pow(12, faCriDamageLv); //faCriDamageRateBaseCost = 12000 Max20
    }

    public float FetchFireArrowCriDamageRate() { return faCriDamageRate; } //バフパネルから呼ばれる
    public double FetchFireArrowCriDamageRateCost() { return faCriDamageRateCost; }     //バフパネルから呼ばれる


    public (double damage, bool inCritical) FetchFireArrowDamage() //Enemyがファイヤーアローダメージを受けると呼ばれる
    {
        bool isCritical = UnityEngine.Random.Range(0, 100) < faCriRate;
        double damage = faDamageBase;

        if (isCritical) damage = damage + (damage * faCriDamageRate); // クリティカルダメージ倍率を適用

        if (damage > damageHighScore) //ダメージが最大ダメージであれば更新する
        {
            damageHighScore = damage;
            saveLoadManager.SaveDamageHighScore(damageHighScore);
        }

        return (damage, isCritical);
    }

    //エネミーのHP、コインの処理///////////////////////////////////////////////////////////////////////////////////

    public double CalculateEnemyHP(int lv) //Enemy生成時にEnemyレベルによって最大HPを渡す
    {
        double hp = CalculateEnemyHPBase(lv);

        if (lv % 10 == 0) hp *= 10; //lvが10の倍数だったら10倍する　ボスの処理

        hp = hp * (1f - jewelRate[1]); //アメジストの効果

        return hp;
    }

    public (double hp, double coin) CalculateEnemyHPandCoin(int lv) //Enemy生成時にEnemyレベルによって最大HPとコインを渡す
    {
        double hp = CalculateEnemyHPBase(lv);

        double coin = CalculateEnemyCoin(lv, hp); //ベースhpでコインを計算する

        if (saveLoadManager.LoadIsHardMode()) //ハードモードの場合
        {
            double hardAdjustment = Math.Pow(1.2, lv);
            hp = Math.Ceiling(hp * hardAdjustment);
        }

        if (lv % 10 == 0) hp *= 10; //lvが10の倍数だったら10倍する　ボスの処理

        hp = hp * (1f - jewelRate[1]); //アメジストの効果

        return (hp, coin);
    }


    public double CalculateEnemyHPforSeal(int lv) //MagicPanelのエネミー封印のコスト計算用
    {
        double hp = CalculateEnemyHPBase(lv);
        hp = Math.Ceiling(hp / 15);
        return hp;
    }

    public double CalculateEnemyCoin(int lv, double enemyHP)　 //Enemy生成時にEnemyレベルによって獲得コインを渡す
    {
        double coin = Math.Ceiling(enemyHP / 15 * Math.Min(3, Math.Pow(1.025, Math.Max(0, lv - 75)))); //15で割り1.025のX乗(最大3)を掛ける
        coin = coin + (coin * jewelRate[11]);  //ターコイズの効果
        coin = coin * boostCoin;               //ブーストの効果
        return coin;
    }

    /*
    public double CalculateEnemyCoin(double enemyHP)　 //Enemy生成時にEnemyレベルによって獲得コインを渡す
    {
        double coin = Math.Ceiling(enemyHP / 15);
        coin = coin + (coin * jewelRate[11]);  //ターコイズの効果
        coin = coin * boostCoin;               //ブーストの効果
        return coin;
    }
    */

    private double CalculateEnemyHPBase(int lv)
    {
        //double baseHP = Math.Pow(1.3, Mathf.Min(lv, 140) - 1) + Mathf.Min(lv, 140) - 1; //BaseHPの計算　lvが140以下の場合、1.3を(lv-1)乗算、140を超える場合140
        //double baseHP = Math.Pow(1.6, Mathf.Min(lv, 140) - 1) + Mathf.Min(lv, 140) - 1; //BaseHPの計算　lvが140以下の場合、1.6を(lv-1)乗算、140を超える場合140
        double baseHP = Math.Pow(1.6, Mathf.Min(lv, 80) - 1) + Mathf.Min(lv, 80) - 1; //BaseHPの計算　lvが80以下の場合、1.6を(lv-1)乗算、140を超える場合140
        double levelAdjustment = Math.Pow(1.14, Mathf.Max(lv - 80, 0));    //lvが80を超える場合、1.14をlv乗する
        //double levelAdjustment = Math.Pow(1.15, Mathf.Max(lv - 80, 0));    //lvが80を超える場合、1.15をlv乗する
        //double levelAdjustment = Math.Pow(1.10, Mathf.Max(lv - 80, 0));    //lvが80を超える場合、1.10をlv乗する
        //double levelAdjustment = Math.Pow(1.15, Mathf.Max(lv - 140, 0)); //lvが140を超える場合、1.15をlv乗する(オリジナル)

        double hp = Math.Ceiling(10 * baseHP * levelAdjustment); //Base×Lv調整 ×10 切り上げ

        return hp;
    }

    private double CalculateEnemyHPBaseForBonus(int lv) //フェアリー・デイリーボーナス用
    {
        double baseHP = Math.Pow(1.6, Mathf.Min(lv, 80) - 1) + Mathf.Min(lv, 80) - 1; //BaseHPの計算　lvが80以下の場合、1.6を(lv-1)乗算、140を超える場合140
        double levelAdjustment = Math.Pow(1.14, Mathf.Max(lv - 80, 0));    //lvが80を超える場合、1.14をlv乗する

        double hp = Math.Ceiling(10 * baseHP * levelAdjustment); //Base×Lv調整 ×10 切り上げ

        if (saveLoadManager.LoadIsHardMode()) //ハードモードの場合
        {
            double hardAdjustment = Math.Pow(1.1, lv);
            hp = Math.Ceiling(hp * hardAdjustment);
        }

        return hp;
    }


    //召喚獣関係///////////////////////////////////////////////////////////////////////////////////////////////////////

    private List<int> summonedLv;         //召喚獣のレベル
    private List<double> summonedDamage;  //召喚獣のダメージ
    private List<double> summonedCost;    //召喚獣のコスト
    private List<float> summonedHeart;   //幻獣の心レベル
    private double baseCostFirstSummon = 10; //最初のドラゴンパピーのベースコスト
    private double[] baseCosts = new double[] { 50, 1000, 20000, 400000, 15000000, 800000000, 50000000000, 4000000000000, 320000000000000, 24000000000000000, 9000000000000000000 };
    //private double[] baseCosts = new double[] { 50, 1000, 20000, 400000, 15000000, 800000000, 50000000000, 450000000000, 4000000000000, 36000000000000, 320000000000000 };
    //private double[] baseCosts = new double[] { 50,1000,20000,100000,400000,2500000,15000000,100000000,800000000,6500000000,50000000000};
    //private double[] baseCosts = new double[] { 50, 250, 1000, 4000, 20000, 100000, 400000, 2500000, 15000000, 100000000, 800000000 };
    private double summonedMaxDamage; //summonedDamageリストのうち最大値

    public void LoadSummonedData()
    {
        summonedLv = new List<int>();         //召喚獣のレベル初期化
        summonedHeart = new List<float>();    //幻獣の心初期化
        summonedDamage = new List<double>();  //召喚獣のダメージ初期化
        summonedCost = new List<double>();    //召喚獣のコスト初期化

        var openedSummons = saveLoadManager.LoadOpenedSummon();
        for (int i = 0; i < openedSummons.Count; i++)
        {
            // ダメージとコストを計算してキャッシュ
            summonedLv.Add(saveLoadManager.LoadSummonedLevel(i));

            /*
            //イベント効果
            if(saveLoadManager.LoadIfOpenedHeartChoco())
            {
                float heartRate = saveLoadManager.LoadSummonedHeart(i);
                int choco = saveLoadManager.LoadChoco();
                if (choco > 1000) choco = 1000;
                summonedHeart.Add(heartRate + (heartRate * (float)(choco/1000f)));
            }
            else
            {
                summonedHeart.Add(saveLoadManager.LoadSummonedHeart(i));
            }
            */

            summonedHeart.Add(saveLoadManager.LoadSummonedHeart(i));
            summonedDamage.Add(CalculateSummonedDamage(i));
            summonedCost.Add(CalculateSummonedCost(i));
        }

        /*
        if(saveLoadManager.LoadIfOpenedBahamut()) //バハムートが解放されていたら
        */
        if(saveLoadManager.LoadHelpBahamutLv()>0) //バハムートが解放されていたら
        {
            summonedMaxDamage = 0;
            for (int i = 0; i < summonedLv.Count; i++)
            {
                if (summonedLv[i] == 0) continue;
                if (summonedDamage[i] > summonedMaxDamage) summonedMaxDamage = summonedDamage[i];
            }
            if (summonedMaxDamage == 0) summonedMaxDamage = 50;
        }
    }

    public double CalculateSummonedCost(int No)
    {
        //int summonLv = saveLoadManager.LoadSummonedLevel(No); // 召喚獣のレベルを取得
        double cost = CulculateSummonedBaseCost(No);

        /*
        // 10レベルごとに2倍になる係数を計算
        if (summonLv >= 10)
        {
            double multiplier = Math.Pow(2, summonLv / 10);
            cost = cost * multiplier; // 10レベルごとに倍増
        }
        */
        return cost;
    }

    private double CulculateSummonedBaseCost(int No)
    {
        int summonLv = saveLoadManager.LoadSummonedLevel(No); // 召喚獣のレベルを取得
        double baseCost = baseCosts[Math.Min(No, baseCosts.Length - 1)]; // 召喚獣の基本コストを取得（リストの範囲内に収まるように制限）
        if (No == 0 && summonLv == 0) baseCost = baseCostFirstSummon;  //ドラゴンパピーのベースコスト下げる
        baseCost = baseCost * (1f - jewelRate[7]);  //ペリドットの効果
        double cost;
        if (summonLv == 0) cost = baseCost;
        else cost = Math.Floor(baseCost * Math.Pow(1.07, summonLv)); // コストの計算: BaseCost * 1.07^Level, rounded down
        return cost;
    }

    public double FetchSummonedCostForLvUp(int No, int Lv)
    {
        double baseCost = baseCosts[Math.Min(No, baseCosts.Length - 1)]; // 召喚獣の基本コストを取得（リストの範囲内に収まるように制限）
        if (No == 0 && Lv == 0) baseCost = baseCostFirstSummon;  //ドラゴンパピーのベースコスト下げる
        baseCost = baseCost * (1f - jewelRate[7]);  //ペリドットの効果
        double cost;
        if (Lv == 0) cost = baseCost;
        else cost = Math.Floor(baseCost * Math.Pow(1.07, Lv)); // コストの計算: BaseCost * 1.07^Level, rounded down
        return cost;
    }

    public double CalculateSummonedDamage(int No)
    {
        int summonLv = saveLoadManager.LoadSummonedLevel(No); // 召喚獣のレベルを取得

        double baseCost = baseCosts[Math.Min(No, baseCosts.Length-1)]; // 召喚獣の基本コストを取得（リストの範囲内に収まるように制限）

        // 召喚獣のDPSの計算: (Cost / 10) * (1 - 0.0188 * min(No, 8))^No, rounded up
        //double damage = baseCost * Math.Pow(1 - 0.0372 * Math.Min(No, 8), No); //costを10で割らずにdamage大きくする
        double damage = (baseCost / 2f) * Math.Pow(1f - 0.0188f * No, No); //costを割るのを10→2にしてdamage大きくする

        //double damage = (cost / 10.0) * Math.Pow(1 - 0.0188 * Math.Min(No, 8), No); オリジナルClicker Herosの計算式

        /*
        // Noが8以上の場合、特別な減少係数を適用
        if (No >= 8) damage *= 5 * Math.Pow(10, -2 * No + 50);
        */

        double buffRate = 0;
        buffRate += jewelRate[10];  //トパーズの効果
        buffRate += attackBuffRate; //アタックバフの効果
        buffRate += (saveLoadManager.LoadCrystal() * jewelRate[15]); //ジルコンの効果

        damage = damage + (damage * buffRate);
        damage = damage + (damage * summonedHeart[No]); //幻獣の心の効果

        /*
        double add1 = damage * jewelRate[10];  //トパーズの効果
        double add2 = damage * attackBuffRate; //アタックバフの効果を追加
        double add3 = 0;

        if(jewelRate[15]>0) //ジルコンの効果
        {
            add3 = damage * (saveLoadManager.LoadCrystal() * jewelRate[15]);
        }

        damage = damage + add1 + add2 + add3;

        damage = damage + (damage * summonedHeart[No]);   //幻獣の心の効果
        */

        //きまぐれブースターの効果
        if (whimBoosterLvCash > 0)
        {
            for (int i = 0; i < whimBoosterLvCash; i++)
            {
                if (whimBoosterIndicesCash[i] == No) damage *= 10;
            }
        }

        damage = damage * boostAttack; //ブースト覚醒の効果

        if (summonLv == 0) return Math.Ceiling(damage);

        double multiplier  = Math.Pow(1.5f, summonLv / 10);  // 10レベルごとに1.5倍になる係数を計算
        damage = damage * summonLv * multiplier;

        if (summonLv >= 50)  damage *= 1.5f;
        if (summonLv >= 100) damage *= 2.0f;
        if (summonLv >= 150) damage *= 1.5f;
        if (summonLv >= 200) damage *= 2.0f;
        if (summonLv >= 250) damage *= 1.5f;
        if (summonLv >= 300) damage *= 2.0f;
        if (summonLv >= 350) damage *= 1.5f;
        if (summonLv >= 400) damage *= 2.0f;
        if (summonLv >= 450) damage *= 2.5f;
        if (summonLv >= 500) damage *= 3.0f;

        if (summonLv >= 500) //レッドトパーズの効果
        {
            if (jewelLv[13] > 0) damage *= jewelRate[13]; 
        }

        if (summonLv >= 1000) //インペリアルトパーズの効果
        {
            if (jewelLv[16] > 0) damage *= jewelRate[16];
        }

        /*
        double multiplier2 = Math.Pow(2.0f, summonLv / 100); // 100レベルごとに2倍になる係数を計算
        double multiplier3 = Math.Pow(1.5f, summonLv / 150); // 150レベルごとに1.5倍になる係数を計算
        double multiplier4 = Math.Pow(1.5f, summonLv / 200); // 200レベルごとに1.5倍になる係数を計算
        //double multiplier = Math.Pow(2, summonLv / 10); // 10レベルごとに2倍になる係数を計算
        */

        return Math.Ceiling(damage); // 最終的なダメージを切り上げて返す
    }

    public double FetchSummonedDamage(int No)
    {
        if (No == 11) return summonedMaxDamage; //バハムートの場合
        else
        {
            if (summonedDamage[No] > damageHighScore) //ダメージが最大ダメージであれば更新する
            {
                damageHighScore = summonedDamage[No];
                saveLoadManager.SaveDamageHighScore(damageHighScore);
            }

            return summonedDamage[No];
        }

        /*
        if (No == 11) return summonedMaxDamage; //バハムートの場合
        else return summonedDamage[No];
        */
    }

    public double FetchSummonedCost(int No) { return summonedCost[No]; }


    //フェアリーコール//////////////////////////////////////////////////////////////////////////////////

    private int fairyLv;       //SaveLoadManagerから持ってくる
    private float fairyRate;
    private const float fairyRateBase = 1.0f;
    private int fairyJewelDropRate;
    private double fairyBaseCost = 10000;
    private double fairyCost;

    private void LoadFairyCallSaveDate() //セーブデータが更新されると呼ばれる
    {
        fairyLv = saveLoadManager.LoadFairyCallLv();
        fairyRate = fairyRateBase + (0.1f * (fairyLv -1));
        fairyRate = fairyRate + jewelRate[12];      //魔石ラピスラズリの効果
        fairyJewelDropRate = 1 + (int)jewelRate[3];     //魔石ダイヤモンドの効果
        fairyCost = fairyBaseCost * Math.Pow(120f,fairyLv);
    }

    public double FetchFairyBonus()
    {
        int lv = saveLoadManager.LoadEnemyLvMax();
        double hp = CalculateEnemyHPBaseForBonus(lv);
        double bonus = Math.Ceiling(hp / 15 * Math.Min(3, Math.Pow(1.025, Math.Max(0, lv - 75)))); //MAX lv獲得coin 15で割り1.025乗(最大3)する
        bonus = bonus * fairyRate; //フェアリーレートとラピスラズリの効果
        return bonus;
    }

    public float FetchFairyCallRate() { return fairyRate; }  //バフパネルから呼ばれる
    public double FetchFairyCallCost() { return fairyCost; } //バフパネルから呼ばれる
    public int FetchFairyJewelDropRate() { return fairyJewelDropRate; } //フェアリーパネルから呼ばれる


    //オフラインボーナス//////////////////////////////////////////////////////////////////////////////////////

    public double FetchOfflineBonus()
    {
        int lv = saveLoadManager.LoadEnemyLvMax();
        double hp = CalculateEnemyHPBaseForBonus(lv);
        double bonus = Math.Ceiling(hp * Math.Min(3, Math.Pow(1.025, Math.Max(0, lv - 75)))); //MAX lv獲得coin 15で割り1.025乗(最大3)する
        bonus = bonus + (bonus * (1f + jewelRate[4])); //エメラルドの効果
        return bonus;
    }

    //デイリーボーナス//////////////////////////////////////////////////////////////////////////////////////

    public int FetchDailyBonus()
    {
        int bonus = 1;
        bonus = bonus + (int)jewelRate[5]; //パールの効果
        return bonus;
    }

    //アタックバフ////////////////////////////////////////////////////////////////////////////////////////

    private int attackBuffLv;   //SaveLoadManagerから持ってくる
    private float attackBuffRate; //Lv * 0.1
    private const int attackBuffBaseCost = 100000;
    private double attackBuffCost;

    public void LoadAttackBuffSaveDate() //セーブデータが更新されると呼ばれる
    {
        attackBuffLv = saveLoadManager.LoadAttackBuffLv();
        if(attackBuffLv == 0)
        {
            attackBuffRate = 0;
            attackBuffCost = attackBuffBaseCost; //100000
        }
        else
        {
            attackBuffRate = 0.1f * attackBuffLv;
            attackBuffCost = attackBuffBaseCost * Math.Pow(75, attackBuffLv);  //attackBuffBaseCost = 100000 Max10
        }
    }

    public float FetchAttackBuffRate() { return attackBuffRate; } //バフパネルから呼ばれる
    public double FetchAttackBuffCost() { return attackBuffCost; }  //バフパネルから呼ばれる

    //幻獣の祝福/////////////////////////////////////////////////////////////////////////////////////////

    private int blessLv;   //SaveLoadManagerから持ってくる
    private float blessRate; //Lv * 0.01
    private const int blessBaseCost = 1500000;
    private double blessCost;

    public void LoadBlessSaveDate() //セーブデータが更新されると呼ばれる
    {
        blessLv = saveLoadManager.LoadBlessLv();
        if(blessLv==0)
        {
            blessRate = 0;
            blessCost = blessBaseCost;   //1500000
        }
        else
        {
            blessRate = 0.01f * blessLv;
            blessCost = blessBaseCost * Math.Pow(90, blessLv);   //blessBaseCost = 500000 Max10
        }
    }

    public float FetchBlessRate() { return blessRate; } //バフパネルから呼ばれる
    public double FetchBlessCost() { return blessCost; }     //バフパネルから呼ばれる


    //魔石/////////////////////////////////////////////////////////////////////////////////////////////////

    private List<int> jewelLv;  //魔石のレベル
    private List<float> jewelRate; //魔石のレート

    public void LoadJewelSaveData()
    {
        jewelLv = new List<int>(); //魔石のレベル初期化
        jewelRate = new List<float>(); //魔石のレート初期化

        var jewelsLv = saveLoadManager.LoadJewelLevelList();
        for (int i = 0; i < jewelsLv.Count; i++)
        {
            jewelLv.Add(saveLoadManager.LoadJewelLevel(i));
        }

        jewelRate.Add(0.50f * jewelLv[0]);  //ガーネット　　ファイヤーアローの攻撃力が増加
        jewelRate.Add(0.01f * jewelLv[1]);  //アメジスト　　モンスターのHPが減少　MaxLv40 (ver1.30以前:20)
        jewelRate.Add(1.00f * jewelLv[2]);  //アクアマリン　転生時に保有しているコインが増加
        jewelRate.Add(1.00f * jewelLv[3]);  //ダイヤモンド　フェアリーから一定確率で魔石を獲得　MaxLv25
        jewelRate.Add(0.10f * jewelLv[4]);  //エメラルド　　オフライン時のコイン獲得が上昇 MaxLv20
        jewelRate.Add(1.00f * jewelLv[5]);  //パール        デイリーボーナスの報酬が増加 MaxLv1
        jewelRate.Add(0.10f * jewelLv[6]);  //ルビー        ファイヤーアローのクリティカルダメージ上昇
        jewelRate.Add(0.01f * jewelLv[7]);  //ペリドット  　幻獣のレベルアップに必要なコインが減少　MaxLv35 (ver1.30以前:25)
        jewelRate.Add(0.01f * jewelLv[8]);  //サファイア    ファイヤーアローのクリティカル発生率上昇　MaxLv10
        jewelRate.Add(0.01f * jewelLv[9]);  //オパール      ファイヤーアローのレベルアップに必要なコインが減少　MaxLv35 (ver1.30以前:25)
        jewelRate.Add(0.10f * jewelLv[10]); //トパーズ      幻獣の攻撃力が増加
        jewelRate.Add(0.01f * jewelLv[11]); //ターコイズ    モンスターからの獲得コインが増加 Max999 (ver1.30以前99)
        jewelRate.Add(0.10f * jewelLv[12]); //ラピスラズリ　フェアリーからの報酬量が増加

        jewelRate.Add(10.0f * jewelLv[13]); //レッドトパーズ　レベル500の幻獣の攻撃力が増加 Max10
        jewelRate.Add(0.10f * jewelLv[14]); //ムーンストーン　レベル500の幻獣のサイズがアップ Max2
        jewelRate.Add(0.001f * jewelLv[15]); //ジルコン　クリスタル保有数に応じて幻獣の攻撃力が増加 Max10
        jewelRate.Add(10.0f * jewelLv[16]); //インペリアルトパーズ　レベル1000の幻獣の攻撃力が増加 Max10
    }

    public float FetchJewelRate(int index) { return jewelRate[index]; }


    public string FetchParamText(int i)
    {
        switch (i)
        {
            case 0: return $"攻撃力:+{(int)Math.Round(FetchJewelRate(0) * 100)}％";
            case 1: return $"モンスターHP減:{(int)Math.Round(FetchJewelRate(1) * 100)}％";
            case 2: return $"転生後コイン:{(int)Math.Round(FetchJewelRate(2) * 10)}";
            case 3: return $"魔石獲得率:{(int)Math.Round(FetchJewelRate(3))}％";
            case 4: return $"コイン増加:+{(int)Math.Round(FetchJewelRate(4) * 100)}％";
            case 5: return $"報酬増加:魔石+{(int)Math.Round(FetchJewelRate(5))}個";
            case 6: return $"クリティカルダメージ:+{(int)Math.Round(FetchJewelRate(6) * 100)}％";
            case 7: return $"必要コイン減:{(int)Math.Round(FetchJewelRate(7) * 100)}％";
            case 8: return $"クリティカル発生率:+{(int)Math.Round(FetchJewelRate(8) * 100)}％";
            case 9: return $"強化コスト減:{(int)Math.Round(FetchJewelRate(9) * 100)}％";
            case 10: return $"幻獣攻撃力:+{(int)Math.Round(FetchJewelRate(10) * 100)}％";
            case 11: return $"コイン増加:+{(int)Math.Round(FetchJewelRate(11) * 100)}％";
            case 12: return $"報酬増加:+{(int)Math.Round(FetchJewelRate(12) * 100)}％";

            case 13: return $"幻獣攻撃力:+{(int)Math.Round(FetchJewelRate(13) * 100)}％";
            case 14: return $"サイズ:+{(int)Math.Round(FetchJewelRate(14) * 10)}";
            case 15: return $"幻獣攻撃力:+{Math.Round(FetchJewelRate(15) * 100f, 1)}％ * クリスタル保有数"; //小数点1位まで表記
            case 16: return $"幻獣攻撃力:+{(int)Math.Round(FetchJewelRate(16) * 100)}％";

            default: return "";
        }
    }



    //転生//////////////////////////////////////////////////////////////////////////////////////////////////

    public double FetchPrestigeCoin()
    {
        double coin;
        if (saveLoadManager.LoadPrestigeCount() == 0) coin = 0.0f;
        else
        {
            coin = 10 * jewelRate[2]; //アクアマリンの効果
        }

        return coin;
    }

    //ブースト//////////////////////////////////////////////////////////////////////////////////////////////

    private int boostAttack;
    private int boostCoin;
    private int boostCriticalRate;
    private int hyperBoost;
    private bool[] _isBoostByNum = new bool[3]; 
    private int whimBoosterLvCash;
    private int[] whimBoosterIndicesCash;

    private void LoadBoost()
    {
        //気まぐれブースト
        whimBoosterLvCash = saveLoadManager.LoadWhimBoosterLv();

        if (whimBoosterLvCash > 0) //気まぐれブースターが解放されていたら
        {
            whimBoosterIndicesCash = new int[whimBoosterLvCash];

            for (int i = 0; i < whimBoosterLvCash; i++)
            {
                whimBoosterIndicesCash[i] = saveLoadManager.LoadWhimBoosterIndices(i);
            }
        }

        //ブースト
        boostAttack = 1;
        boostCoin = 1;
        boostCriticalRate = 1;
        hyperBoost = 1;
      
        if (saveLoadManager.LoadIsBoost() == false) return;

        if (saveLoadManager.LoadIfHyperBoost()) hyperBoost = 2; //ハイパーブーストが獲得されていたら

        if (saveLoadManager.LoadIsBoostSomeNum(0)) boostAttack = 2 * hyperBoost;

        if (saveLoadManager.LoadIsBoostSomeNum(1)) boostCoin = 2 * hyperBoost;

        if (saveLoadManager.LoadIsBoostSomeNum(2)) boostCriticalRate = 2;

        /*
        _isBoostByNum = new bool[3]; //初期化
        _isBoostByNum = saveLoadManager.LoadIsBoostByNum();
        if (_isBoostByNum[0]) boostAttack = 2 * hyperBoost;
        if (_isBoostByNum[1]) boostCoin = 2 * hyperBoost;
        if (_isBoostByNum[2]) boostCriticalRate = 2;
        */
        /*
        switch (saveLoadManager.LoadBoostNum())
        {
            case 0: break;
            case 1: boostAttack = 2 * hyperBoost; break;
            case 2: boostCoin = 2 * hyperBoost; break;
            case 3: boostCriticalRate = 2; break;
        }
        */
    }

    /*
    //切り捨て処理//////////////////////////////////////////////////////////////////////////
    private double RoundingDownNumber(double input)
    {
        if (input >= 1000000000000)
        { // 兆以上の場合
            return input / 1000000000000 * 1000000000000;
        }
        else if (input >= 100000000)
        { // 億以上の場合
            return input / 100000000 * 100000000;
        }
        else if (input >= 10000)
        { // 万以上の場合
            return input / 10000 * 10000;
        }
        else
        {
            return input; // 万未満はそのまま
        }
    }
    */
}