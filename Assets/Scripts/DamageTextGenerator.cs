using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageTextGenerator : MonoBehaviour
{
    private TweenManager tweenManager;
    private PoolManager poolManager;
    private NumConverter numConverter;
    
    //ダメージテキスト
    private TextMeshProUGUI damageText;
    private GameObject damageTextObj;

    //コインテキスト
    private TextMeshProUGUI getCoinText;
    private GameObject getCoinTextObj;

    private Transform thisT;

    private void Start()
    {
        tweenManager = TweenManager.Instance;
        poolManager = PoolManager.Instance;
        numConverter = NumConverter.Instance;

        thisT = this.transform;
    }


    //ダメージテキスト///////////////////////////////////////////////////////////////////////////
    public void InstantiateDamageText(Vector2 enemyPosition, double damage, bool isCritical)
    {
        damageTextObj = poolManager.GetPooledDamageText();
        if (damageTextObj != null)
        {
            Transform textT = damageTextObj.transform;
            textT.position = enemyPosition;
            textT.SetParent(thisT);
            textT.localScale = Vector3.one;

            damageText = damageTextObj.GetComponent<TextMeshProUGUI>();

            if (isCritical) damageText.text = numConverter.ConvertFormatJpnNumTextTopDigitPlus(damage) + "!!";
            else damageText.text = numConverter.ConvertFormatJpnNumTextTopDigitPlus(damage);

            if (isCritical) tweenManager.CriticalDamageText(textT, this);
            else tweenManager.MoveDamageText(textT, this);
        }
        // プールに空きがない場合は何もしない
    }

    public void ReturnToPoolDamageText(Transform t, GameObject obj)
    {
        poolManager.ReturnDamageTextToPool(obj, t);
    }


    //コインテキスト///////////////////////////////////////////////////////////////////////////
    public void InstantiateGetCoinText(Vector2 enemyPosition, double coin)
    {
        getCoinTextObj = poolManager.GetPooledGetCoinText();
        if (getCoinTextObj != null)
        {
            Transform textT = getCoinTextObj.transform;
            textT.position = enemyPosition;
            textT.SetParent(thisT);
            textT.localScale = Vector3.one;

            getCoinText = getCoinTextObj.GetComponent<TextMeshProUGUI>();

            getCoinText.text = numConverter.ConvertFormatJpnNumTextTopDigitPlus(coin);

            tweenManager.MoveGetCoinText(textT, this);
        }
        // プールに空きがない場合は何もしない
    }

    public void ReturnToPoolGetCoinText(Transform t, GameObject obj)
    {
        poolManager.ReturnGetCoinTextToPool(obj, t);
    }
}
