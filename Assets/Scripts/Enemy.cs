using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private TweenManager tweenManager;
    private ParamCalculator paramCalculator;
    private PoolManager poolManager;

    private SummonedGenerator summonedGenerator;
    private EnemyGenerator enemyGenerator;
    private HitCircle hitCircle;
    private DamageTextGenerator damageTextGenerator;
    private GameObject damageTextGeneratorObj;
    private GameObject skipTextObj;
    private GameObject skipTextObj2;
    private GameObject skipTextObj3;
    private SkipText skipText;
    private SkipText skipText2;
    private SkipText skipText3;

    private EnemyScript enemyScript;

    private Transform thisT;
    private Transform spriteEnemyT;
    private Collider2D thisCollider;
    private GameObject spriteEnemy;
    private SpriteRenderer spriteEnemySR;
    private TextMeshProUGUI levelText;
    private Vector3 originalScale = new(0.4f, 0.4f, 0.4f);

    private int enemyLevel;
    private double enemyCoin;
    private bool isMaxLevelEnemy;
    private bool isOnProcess;
    private bool isDefeated;
    private bool ifOverkill; //overkill発動したかどうか
    private int overkillCount; //overkill  1or2or3

    private void OnEnable()
    {
        if (gameManager==null) gameManager = GameManager.Instance;
        if (saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager==null) soundManager = SoundManager.Instance;
        if (tweenManager==null) tweenManager = TweenManager.Instance;
        if (paramCalculator==null) paramCalculator = ParamCalculator.Instance;
        if (poolManager==null) poolManager = PoolManager.Instance;

        if (enemyScript==null) enemyScript = ScriptableObject.CreateInstance<EnemyScript>();

        if (thisT == null) thisT = this.transform;

        isOnProcess = false;
        isDefeated = false;
    }

    public void SetEnemy(int Level, bool isMax, Sprite setEnemySprite, EnemyGenerator gene)
    {
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (summonedGenerator == null) summonedGenerator = FindObjectOfType<SummonedGenerator>();
        if (damageTextGenerator == null)
        {
            damageTextGeneratorObj = GameObject.FindGameObjectWithTag("DamageTextGenerator");
            if (damageTextGeneratorObj != null) damageTextGenerator = damageTextGeneratorObj.GetComponent<DamageTextGenerator>();
        }

        enemyLevel = Level;
        if(hitCircle==null) hitCircle = GetComponentInChildren<HitCircle>();
        double hp;
        (hp, enemyCoin) = paramCalculator.CalculateEnemyHPandCoin(enemyLevel);
        //double hp = paramCalculator.CalculateEnemyHP(enemyLevel);
        //enemyCoin = paramCalculator.CalculateEnemyCoin(enemyLevel,hp); //エネミーコイン計算  
        hitCircle.SetEnemyHP(hp);
        enemyGenerator = gene;

        isMaxLevelEnemy = isMax;

        if (isMaxLevelEnemy) hitCircle.SetTargetRockEnemy(); //MaxLvエネミーであればターゲットロックのセット

        if (thisT == null) thisT = this.transform;

        if(spriteEnemy==null) spriteEnemy = thisT.Find("SpriteEnemy").gameObject;
        if(spriteEnemyT==null) spriteEnemyT = spriteEnemy.transform;

        if (spriteEnemySR==null) spriteEnemySR = spriteEnemy.GetComponent<SpriteRenderer>();
        spriteEnemySR.sprite = setEnemySprite;
        tweenManager.InitializeAlphaSprite(spriteEnemySR);

        if(levelText==null) levelText = GetComponentInChildren<TextMeshProUGUI>();
        levelText.text = "Lv" + enemyLevel.ToString();

        thisCollider = this.gameObject.GetComponent<Collider2D>();
        thisCollider.enabled = true;

        //StartCoroutine(MoveRandomly());
    }

    public void MoveRandomDirection()
    {
        Vector3 nextPosition = thisT.position; // 現在の位置で初期化
        Vector2 newDirection;
        bool validPositionFound = false;

        for (int i = 0; i < 5; i++) // 最大5回試行
        {
            newDirection = GetRandomDirection();
            nextPosition = thisT.position + new Vector3(newDirection.x, newDirection.y, 0) * 0.5f; // 0.5fは移動距離

            if (!IsOutsideBounds(nextPosition))
            {
                validPositionFound = true;
                break; // 有効な位置が見つかったらループを抜ける
            }
        }

        if (validPositionFound)
        {
            tweenManager.EnemyMove(thisT, nextPosition); // 有効な位置が見つかったら移動
        }
        // 有効な位置が見つからない場合は何もしない
    }

    /*
    private IEnumerator MoveRandomly()
    {
        Vector2 newDirection = GetRandomDirection();

        while (true)
        {
            // 指定した時間の間、ランダムな方向に移動
            float endTime = Time.time + enemyScript.directionChangeInterval;
            while (Time.time < endTime)
            {
                Vector3 nextPosition = thisT.position + new Vector3(newDirection.x, newDirection.y, 0) * Time.deltaTime;
                if (!IsOutsideBounds(nextPosition))
                {
                    thisT.Translate(newDirection * Time.deltaTime);
                }
                else
                {
                    newDirection = GetRandomDirection(); // 範囲外に行く場合は新しい方向を取得
                }
                yield return null; // 次のフレームまで待機
            }
            newDirection = GetRandomDirection(); // 方向変更

            if (isDefeated == true) break;
        }
    }
    */

    // ランダムな方向を生成
    private Vector2 GetRandomDirection()
    {
        return new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)).normalized * enemyScript.moveSpeed;
    }

    // 指定された位置が範囲外かどうかをチェック
    private bool IsOutsideBounds(Vector3 position)
    {
        return position.x < enemyScript.minX || position.x > enemyScript.maxX || position.y < enemyScript.minY || position.y > enemyScript.maxY;
    }

    public void HitEnemy()
    {
        if (isOnProcess || isDefeated) return;
        isOnProcess = true;
        soundManager.PlaySound(soundManager.hit);
        tweenManager.DamageEffect(spriteEnemyT, spriteEnemySR, originalScale, this);
    }

    public void FinishDamageEffect() { isOnProcess = false; }

    public void DefeatEnemy()
    {
        thisCollider.enabled = false;
        isDefeated = true;
        enemyGenerator.RemoveActiveEnemyLevels(enemyLevel); //EnemyGeneratorのハッシュから自身のレベルを削除
        soundManager.PlaySound(soundManager.defeat);
        tweenManager.FadeOutSprite(spriteEnemySR);

        if (isMaxLevelEnemy)
        {
            enemyGenerator.StopGenerate();

            foreach (var summoned in summonedGenerator.allSummoned)
            {
                summoned.ReturnToPoolSummonObj();
            }

            foreach (var enemy in enemyGenerator.allEnemies)
            {
                enemy.WipeOutEnemy();
            }

            LotCrystal(); //クリスタルの抽選

            /*
            foreach (var enemy in FindObjectsOfType<Enemy>()) enemy.WipeOutEnemy();
            foreach (var summoned in FindObjectsOfType<Summoned>()) summoned.ReturnToPoolSummonObj();
            */

            int currentEnemyLvMax = saveLoadManager.LoadEnemyLvMax();
            saveLoadManager.UpdateEnemyLvMaxHighScore(currentEnemyLvMax); //過去最大討伐レベルであれば記録をアップデートする
            //Hardモード解放チェック
            if (saveLoadManager.LoadIfUnlockedHardMode() == false && currentEnemyLvMax >= 300) saveLoadManager.SaveIfUnlockedHardMode(true);
            saveLoadManager.SaveEnemyLvMax(currentEnemyLvMax + 1); //敵MAXレベル1個上げる

            if (ifOverkill) //overkill発動時
            {
                ifOverkill = false;

                int targetLevelIncrease = overkillCount; // overkillCountに基づくレベル増加量
                int newLevel = currentEnemyLvMax + 1; // 既存の処理により1増加している
                int nextLevelCap = (newLevel / 10) * 10 + 10; // 次の10の倍数

                ifOverkill = false;

                // overkillCountに応じてレベルを増加させるが、10の倍数を超えないようにする
                if (newLevel % 10 != 0) // 1個進んだレベルが10の倍数でなければ
                {
                    int maxPossibleIncrease = nextLevelCap - newLevel; // 最大で増やせるレベル数
                    int actualIncrease = Math.Min(targetLevelIncrease, maxPossibleIncrease); // 実際の増加量を決定
                    newLevel += actualIncrease; // レベルを増加させる

                    saveLoadManager.UpdateSkipHighScore(currentEnemyLvMax);
                    saveLoadManager.SaveEnemyLvMax(newLevel); // 新しいレベルを保存

                    if (skipTextObj == null) skipTextObj = GameObject.FindGameObjectWithTag("SkipText");
                    if (skipTextObj != null && skipText == null) skipText = skipTextObj.GetComponent<SkipText>();
                    if (skipText != null) skipText.AnimateSkipText(); // Skipテキストをアニメーションさせる

                    if (overkillCount == 2)
                    {
                        saveLoadManager.UpdateSkipHighScore2(currentEnemyLvMax);
                        if (skipTextObj2 == null) skipTextObj2 = GameObject.FindGameObjectWithTag("SkipText2");
                        if (skipTextObj2 != null && skipText2 == null) skipText2 = skipTextObj2.GetComponent<SkipText>();
                        if (skipText2 != null) skipText2.AnimateSkipText(); // Skipテキストをアニメーションさせる
                    }
                    else if (overkillCount == 3)
                    {
                        saveLoadManager.UpdateSkipHighScore3(currentEnemyLvMax);
                        if (skipTextObj3 == null) skipTextObj3 = GameObject.FindGameObjectWithTag("SkipText3");
                        if (skipTextObj3 != null && skipText3 == null) skipText3 = skipTextObj3.GetComponent<SkipText>();
                        if (skipText3 != null) skipText3.AnimateSkipText(); // Skipテキストをアニメーションさせる
                    }
                }
                overkillCount = 0;

                /*
                if ((currentEnemyLvMax + 1) % 10 != 0)  //1個進んだレベルが10の倍数でなければoverkillSkip発動
                {
                    saveLoadManager.UpdateSkipHighScore(currentEnemyLvMax);
                    saveLoadManager.SaveEnemyLvMax(currentEnemyLvMax + 2);
                    skipTextObj = GameObject.FindGameObjectWithTag("SkipText");
                    if (skipTextObj != null) skipText = skipTextObj.GetComponent<SkipText>();
                    if (skipText != null) skipText.AnimateSkipText();
                }
                */
            }

            if (currentEnemyLvMax % 10 == 0)
            {                
                StartCoroutine(GoToGetJewelPanel());
                gameManager.ReloadScene();
            }
            else
            {
                gameManager.ReloadScene();
            }
        }

        if(isMaxLevelEnemy==false) //MaxLvEnemyの場合、WipeOutEnemyでのcoin獲得との重複を回避
        {
            ShowGetCoinText(enemyCoin);　//コインテキスト表示
            saveLoadManager.SaveAddCoin(enemyCoin); //コインを獲得
        }

        StartCoroutine(ReturnToPoolThisObj());
    }

    private IEnumerator GoToGetJewelPanel()
    {
        //ジュエルスタックが解放されていなければジュエルパネル開く
        if (saveLoadManager.LoadJewelStackLv() > 0)
        {
            enemyGenerator.ActivateJewelStack();
        }
        else
        {
            saveLoadManager.isBossJewel = true;
            yield return saveLoadManager.wait5;
            enemyGenerator.ActivateGetJewelPanel(); //ボスなら魔石獲得
        }
    }


    private void WipeOutEnemy()
    {
        thisCollider.enabled = false;
        isDefeated = true;
        ShowGetCoinText(enemyCoin);　//コインテキスト表示
        saveLoadManager.SaveAddCoin(enemyCoin); //コインを獲得
        tweenManager.FadeOutSprite(spriteEnemySR);
        StartCoroutine(ReturnToPoolThisObj());
    }


    private IEnumerator ReturnToPoolThisObj()
    {
        yield return saveLoadManager.wait10;
        enemyGenerator.RemoveEnemyFromList(this); // EnemyGeneratorのリストからこの敵を削除
        poolManager.ReturnEnemyToPool(this.gameObject, thisT);
    }

    public void ShowDamageText(double damage, bool isCritical)
    {
        if (damageTextGenerator == null)
        {
            damageTextGeneratorObj = GameObject.FindGameObjectWithTag("DamageTextGenerator");
            if (damageTextGeneratorObj != null) damageTextGenerator = damageTextGeneratorObj.GetComponent<DamageTextGenerator>();
        }

        damageTextGenerator.InstantiateDamageText(thisT.position, damage, isCritical);
    }

    private void ShowGetCoinText(double coin)
    {
        if (damageTextGenerator == null)
        {
            damageTextGeneratorObj = GameObject.FindGameObjectWithTag("DamageTextGenerator");
            if (damageTextGeneratorObj != null) damageTextGenerator = damageTextGeneratorObj.GetComponent<DamageTextGenerator>();
        }

        damageTextGenerator.InstantiateGetCoinText(thisT.position, coin);
    }

    public void TurnOnIfOverkill(int index) //overkillSkipの発動条件
    {
        if(isMaxLevelEnemy) //maxLevelEnemyの時のみ
        {
            ifOverkill = true; //overkill発動
            overkillCount = index; //1 or 2 or 3
        }
    }

    private void LotCrystal()
    {
        int lv = saveLoadManager.LoadEnemyLvMax();
        int lot = 0;
        lot = UnityEngine.Random.Range(0, 999); ///1000分の1　　0.1%

        //Debug.Log(lot);

        int hitRate;

        if (lv % 50 == 0) hitRate = 999; //レベルが50の倍数　100%獲得
        else if (lv % 10 == 0) //レベルが50の倍数でない10の倍数
        {
            if (lv > 100) hitRate = 50; //レベル100以上　5%
            else hitRate = 10;          //レベル100未満  1%
        }
        else //10の倍数以外のMaxLvEnemy
        {
            if (lv > 100) hitRate = 5;  //レベル100以上 0.5%
            else hitRate = 10;          //レベル100未満 0.1%
        }

        if (saveLoadManager.LoadIsHardMode()) hitRate *= 10; //ハードモードなら確率10倍

        if (lot < hitRate) enemyGenerator.ActivateGetCrystalText();

        /*
        if (lv % 50 == 0) //レベルが50の倍数　100%獲得
        {
            enemyGenerator.ActivateGetCrystalText();
        }
        else if (lv % 10 == 0) //レベルが50の倍数でない10の倍数
        {
            if(lv > 100) //レベル100以上
            {
                if (lot < 50) //5%
                {
                    enemyGenerator.ActivateGetCrystalText();
                }
            }
            else //レベル100未満
            {
                if (lot < 10) //1%
                {
                    enemyGenerator.ActivateGetCrystalText();
                }
            }
        }
        else //10の倍数以外のMaxLvEnemy
        {
            if (lv > 100) //レベル100以上
            {
                if (lot < 5) //0.5%
                {
                    enemyGenerator.ActivateGetCrystalText();
                }
            }
            else //レベル100未満
            {
                if (lot < 1) //0.1%
                {
                    enemyGenerator.ActivateGetCrystalText();
                }
            }
        }
        */
    }
}