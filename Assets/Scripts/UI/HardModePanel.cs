using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HardModePanel : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private AdmobManager admobManager;

    [SerializeField] private Button goBtn;
    [SerializeField] private Button closeBtn;
    [SerializeField] private Button adBtn;

    [SerializeField] private GameObject parentObj;

    //Ad
    [SerializeField] private TextMeshProUGUI errorAdText;

    private bool isFinishedDailyFree;
    private bool isPushed;

    private void OnEnable()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (admobManager == null) admobManager = AdmobManager.Instance;

        saveLoadManager.ifActiveHardModePanel = true;

        // 今日デイリー無料突入を終了したかどうかを確認
        isFinishedDailyFree = CheckIfFinishedDailyFree();

        adBtn.gameObject.SetActive(isFinishedDailyFree);
        goBtn.gameObject.SetActive(!isFinishedDailyFree);

        //errorAdText.gameObject.SetActive(false);

        isPushed = false;
    }

    void Start()
    {
        goBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            GoNext();
        });

        closeBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.ifActiveHardModePanel = false;
            parentObj.SetActive(false);
        });

        adBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            GoToAd();
        });
    }

    private void GoNext()
    {
        saveLoadManager.ifActiveHardModePanel = false;
        saveLoadManager.SaveLastGoHardModeDay();
        saveLoadManager.SaveIsHardMode(true);
        gameManager.ReloadSceneShort();
        gameManager.SetIsOpeningPanel(false);
        parentObj.SetActive(false);
    }

    private void GoToAd()
    {
        gameManager.SetIsPlayingAd(true);
        admobManager.OnReward();
    }

    private void Update()
    {
        if (isPushed == false) return;

        if (saveLoadManager.isErrorReword)
        {
            saveLoadManager.isErrorReword = false;
            errorAdText.gameObject.SetActive(true);
            gameManager.SetIsPlayingAd(false);
            isPushed = false;
        }

        if (saveLoadManager.isFinishedReword)
        {
            saveLoadManager.isFinishedReword = false;
            GoNext();
            adBtn.gameObject.SetActive(false);
            gameManager.SetIsPlayingAd(false);
            isPushed = false;
        }
    }

    public bool CheckIfFinishedDailyFree()
    {
        DateTime today = DateTime.UtcNow.Date; // 現在の日付（時間部分は無視）
        DateTime lastGoDay = saveLoadManager.LoadLastGoHardModeDay().Date; // 最後にHardModeに突入した日付（時間部分は無視）
        return today == lastGoDay;
    }
}