using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_IOS //iOS用
using UnityEngine.iOS;
#elif UNITY_ANDROID //Android用
using Google.Play.Review;
#endif

public class ReviewRequest : MonoBehaviour
{
    public static ReviewRequest Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
    }

    public void SendReviewRequest()
    {
#if UNITY_IOS //iOS用
Device.RequestStoreReview();
#elif UNITY_ANDROID //Android用
        Application.OpenURL("https://play.google.com/store/apps/details?id=com.gigabit.WhimSummon");
        //Application.OpenURL("https://play.google.com/store/apps/dev?id=8895619426552086233&hl=ja");
        //StartCoroutine(ShowReviewCoroutine());
#endif
    }

#if UNITY_ANDROID //Android用
    //レビュー依頼を表示
    private IEnumerator ShowReviewCoroutine()
    {
        var reviewManager = new ReviewManager();
        var requestFlowOperation = reviewManager.RequestReviewFlow();
        yield return requestFlowOperation;

        if (requestFlowOperation.Error != ReviewErrorCode.NoError)
        {// エラーの場合はここで止まる
            Debug.LogError($"レビュー依頼エラー {requestFlowOperation.Error}");
            yield break;
        }
        var playReviewInfo = requestFlowOperation.GetResult();
        var launchFlowOperation = reviewManager.LaunchReviewFlow(playReviewInfo);
        yield return launchFlowOperation;

        if (launchFlowOperation.Error != ReviewErrorCode.NoError)
        {// エラーの場合はここで止まる
            Debug.LogError($"レビュー依頼エラー {requestFlowOperation.Error}");
            yield break;
        }
    }
#endif

}