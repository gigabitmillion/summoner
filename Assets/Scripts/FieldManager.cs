using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FieldManager : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;

    [SerializeField] private SpriteRenderer fieldRenderer; // SpriteRendererコンポーネント
    [SerializeField] private Sprite[] bgSprites; // 背景のスプライト配列

    private Transform thisT;
    private Vector3 startPosition;

    public const float scrollSpeed = 0.05f; // スクロール速度
    private const float scrollTime = 60f; // スクロールしてから元の位置に戻るまでの時間（秒）

    private void Start()
    {
        saveLoadManager = SaveLoadManager.Instance;

        thisT = this.gameObject.transform;

        startPosition = thisT.position;
        //startPosition = Field.transform.position;

        UpdateBackground();
        StartCoroutine(ScrollBackground());
    }

    private void UpdateBackground()
    {
        int bgArrayLength = bgSprites.Length; // 背景配列の長さ
        int enemylevelmax = saveLoadManager.LoadEnemyLvMax();

        // 10レベルごとに背景を更新(-1することでレベル11から背景が変わる)
        // bgArrayLength で割った余りを使って、enemylevelmaxがbgArrayLengthを超えるとループするようにする
        int bgIndex = ((enemylevelmax - 1) / 10) % bgArrayLength;

        fieldRenderer.sprite = bgSprites[bgIndex];
    }

    private IEnumerator ScrollBackground()
    {
        float elapsedTime = 0f;

        while (true)
        {
            // 経過時間が指定時間を超えたら元の位置に戻す
            if (elapsedTime >= scrollTime)
            {
                thisT.position = startPosition;
                elapsedTime = 0f; // 経過時間をリセット
            }

            // 経過時間を更新
            elapsedTime += Time.deltaTime;

            // 背景をスクロールさせる
            thisT.position -= new Vector3(scrollSpeed * Time.deltaTime, 0, 0);

            yield return null; // 次のフレームまで待機
        }
    }
}
