using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Fairy : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;

    [SerializeField] private Button fairyBtn;
    [SerializeField] private GameObject reloadObj;
    [SerializeField] private Image reloadCircle;
    [SerializeField] private TextMeshProUGUI reloadTimeText;
    [SerializeField] private GameObject fairyPanel;

    [SerializeField] private GameObject[] fairyImages;

    private float lastUpdateTime = 0f;
    private readonly int maxCountdownTime = 600; // 10分を秒単位に変換

    private bool isOpenedFairy;
    private bool isLoadingFairy;
    private bool isPushed;

    void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;

        isLoadingFairy = saveLoadManager.LoadIsLoadingFairy();

        //フェアリーコールを解放しているか
        if (CheckIfOpenedFairy()) ActivateFairy();
        else OffFairy();

        UpdateFairyFashionImage();
    }

    private void Start()
    {
        fairyBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            PushFairy();
        });
    }

    private void PushFairy()
    {
        soundManager.PlaySound(soundManager.fairy);
        SetLoadingFairyTime(); //リキャストのローディング開始
        isPushed = false;
        fairyPanel.SetActive(true);
    }

    private bool CheckIfOpenedFairy()
    {
        isOpenedFairy = saveLoadManager.LoadFairyCallLv() > 0; //フェアリーコールが解放されているか

        //if (isOpenedFairy == false) isOpenedFairy = saveLoadManager.LoadIfOpenedFastFairy(); //イベント いきなりフェアリー解放チェック

        return isOpenedFairy;
    }

    public void ActivateFairy()
    {
        if (isLoadingFairy) //ローディングtrueならローディングセット
        {
            fairyBtn.gameObject.SetActive(false);
            reloadObj.SetActive(true);
        }
        else //ローディング中でなければフェアリーボタン表示
        {
            fairyBtn.gameObject.SetActive(true);
            reloadObj.SetActive(false);
        }
    }

    private void OffFairy()
    {
        this.gameObject.SetActive(false);
    }

    public void SetLoadingFairyTime()
    {
        var startTime = DateTime.UtcNow;
        var endTime = startTime.AddMinutes(10);
        saveLoadManager.SaveEndTimeLoadingFairy(endTime);
        saveLoadManager.SaveIsLoadingFairy(true);
        isLoadingFairy = true;
        ActivateFairy();
    }

    void Update()
    {
        if (isLoadingFairy == false || isOpenedFairy == false) return; //ローディング中でない or フェアリーコールが解放されていなければreturn

        if (Time.time - lastUpdateTime < 1f) return; // 1秒ごとに処理を実行
        lastUpdateTime = Time.time;

        var currentTime = DateTime.UtcNow;
        var endTime = saveLoadManager.LoadEndTimeLoadingFairy();

        if (currentTime >= endTime)
        {
            // カウントダウン終了
            fairyBtn.gameObject.SetActive(true);
            reloadObj.SetActive(false);
            saveLoadManager.SaveIsLoadingFairy(false);
            isLoadingFairy = false;
        }
        else
        {
            // カウントダウン中
            var remainingTime = endTime - currentTime;
            var seconds = (int)remainingTime.TotalSeconds;
            reloadTimeText.text = $"{seconds}秒";
            reloadCircle.fillAmount = (float)seconds / maxCountdownTime; // reloadCircleのfillAmountを更新
        }
    }

    private void UpdateFairyFashionImage()
    {
        for (int i = 0; i < fairyImages.Length; i++)
        {
            fairyImages[i].SetActive(saveLoadManager.LoadFairyFashionIndex() == i);
        }
    }

    public void InitializeFairyFashion()
    {
        UpdateFairyFashionImage();
    }
}
