using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HitCircle : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private TweenManager tweenManager;
    private ParamCalculator paramCalculator;

    private GameObject summonerObj;
    private Summoner summoner;

    private int hitSummonedNo;
    private double hp; // HP
    //private double coin;
    private double damage; // ダメージ

    private Slider hpSlider;
    private GameObject enemyObj;
    private Enemy enemy;
    //private Collider2D parentCollider;

    private bool isHitMouse;
    private bool isHitTrigger;
    private bool isDefeated;
    private bool isMouseDown;
    private bool isOnTriggerEnter;
    private bool isCritical;

    private double maxHp; //スライダー設定用のmaxHp

    private Transform thisT;

    //Hardモード hp回復用
    private bool isHardMode;
    private float lastUpdateTime = 0f;
    private double heelHp;


    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        if (summoner == null)
        {
            summonerObj = GameObject.FindGameObjectWithTag("Summoner");
            if (summonerObj != null) summoner = summonerObj.GetComponent<Summoner>();
        }

        if (thisT == null) thisT = this.transform;

        if (enemy == null)
        {
            enemyObj = thisT.parent.gameObject; // 親オブジェクトを取得
            if (enemyObj != null) enemy = enemyObj.GetComponent<Enemy>();
            //parentCollider = enemyObj.GetComponent<Collider2D>();
        }

        if (hpSlider == null) hpSlider = GetComponentInChildren<Slider>();

        isHardMode = saveLoadManager.LoadIsHardMode();

        isHitMouse = false;
        isHitTrigger = false;
        isDefeated = false;
        isMouseDown = false;
        isOnTriggerEnter = false;
    }

    void Update()
    {
        if (isHardMode == false) return; //ハードモードでなければreturn

        if (Time.time - lastUpdateTime < 3f) return; // 3秒ごとに処理を実行
        lastUpdateTime = Time.time;

        hp += heelHp;
        if (hp > maxHp) hp = maxHp;
        // HPを0から1の範囲に正規化してSliderに反映
        float normalizedHp = (float)(hp / maxHp);
        hpSlider.value = normalizedHp;
    }


    public void SetEnemyHP(double enemyHP)
    {
        hp = enemyHP;
        maxHp = enemyHP;
        if(saveLoadManager.LoadEnemyLvMax() % 10 == 0) //10の倍数のボスなら
        {
            heelHp = maxHp / 100;
        }
        else //10の倍数のボスでない
        {
            heelHp = maxHp / 20;
        }
        if (hpSlider == null) hpSlider = GetComponentInChildren<Slider>();

        // 最初にSliderを最大で設定
        hpSlider.maxValue = 1f;
        hpSlider.value = 1f; // HPが最大であると仮定

        //hpSlider.maxValue = (float)hp; // 初期値を設定
        //hpSlider.value = (float)hp; // 初期値を設定
    }

    private void OnMouseDown()
    {
        ClickHitCircle();
    }

    public void ClickHitCircle()
    {
        if (isMouseDown || isHitMouse || isHitTrigger || isOnTriggerEnter || isDefeated) return; // OnTriggerEnter2Dが先に発生している場合は処理を行わない
        /*
        if (isMouseDown) { Debug.Log("isMouseDown Duplication"); return; }
        if (isHitMouse) { Debug.Log("isHitMouse Duplication"); return; }
        if (isHitTrigger) { Debug.Log("isHitTrigger Duplication"); return; }
        if (isOnTriggerEnter) { Debug.Log("isOnTriggerEnter Duplication"); return; }
        if (isDefeated) { Debug.Log("isDefeated Duplication"); return; }
        */
        StartCoroutine(ProtectMeshMouse());
        isMouseDown = true;

        if (summoner == null)
        {
            summonerObj = GameObject.FindGameObjectWithTag("Summoner");
            if (summonerObj != null) summoner = summonerObj.GetComponent<Summoner>();
        }

        summoner.ShotMagic(thisT.position, this);
    }

    public void SetTargetRockEnemy()
    {
        summoner.SetTargetRockHitCircle(this);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Summoned"))
        {
            if (isOnTriggerEnter || isHitTrigger || isDefeated) return; //召喚獣ダメージの連打を防ぐ
            StartCoroutine(ProtectMeshTrigger());
            isOnTriggerEnter = true;

            Summoned summoned = collision.gameObject.GetComponent<Summoned>();
            if (summoned != null)
            {
                hitSummonedNo = summoned.summonedNo;
                damegeEnemy();
            }
            else
            {
                //summonedがnullなら何もしない
            }
        }
    }

    public void damegeEnemy()
    {
        if      (isMouseDown)     (damage, isCritical) = paramCalculator.FetchFireArrowDamage(); //タプル文
        else if (isOnTriggerEnter) damage = paramCalculator.FetchSummonedDamage(hitSummonedNo);
        else (damage, isCritical) = paramCalculator.FetchFireArrowDamage();

        int skipLv = saveLoadManager.LoadOverkillSkipLv();
        if(skipLv > 0 && saveLoadManager.LoadIsOffOverKillSkip()==false) //オーバーキルスキップを取得かつ、オーバーキルスキップスイッチオフがfalseだったら
        {
            if (hp == maxHp) //hp==maxHP １撃目
            {
                if (skipLv >= 3 && damage > (maxHp*3)) enemy.TurnOnIfOverkill(3); //OverkillskipLv3以上、damageがmaxHPの3倍を越えていたらoverkillSkip
                else if (skipLv >=2 && damage > (maxHp*2)) enemy.TurnOnIfOverkill(2); //OverkillskipLv2以上、damageがmaxHPの2倍を越えていたらoverkillSkip
                else if (damage > maxHp) enemy.TurnOnIfOverkill(1); //damageがmaxHPを越えていたらoverkillSkip
                else { } //何もしない
            }
        }

        hp -= damage;

        isMouseDown = false;
        isOnTriggerEnter = false;

        // HPを0から1の範囲に正規化してSliderに反映
        float normalizedHp = (float)(hp / maxHp);
        hpSlider.value = normalizedHp;
        //hpSlider.value = (float)hp; // スライダーを更新

        enemy.ShowDamageText(damage, isCritical); //ダメージテキスト表示

        isCritical = false;

        if (hp >= 1)
        {
            if (isDefeated) return;
            enemy.HitEnemy();
        }
        else if (hp <= 0)
        {
            if (isDefeated) return;
            isDefeated = true;
            enemy.DefeatEnemy();
        }
    }

    private IEnumerator ProtectMeshMouse()
    {
        isHitMouse = true;
        yield return saveLoadManager.wait04;
        isHitMouse = false;
    }

    private IEnumerator ProtectMeshTrigger()
    {
        isHitTrigger = true;
        yield return saveLoadManager.wait04;
        isHitTrigger = false;
    }
}