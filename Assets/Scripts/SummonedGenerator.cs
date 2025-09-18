using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SummonedGenerator : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private PoolManager poolManager;
    private SoundManager soundManager;
    private ParamCalculator paramCalculator;

    [SerializeField] private BattleSceneManager battleSceneManager;

    public List<Summoned> allSummoned = new List<Summoned>(); //生成したSummonedのリスト
    [SerializeField] private GameObject summonEffect;
    private Summoned summoned;
    private GameObject summonedObj;
    private GameObject bahamutObj;

    private Transform thisT;

    private void OnEnable()
    {
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (poolManager == null) poolManager = PoolManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        if (thisT==null) thisT = this.transform;
    }

    public void InstantiateSummoned()
    {
        if(saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;

        for (int i = 0; i < saveLoadManager.openedSummon.Count; i++)
        {
            if (saveLoadManager.openedSummon[i])
            {
                InstantiateSummonedObj(i);
            }
        }

        if (saveLoadManager.LoadHelpBahamutLv() > 0) InstantiateBahamutObj(); //バハムート解放済かどうか
        //if (saveLoadManager.LoadIfOpenedBahamut()) InstantiateBahamutObj(); //イベントバハムート解放済かどうか

        try
        {
            //if (saveLoadManager.openedSummon[0] || saveLoadManager.LoadIfOpenedBahamut()) StartCoroutine(ActivateSummonEffect()); //召喚エフェクトはドラゴンパピーかバハムートが解放されてれば
            if (saveLoadManager.openedSummon[0]) StartCoroutine(ActivateSummonEffect()); //召喚エフェクトはドラゴンパピーが解放されてれば
        }
        catch
        {
        }
    }

    private void InstantiateSummonedObj(int summonedNo)
    {
        if (poolManager == null) poolManager = PoolManager.Instance;
        if (thisT == null) thisT = this.transform;

        summonedObj = poolManager.GetPooledSummon(summonedNo);
        if (summonedObj != null)
        {
            Transform summonT = summonedObj.transform;
            summonT.position = thisT.position;
            summonT.SetParent(thisT);

            if(saveLoadManager.LoadSummonedLevel(summonedNo) >= 500 &&
               saveLoadManager.LoadJewelLevel(14) > 0)                 //ムーンストーンの効果
            {
                float size = 0.5f + paramCalculator.FetchJewelRate(14);
                summonT.localScale = new Vector3(size,size,size);
            }
            else
            {
                summonT.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            }

            summoned = summonedObj.GetComponent<Summoned>();
            allSummoned.Add(summoned);
            summoned.SetSummoned(summonedNo, this);
        }
        else
        {
            battleSceneManager.LoadManagerScene(); //召喚獣がdestroyされている場合はManagerSceneを読み込み直す
        }
    }

    private void InstantiateBahamutObj()
    {
        if (poolManager == null) poolManager = PoolManager.Instance;
        if (thisT == null) thisT = this.transform;

        bahamutObj = poolManager.GetPooledBahamut();
        if (bahamutObj != null)
        {
            Transform summonT = bahamutObj.transform;
            summonT.position = thisT.position;
            summonT.SetParent(thisT);
            //float add = saveLoadManager.LoadBahamutSizeLv() / 10f;
            //float size = 0.5f + add;
            float size = 0.5f;
            summonT.localScale = new Vector3(size, size, size);
            //summonT.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            summoned = bahamutObj.GetComponent<Summoned>();
            allSummoned.Add(summoned);
            summoned.SetSummoned(11, this);
        }
        else
        {
            battleSceneManager.LoadManagerScene(); //召喚獣がdestroyされている場合はManagerSceneを読み込み直す
        }
    }

    public IEnumerator ActivateSummonEffect()
    {
        soundManager.PlaySound(soundManager.summon);
        summonEffect.SetActive(true);
        yield return saveLoadManager.wait10;
        summonEffect.SetActive(false);
    }
}