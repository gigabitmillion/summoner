using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGenerator : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private TweenManager tweenManager;
    private PoolManager poolManager;
    private BGMManager bgmManager;

    private HashSet<int> activeEnemyLevels; // アクティブな敵のレベルを追跡
    public List<Enemy> allEnemies = new List<Enemy>(); //生成したEnemyのリスト

    [SerializeField] private GameObject getJewelPanel;
    [SerializeField] private Sprite[] enemySprite;
    [SerializeField] private Sprite[] bossSprite;
    private Sprite setEnemySprite;

    private Vector3 enemySizeBoss   = new Vector3(1.0f, 1.0f, 1.0f); //ボスサイズ
    private Vector3 enemySizeMax    = new Vector3(0.7f, 0.7f, 0.7f); //Maxレベルエネミーサイズ
    private Vector3 enemySizeNormal = new Vector3(0.6f, 0.6f, 0.6f); //通常サイズ
    private Vector3 enemySizeStart  = new Vector3(0.1f, 0.1f, 0.1f); //登場時初期サイズ

    private Enemy enemy;
    private GameObject enemyObj;
    private Transform thisT;

    [SerializeField] private GameObject getCrystalText;
    [SerializeField] private CrystalField crystalField;
    [SerializeField] private JewelStack jewelStack;

    private bool isMaxLevelEnemy = false;
    private bool isStopped = false;

    private void Start()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (poolManager == null) poolManager = PoolManager.Instance;
        if (bgmManager == null) bgmManager = BGMManager.Instance;

        activeEnemyLevels = new HashSet<int>(); // 初期化
        thisT = this.transform;

        StartCoroutine(MoveEnemiesRandomly());
    }

    private IEnumerator MoveEnemiesRandomly()
    {
        while (true)
        {
            yield return saveLoadManager.wait5; // 0.5秒待機
            foreach (var enemy in allEnemies)
            {
                enemy.MoveRandomDirection();
            }
        }
    }

    public void InstantiateEnemy()
    {
        if(saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;
        StartCoroutine(Wait1());
    }

    private IEnumerator Wait1()
    {
        yield return saveLoadManager.wait1;
        StartCoroutine(InitialEnemySpawn());
    }


    private IEnumerator InitialEnemySpawn()
    {
        for (int i = 0; i < 3; i++)
        {
            if (isStopped) break;
            enemySpawn();
            yield return saveLoadManager.wait5;
        }

        StartCoroutine(RegularEnemySpawn());
    }

    private IEnumerator RegularEnemySpawn()
    {
        while (true)
        {
            if (isStopped) break;
            enemySpawn();
            yield return saveLoadManager.wait30;
        }
    }

    private void enemySpawn()
    {
        int lvMax   = saveLoadManager.LoadEnemyLvMax();
        int lvNext  = lvMax - 1;
        int lvMin   = saveLoadManager.LoadEnemyLvMin();

        if (!activeEnemyLevels.Contains(lvMax))
        {
            isMaxLevelEnemy = true;
            activeEnemyLevels.Add(lvMax);
            InstantiateEnemyObj(lvMax);
        }
        else
        {
            isMaxLevelEnemy = false;
            List<int> availableLevels = new List<int>();
            for (int i = lvMin; i <= lvNext; i++)
            {
                if (!activeEnemyLevels.Contains(i) && i % 10 != 0) // 10の倍数を除外
                {
                    availableLevels.Add(i);
                }
            }

            if (availableLevels.Count == 0)
            {
                return;
            }

            int randomIndex = Random.Range(0, availableLevels.Count);
            int level = availableLevels[randomIndex];
            activeEnemyLevels.Add(level);
            InstantiateEnemyObj(level);
        }
    }

    private void InstantiateEnemyObj(int enemyLevel)
    {
        enemyObj = poolManager.GetPooledEnemy();
        if (enemyObj == null) { Debug.Log("enemypool null"); return; } //プールに空きが無い

        soundManager.PlaySound(soundManager.spawn);
        Transform enemyT = enemyObj.transform;
        enemyT.position = thisT.position;
        enemyT.SetParent(thisT);
        enemyT.localScale = enemySizeStart;

        if(isMaxLevelEnemy)
        {
            if (enemyLevel % 10 == 0) // 10の倍数だったら
            { 
                tweenManager.ScaleUP(enemyT, enemySizeBoss);
                StartCoroutine(DelayShakeCamera());

                if(enemyLevel < 310) //lv310未満なら、ボスエネミーのspriteを指定する
                {
                    int set = ((enemyLevel/10)-1);
                    setEnemySprite = bossSprite[set];
                }
                else　//lv310以上はランダムにボスエネミーsprite
                {
                    int random = Random.Range(0, bossSprite.Length);
                    setEnemySprite = bossSprite[random];
                }
            }
            else // 10の倍数じゃなければ
            {
                tweenManager.ScaleUP(enemyT, enemySizeMax);

                if(enemyLevel == 1)  //レベル1だけdemon固定
                {
                    setEnemySprite = enemySprite[0];
                }
                else
                {
                    int random = Random.Range(0, enemySprite.Length);
                    setEnemySprite = enemySprite[random];
                }
            }
        }
        else //MaxLevelのエネミーじゃない雑魚
        {
            tweenManager.ScaleUP(enemyT, new Vector3(0.6f, 0.6f, 0.6f)); //雑魚サイズ
            int random = Random.Range(0, enemySprite.Length);
            setEnemySprite = enemySprite[random];
        }

        enemy = enemyObj.GetComponent<Enemy>();
        allEnemies.Add(enemy); // 敵をリストに追加
        enemy.SetEnemy(enemyLevel, isMaxLevelEnemy, setEnemySprite, this);
    }

    private IEnumerator DelayShakeCamera()
    {
        yield return saveLoadManager.wait2;
        tweenManager.ShakeCamera();
    }

    public void RemoveActiveEnemyLevels(int level)
    {
        activeEnemyLevels.Remove(level); // 敵が倒された際にリストから削除
    }

    public void RemoveEnemyFromList(Enemy enemy)
    {
        allEnemies.Remove(enemy);
    }

    public void StopGenerate()
    {
        isStopped = true;
        StopCoroutine(InitialEnemySpawn());
        StopCoroutine(InitialEnemySpawn());
    }

    public void ActivateGetJewelPanel()
    {
        bgmManager.StopBGM();
        getJewelPanel.SetActive(true);
    }

    public void ActivateJewelStack()
    {
        bgmManager.StopBGM();
        jewelStack.IncreaseJewelStack();
    }

    public void ActivateGetCrystalText()
    {
        getCrystalText.SetActive(true);
        soundManager.PlaySound(soundManager.fairy);
        saveLoadManager.SaveAddCrystal(1);
        crystalField.UpdateCrystalText();
        StartCoroutine(AnimateGetCrystal());
    }

    private IEnumerator AnimateGetCrystal()
    {
        tweenManager.PunchObj(getCrystalText);
        yield return saveLoadManager.wait20;
        getCrystalText.SetActive(false);
    }
}