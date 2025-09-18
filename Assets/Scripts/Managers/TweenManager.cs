using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;

public class TweenManager : MonoBehaviour
{
    public static TweenManager Instance { get; private set; }

    private Tweener ShakeTweener;
    private Sequence bounceSequence;
    private Sequence witchSequence;


    private Sequence damageEffectSequence;

    //shakeCamera
    public const float shakeDuration  = 0.5f; // シェイクの期間
    public const float shakeMagnitude = 0.5f; // シェイクの振幅

    //punchObj
    private const float punchDuration  = 0.2f; // パンチの期間
    private const float punchMagnitude = 0.2f; // パンチの振幅

    //fadeOut/InSprite
    private const float fadeOutSpriteDuration = 1.0f; // スプライトフェードアウトの期間
    private const float fadeInSpriteDuration =  0.5f; // スプライトフェードインの期間
    private const float scaleUpDuration = 0.5f; // スプライト巨大化の期間

    //MoveFireArrow
    private const float shotMoveDuration = 0.2f; // ファイヤーアローの移動時間

    //MoveDamageText
    private const float textMoveValue = 1.0f; // ダメージテキストの移動距離
    private const float textMoveDuration = 1.0f; // ダメージテキストの移動時間

    //Critical DamageText
    private Sequence criticalSequence;
    private const float criticalScale = 2f; //サイズ変化
    private const float criticalScaleDuration = 0.1f; //サイズ変化
    private const float criticalDuration = 0.5f; //アニメーション時間
    private const float criticalStrength = 2.0f; //揺れの強さ
    private const int   criticalVibrato  = 30;   //どのくらい振動するか
    private const float criticalRandomness = 90f; //ランダム度合い(0～180)

    //コインテキスト
    private Sequence getCoinSequence;
    private const float coinUpMoveValue = 0.2f; // コインテキスト上昇時の移動距離
    private const float coinUpMoveDuration = 0.2f; // コインテキスト上昇時の移動時間
    private const float coinDownMoveValue = 0.5f; // コインテキスト下降時の移動距離
    private const float coinDownMoveDuration = 0.8f; // コインテキスト下降時の移動時間

    //UI操作
    private Sequence pushUISequence;
    private Vector3 originalScaleUI = Vector3.one;
    private const float scaleUpUIValue = 1.5f;
    private const float scaleUpUIDuration = 0.1f;

    //Info大きくなったり小さくなったり
    private Tweener InfoTweener;

    //ボス登場
    private Sequence bossEntranceSequence;
    private const float bossTextMoveSpeed = 0.3f;
    private const float bossTextIdleSpeed = 1.0f;



