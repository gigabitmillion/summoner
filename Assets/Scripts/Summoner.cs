using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Summoner : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private TweenManager tweenManager;
    private PoolManager poolManager;

    [SerializeField] private GameObject fireArrow; //ファイアーアロープレハブ

    private Vector2 summonerPosition;
    private const float moveSpeed = 1f;

    private HitCircle targetRockHitCircle;

    private Transform thisT;
    private Coroutine repeatActionCoroutine;

    private void OnEnable()
    {
        if(saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;
        if(tweenManager==null) tweenManager = TweenManager.Instance;
        if(poolManager==null) poolManager = PoolManager.Instance;
        if (thisT == null) thisT = this.transform;
        summonerPosition = new Vector2(thisT.position.x, thisT.position.y);

        tweenManager.FloatObj(thisT);
    }


    public void ShotMagic(Vector2 enemyPosition, HitCircle hitCircle)
    {
        GameObject shotObj = poolManager.GetPooledFireArrow();
        if (shotObj != null)
        {
            Transform shotT = shotObj.transform;
            shotT.position = thisT.position;
            shotT.SetParent(thisT);
            shotT.localScale = Vector3.one;
            Vector2 targetDirection = (enemyPosition - summonerPosition).normalized;
            float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
            shotT.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

            Vector3 targetPosition = enemyPosition; // 敵の位置に移動させる
            tweenManager.MoveFireArrow(shotT, targetPosition);
            StartCoroutine(DestroyShot(shotObj, hitCircle));
        }
        // プールに空きがない場合は何もしない
    }

    private IEnumerator DestroyShot(GameObject shotObj, HitCircle hitCircle)
    {
        yield return saveLoadManager.wait2;
        hitCircle.damegeEnemy();
        poolManager.ReturnFireArrowToPool(shotObj, shotObj.transform);
        //Destroy(shotObj);
    }

    public void SetTargetRockHitCircle(HitCircle hitCircle)
    {
        targetRockHitCircle = hitCircle;
    }

    private void OnMouseDown()
    {
        if (saveLoadManager.LoadTargetRockLv() == 0) return; //ターゲットロック解放有無
        //if (saveLoadManager.LoadIfOpendTargetRock() == false) return; //イベント　ターゲットロック解放有無
        if (targetRockHitCircle == null) return;

        switch(saveLoadManager.LoadTargetRockLv())
        {
            case 1: targetRockHitCircle.ClickHitCircle(); break;
            case 2:
                if (repeatActionCoroutine == null)
                {
                    repeatActionCoroutine = StartCoroutine(RepeatAction());
                }
                break;
            case 3:
                if (repeatActionCoroutine == null)
                {
                    repeatActionCoroutine = StartCoroutine(RepeatActionLv3());
                }
                break;
        }
    }

    private void OnMouseUp()
    {
        if (repeatActionCoroutine != null)
        {
            StopCoroutine(repeatActionCoroutine);
            repeatActionCoroutine = null;
        }
    }

    private IEnumerator RepeatAction()
    {
        // 指定した間隔で無限にループ
        while (true)
        {
            targetRockHitCircle.ClickHitCircle();
            yield return saveLoadManager.wait5;
        }
    }

    private IEnumerator RepeatActionLv3()
    {
        // 指定した間隔で無限にループ
        while (true)
        {
            targetRockHitCircle.ClickHitCircle();
            yield return saveLoadManager.wait3;
        }
    }


    /*
    public void ShotMagic(Vector2 enemyPosition, HitCircle hitCircle)
    {
        GameObject shot = Instantiate(fireArrow, this.transform.position, Quaternion.identity);
        shot.transform.SetParent(this.transform);
        shot.transform.localScale = Vector3.one;
        Vector2 targetDirection = (enemyPosition - summonerPosition).normalized;
        float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
        shot.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));

        Vector3 targetPosition = enemyPosition; // 敵の位置に移動させる
        tweenManager.MoveFireArrow(shot.transform, targetPosition);
        StartCoroutine(DestroyShot(shot,hitCircle));
    }
    */
}
