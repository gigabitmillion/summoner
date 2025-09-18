using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollView3 : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;

    public ScrollRect scrollRect;
    public const int scrollViewIndex = 3; // このスクロールビューのインデックス

    void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;

        // アクティブになったとき、スクロール位置を読み込む
        StartCoroutine(RestoreScrollPosition());
    }

    IEnumerator RestoreScrollPosition()
    {
        // コンテンツが更新されるのを待つ
        yield return new WaitForEndOfFrame();

        float contentHeight = scrollRect.content.sizeDelta.y;
        float viewportHeight = scrollRect.viewport.rect.height;
        Vector2 savedPosition = saveLoadManager.LoadScrollPosition(scrollViewIndex);

        if (savedPosition != new Vector2(0, 1))
        {
            float newTopDistance = savedPosition.y * (contentHeight - viewportHeight);

            scrollRect.normalizedPosition = new Vector2(0, newTopDistance / contentHeight);
        }
    }

    public void SaveScrollPosition()
    {
        float contentHeight = scrollRect.content.sizeDelta.y;
        float viewportHeight = scrollRect.viewport.rect.height;
        float currentTopDistance = contentHeight * scrollRect.normalizedPosition.y;
        float normalizedTopDistance = (contentHeight - viewportHeight > 0) ? currentTopDistance / (contentHeight - viewportHeight) : 0;

        saveLoadManager.SaveScrollPosition(scrollViewIndex, new Vector2(0, normalizedTopDistance));
    }

    void OnDisable()
    {
        // 非アクティブになるとき、スクロール位置を保存する
        SaveScrollPosition();
    }
}
