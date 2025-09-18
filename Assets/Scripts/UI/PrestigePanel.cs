using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PrestigePanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private AdmobManager admobManager;


    [SerializeField] private Button prestigeBtn;
    [SerializeField] private Button adBtn;
    [SerializeField] private Button closeBtn;
    [SerializeField] private GameObject parentObj;

    [SerializeField] private GameObject getJewelPanel;
    [SerializeField] private GameObject heartPanel;

    private bool isPushed;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (admobManager == null) admobManager = AdmobManager.Instance;

        saveLoadManager.isActiveBonusPanel = 7;

        adBtn.gameObject.SetActive(!saveLoadManager.isFinishedPrestigeJewelAd);

        isPushed = false;
    }

    void Start()
    {
        prestigeBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveBonusPanel = 0;
            GoPrestige();
        });

        closeBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveBonusPanel = 0;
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

    private void GoPrestige()
    {
        CleanUpObj();
        heartPanel.SetActive(true);
        parentObj.SetActive(false);
    }

    private void CleanUpObj()
    {

    }

    private void GoToAd()
    {
        admobManager.OnReward();
    }

    private void Update()
    {
        if (isPushed == false) return;

        if (saveLoadManager.isErrorReword)
        {
            saveLoadManager.isErrorReword = false;
            isPushed = false;
        }

        if (saveLoadManager.isFinishedReword)
        {
            saveLoadManager.isFinishedReword = false;
            saveLoadManager.isFinishedPrestigeJewelAd = true;
            saveLoadManager.isPrestigeJewel = true;
            getJewelPanel.SetActive(true);
            adBtn.gameObject.SetActive(false);
            isPushed = false;
        }
    }
}