using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager Instance { get; private set; }

    private GameManager gameManager;

    //エネミープール///////////////////////////////////////////////////////////////////
    [SerializeField] private GameObject enemyPrefab;
    private Queue<GameObject> enemyPool = new Queue<GameObject>();
    private const int enemyPoolSize = 10;

    //ファイヤーアロー/////////////////////////////////////////////////////////////////
    [SerializeField] private GameObject fireArrowPrefab;
    private Queue<GameObject> fireArrowPool = new Queue<GameObject>();
    private const int fireArrowPoolSize = 10;

    //召喚獣プール/////////////////////////////////////////////////////////////////////
    [SerializeField] private GameObject[] summonObjs;

    //ダメージテキストプール///////////////////////////////////////////////////////////
    [SerializeField] private GameObject damageTextPrefab;
    private Queue<GameObject> damageTextPool = new Queue<GameObject>();
    private const int damageTextPoolSize = 30;

    //コインゲットテキストプール///////////////////////////////////////////////////////
    [SerializeField] private GameObject getCoinTextPrefab;
    private Queue<GameObject> getCoinTextPool = new Queue<GameObject>();
    private const int getCoinTextPoolSize = 20;



    private Transform thisT;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する

        for (int i = 0; i < fireArrowPoolSize; i++)
        {
            GameObject fireArrowObj = Instantiate(fireArrowPrefab);
            fireArrowObj.SetActive(false);
            fireArrowPool.Enqueue(fireArrowObj);
        }

        for (int i = 0; i < enemyPoolSize; i++)
        {
            GameObject enemyObj = Instantiate(enemyPrefab);
            enemyObj.SetActive(false);
            enemyPool.Enqueue(enemyObj);
        }

        for (int i = 0; i < damageTextPoolSize; i++)
        {
            GameObject damageTextObj = Instantiate(damageTextPrefab);
            damageTextObj.SetActive(false);
            damageTextPool.Enqueue(damageTextObj);
        }

        for (int i = 0; i < getCoinTextPoolSize; i++)
        {
            GameObject getCoinTextObj = Instantiate(getCoinTextPrefab);
            getCoinTextObj.SetActive(false);
            getCoinTextPool.Enqueue(getCoinTextObj);
        }
    }

    private void Start()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if(thisT==null) thisT = this.transform;
    }

    //エネミー///////////////////////////////////////////////////////////////////////////////////////

    public GameObject GetPooledEnemy()
    {
        if (enemyPool.Count > 0)
        {
            GameObject enemyObj = enemyPool.Dequeue();
            enemyObj.SetActive(true);
            return enemyObj;
        }
        Debug.Log("enemyPool null");
        return null; // プールに空きがない場合はnullを返す
    }

    public void ReturnEnemyToPool(GameObject enemyObj, Transform enemyT)
    {
        enemyObj.SetActive(false);
        enemyT.SetParent(thisT);
        enemyPool.Enqueue(enemyObj);
    }

    //ファイヤーアロー////////////////////////////////////////////////////////////////////////////////////

    public GameObject GetPooledFireArrow()
    {
        if (fireArrowPool.Count > 0)
        {
            GameObject fireArrowObj = fireArrowPool.Dequeue();
            fireArrowObj.SetActive(true);
            return fireArrowObj;
        }
        Debug.Log("fireArrowPool null");
        return null; // プールに空きがない場合はnullを返す
    }

    public void ReturnFireArrowToPool(GameObject fireArrowObj, Transform fireArrowT)
    {
        fireArrowObj.SetActive(false);
        fireArrowT.SetParent(thisT);
        fireArrowPool.Enqueue(fireArrowObj);
    }


    //召喚獣//////////////////////////////////////////////////////////////////////////////////////////////////////

    public GameObject GetPooledSummon(int No)
    {
        if (No >= 0 && No < summonObjs.Length && summonObjs[No] != null)
        {
            summonObjs[No].SetActive(true);
            return summonObjs[No];
        }
        else
        {            
            Debug.LogError("Summon object is either destroyed or not found in the array.");
            gameManager.GameReset();
            return null;
        }
    }

    public void ReturnSummonToPool(GameObject summonObj, Transform summonT)
    {
        summonObj.SetActive(false);
        summonT.SetParent(thisT);
    }

    public GameObject GetPooledBahamut()
    {
        if (summonObjs[11] != null)
        {
            summonObjs[11].SetActive(true);
            return summonObjs[11];
        }
        else
        {
            Debug.LogError("Summon object is either destroyed or not found in the array.");
            gameManager.GameReset();
            return null;
        }
    }

    //ダメージテキスト///////////////////////////////////////////////////////////////////////////////////////////

    public GameObject GetPooledDamageText()
    {
        if (damageTextPool.Count > 0)
        {
            GameObject textObj = damageTextPool.Dequeue();
            textObj.SetActive(true);
            return textObj;
        }
        Debug.Log("damageTextPool null");
        return null; // プールに空きがない場合はnullを返す
    }

    public void ReturnDamageTextToPool(GameObject textObj, Transform textT)
    {
        textObj.SetActive(false);
        textT.SetParent(thisT);
        damageTextPool.Enqueue(textObj);
    }

    //ゲットコインテキスト///////////////////////////////////////////////////////////////////////////////////////////

    public GameObject GetPooledGetCoinText()
    {
        if (getCoinTextPool.Count > 0)
        {
            GameObject getCoinTextObj = getCoinTextPool.Dequeue();
            getCoinTextObj.SetActive(true);
            return getCoinTextObj;
        }
        Debug.Log("getCoinTextPool null");
        return null; // プールに空きがない場合はnullを返す
    }

    public void ReturnGetCoinTextToPool(GameObject textObj, Transform textT)
    {
        textObj.SetActive(false);
        textT.SetParent(thisT);
        getCoinTextPool.Enqueue(textObj);
    }

}