    private const float duration = 0.5f; //アニメーション時間
    private const float strength = 2.0f;  //揺れの強さ stick
    private const int vibrato = 30;   //どのくらい振動するか
    private const float randomness = 90f; //ランダム度合い(0～180)

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
    }

    // カメラを揺らす関数
    public void ShakeCamera()
    {
        Camera.main.transform.DOPunchPosition(new Vector3(shakeMagnitude, shakeMagnitude, 0), shakeDuration);
    }

    public void PunchObj(GameObject obj)
    {
        obj.transform.DOPunchPosition(new Vector2(punchMagnitude, punchMagnitude), punchDuration);
    }

    //フェードアウト・イン/////////////////////////////////////////////////////////////////////////

    public void FadeOutSprite(SpriteRenderer objSR)
    {
        SpriteRenderer sr = objSR;
        sr.DOFade(endValue: 0f, duration: fadeOutSpriteDuration);
    }

    public void InitializeAlphaSprite(SpriteRenderer objSR)
    {
        SpriteRenderer sr = objSR;
        sr.DOFade(endValue: 1f, duration: 0f);
    }

    public void FadeInSprite(GameObject obj)
    {
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        sr.DOFade(endValue: 0f, duration: 0f);
        sr.DOFade(endValue: 1f, duration: fadeInSpriteDuration);
    }

    public void ScaleUP(Transform t, Vector3 to)
    {
        t.DOScale(to, scaleUpDuration);
    }

    //ファイヤーアロー
    public void MoveFireArrow(Transform shotTransform, Vector3 enemyPosition)
    {
        shotTransform.DOMove(enemyPosition, shotMoveDuration).SetEase(Ease.InQuad);
    }

    //ダメージテキスト
    public void MoveDamageText(Transform textT, DamageTextGenerator damageTextGenerator)
    {
        float newYPosition = textT.position.y - textMoveValue;
        textT.DOMoveY(newYPosition, textMoveDuration).SetEase(Ease.Linear).OnComplete(() => damageTextGenerator.ReturnToPoolDamageText(textT, textT.gameObject));
    }

    public void CriticalDamageText(Transform textT, DamageTextGenerator damageTextGenerator)
    {
        criticalSequence = DOTween.Sequence();
        criticalSequence.Append(textT.DOScale(new Vector2(criticalScale, criticalScale), criticalScaleDuration));
        criticalSequence.Append(textT.DOShakeScale(criticalDuration, criticalStrength, criticalVibrato, criticalRandomness, true));
        criticalSequence.AppendInterval(1);
        criticalSequence.OnComplete(() => damageTextGenerator.ReturnToPoolDamageText(textT, textT.gameObject));
    }

    //コインテキスト
    public void MoveGetCoinText(Transform textT, DamageTextGenerator damageTextGenerator)
    {
        getCoinSequence = DOTween.Sequence(); // シーケンスを初期化

        getCoinSequence.Append(textT.DOMoveY(textT.position.y + coinUpMoveValue, coinUpMoveDuration).SetEase(Ease.InQuad));
        getCoinSequence.Append(textT.DOMoveY(textT.position.y - coinDownMoveValue, coinDownMoveDuration).SetEase(Ease.OutBounce));
        getCoinSequence.OnComplete(() => damageTextGenerator.ReturnToPoolGetCoinText(textT, textT.gameObject));
    }

    //エネミー撃破
    public void DamageEffect(Transform obj, SpriteRenderer sr, Vector3 originalScale, Enemy enemy)
    {
        damageEffectSequence = DOTween.Sequence();
        Color originalColor = Color.white; // 元の色（通常は白）
        Vector3 scaledUP = originalScale * 1.3f; // スケール変更

        float flashing = 0.05f;

        damageEffectSequence.Append(sr.DOColor(Color.red, flashing))
                            .Join(obj.DOScale(scaledUP, flashing))
            .Append(sr.DOColor(originalColor, flashing)) // 元の色に戻す
            .Join(obj.DOScale(originalScale, flashing))  // 最終的に元のスケールに戻す
            .OnComplete(() => enemy.FinishDamageEffect()); // ここをラムダ式で修正
    }

    public void EnemyMove(Transform thisT, Vector3 nextPosition)
    {
        thisT.DOMove(nextPosition, 0.5f).SetEase(Ease.Linear);
    }

    //UI操作
    public void PushUIEffect(Transform obj)
    {
        pushUISequence = DOTween.Sequence();
        pushUISequence.Append(obj.DOScale(originalScaleUI * scaleUpUIValue, scaleUpUIDuration)).SetEase(Ease.Linear);
        pushUISequence.Append(obj.DOScale(originalScaleUI, scaleUpUIDuration)).SetEase(Ease.Linear);
    }

    //ふわふわする
    private Tweener FloatTweener;
    private Tweener FloatUITweener;
    private const float floatAmount = 0.1f; //ふわふわさせる量
    private const float floatAmountUI = 10f; //ふわふわさせる量UI

    public void FloatObj(Transform objT)
    {
        Vector3 currentPosition = objT.localPosition; // GameObjectの現在のローカル座標を取得

        FloatTweener = objT.DOLocalMoveY(currentPosition.y + floatAmount, duration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetLink(objT.gameObject);
    }

    public void FloatUI(RectTransform uiElement)
    {
        // UI要素の現在のアンカーポジションを取得
        Vector2 currentAnchorPos = uiElement.anchoredPosition;

        // Y軸方向にfloatAmountだけ移動し、元の位置に戻る
        FloatUITweener = uiElement.DOAnchorPosY(currentAnchorPos.y + floatAmountUI, duration)
            .SetLoops(-1, LoopType.Yoyo) // 無限ループ、Yoyoは往復動作
            .SetEase(Ease.InOutSine) // ふわふわとした動きに適したイージング
            .SetLink(uiElement.gameObject); // このTweenがUI要素にリンクされていることを保証
    }

    public void FloatFlameBar(GameObject flameBar, Vector3 moveDirection, float duration)
    {
        Vector3 originalPosition = flameBar.transform.localPosition;
        Vector3 targetPosition = originalPosition + moveDirection;

        // バーを移動させて元の位置に戻す
        Sequence mySequence = DOTween.Sequence();
        mySequence.Append(flameBar.transform.DOLocalMove(targetPosition, duration));
        mySequence.Append(flameBar.transform.DOLocalMove(originalPosition, duration));
        mySequence.SetLoops(-1, LoopType.Restart);
    }

    //大きくなったり小さくなったり
    public void InfoAnimation(Transform objT, Vector3 objScale)
    {
        Vector3 targetScale = objScale * 1.2f; // 1.2倍のスケールを計算

        InfoTweener = objT.DOScale(targetScale, duration)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine)
            .SetLink(objT.gameObject);
    }

    //ボス登場テキスト
    public void AnimateBossEntrance(GameObject bossText)
    {
        RectTransform bossTextT = bossText.GetComponent<RectTransform>();

        bossEntranceSequence = DOTween.Sequence();
        bossEntranceSequence.Append(bossTextT.DOAnchorPosX(-1400f, 0f).SetEase(Ease.OutQuad));
        bossEntranceSequence.SetDelay(0.8f);
        bossEntranceSequence.Append(bossTextT.DOAnchorPosX( -100f,bossTextMoveSpeed).SetEase(Ease.OutQuad));
        bossEntranceSequence.Append(bossTextT.DOAnchorPosX( 100f, bossTextIdleSpeed).SetEase(Ease.Linear));
        bossEntranceSequence.Append(bossTextT.DOAnchorPosX(1400f, bossTextMoveSpeed).SetEase(Ease.InQuad));
        bossEntranceSequence.Play();
    }

    //幻獣の心カウントアップ、カウントダウン
    public void CountUpText(int fromNum, int toNum, TextMeshProUGUI targetText)
    {
        DOTween.To(() => fromNum, x => targetText.text = x.ToString(), toNum, 2.0f);
    }
}