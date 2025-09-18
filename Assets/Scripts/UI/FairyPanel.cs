using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FairyPanel : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private ParamCalculator paramCalculator;
    private NumConverter numConverter;
    private AdmobManager admobManager;

    [SerializeField] private Fairy fairy;

    [SerializeField] private Button getBtn;
    [SerializeField] private Button adBtn;

    [SerializeField] private GameObject parentObj;
    [SerializeField] private TextMeshProUGUI coinText1;
    [SerializeField] private TextMeshProUGUI coinText2;
    [SerializeField] private TextMeshProUGUI eventBonusText;
    [SerializeField] private GameObject offlineTextBase;
    [SerializeField] private TextMeshProUGUI getJewelText;

    [SerializeField] private GameObject getJewelPanelObj;

    [SerializeField] private Button fairyBtn;
    [SerializeField] private GameObject[] fairyImages;

    private double fairyBonus;
    private double offlineBonus;
    private double bonus;
    private int eventBonus;
    private int jewelDropRate;
    private bool isGetJewel;

    private bool isPushed;

    private void OnEnable()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;
        if (numConverter == null) numConverter = NumConverter.Instance;
        if (admobManager == null) admobManager = AdmobManager.Instance;

        saveLoadManager.isActiveBonusPanel = 1;
        gameManager.isOpeningPanel = true;

        if(saveLoadManager.isFinishedFairyAd)
        {
            adBtn.gameObject.SetActive(false);
            fairyBonus = saveLoadManager.fairyBonus;
            offlineBonus = saveLoadManager.offlineBonus;
            //eventBonus = saveLoadManager.eventBonus;
            isGetJewel = saveLoadManager.isGetJewel;
        }
        else
        {
            adBtn.gameObject.SetActive(true);
            SetParameter();
        }

        isPushed = false;

        UpdateFairyFashionImage();
        UpdateUI();
    }

    void Start()
    {
        getBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            GoNext();
        });

        adBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            GoToAd();
        });

        fairyBtn.onClick.AddListener(() =>
        {
            if (saveLoadManager.LoadIfOpenedfairyFashionChoco() == false) return;
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.fairy);
            int index = saveLoadManager.LoadFairyFashionIndex();

            if (index == 0)
            {
                if (saveLoadManager.LoadIfOpenedfairyFashionChoco()) index = 1;
                else if (saveLoadManager.LoadFairyFashionPareoLv() == 1) index = 2;
                else index = 0;
            }
            else if (index == 1)
            {
                if (saveLoadManager.LoadFairyFashionPareoLv() == 1) index = 2;
                else index = 0;
            }
            else //index = 2
            {
                index = 0;
            }
            //index++;
            //if (index == 2) index = 0;

            saveLoadManager.SaveFairyFashionIndex(index);
            UpdateFairyFashionImage();
            isPushed = false;
        });
    }

    private void GoNext()
    {
        soundManager.PlaySound(soundManager.fairy);
        bonus = fairyBonus + offlineBonus;
        saveLoadManager.SaveAddCoin(bonus);
        saveLoadManager.SaveHasClaimedOfflineBonus(true);
        //saveLoadManager.SaveAddChoco(eventBonus);
        saveLoadManager.isActiveBonusPanel = 0;
        saveLoadManager.isFinishedFairyAd = false;

        if (isGetJewel) getJewelPanelObj.SetActive(true);

        gameManager.isOpeningPanel = false;
        parentObj.SetActive(false);
    }

    private void GoToAd()
    {
        admobManager.OnReward();
    }

    private void Update()
    {
        if (isPushed==false) return;

        if (saveLoadManager.isErrorReword)
        {
            saveLoadManager.isErrorReword = false;
            isPushed = false;
        }

        if (saveLoadManager.isFinishedReword)
        {
            saveLoadManager.isFinishedReword = false;
            AddBonus();
            adBtn.gameObject.SetActive(false);
            isPushed = false;
        }
    }

    private void AddBonus()
    {
        fairyBonus = fairyBonus * 3;
        offlineBonus = offlineBonus * 3;
        //eventBonus = eventBonus * 3;
        isGetJewel = UnityEngine.Random.Range(0, 100) < jewelDropRate;

        saveLoadManager.fairyBonus = fairyBonus;
        saveLoadManager.offlineBonus = offlineBonus;
        //saveLoadManager.eventBonus = eventBonus;
        saveLoadManager.isGetJewel = isGetJewel;

        UpdateUI();
    }

    private void SetParameter()
    {
        fairyBonus = paramCalculator.FetchFairyBonus();　//ラピスラズリの効果が乗ったボーナス
        if (fairyBonus < 1000) fairyBonus = 1000;
        jewelDropRate = paramCalculator.FetchFairyJewelDropRate(); //ダイヤモンドの効果が乗った魔石取得確率
        //eventBonus = 1; //イベントボーナス（チョコ）デフォルトは1個
        CalculateOfflineBonus();
    }

    private void CalculateOfflineBonus()
    {
        DateTime lastOnline = saveLoadManager.LoadLastDateTime();
        TimeSpan offlineDuration = DateTime.UtcNow - lastOnline;

        if (offlineDuration.TotalHours > 24)
        {
            offlineBonus = paramCalculator.FetchOfflineBonus();
        }
        else
        {
            double maxBonus = paramCalculator.FetchOfflineBonus();
            double hourFraction = Math.Min(offlineDuration.TotalHours, 24) / 24;
            offlineBonus = maxBonus * hourFraction;
        }
    }

    private void UpdateUI()
    {
        soundManager.PlaySound(soundManager.fairy);
        coinText1.text = numConverter.ConvertFormatJpnNumTextTopDigitPlus(fairyBonus);

        if (saveLoadManager.LoadHasClaimedOfflineBonus() || offlineBonus < 1)
        {
            offlineBonus = 0;
            offlineTextBase.SetActive(false);
        }
        else
        {
            coinText2.text = numConverter.ConvertFormatJpnNumTextTopDigitPlus(offlineBonus);
        }

        eventBonusText.text = eventBonus.ToString();

        if(saveLoadManager.languageJpn)
        {
            if (isGetJewel) getJewelText.text = $"魔石獲得！";
            else getJewelText.text = $"現在の魔石獲得確率:+{jewelDropRate}%";
        }
        else
        {
            if (isGetJewel) getJewelText.text = $"Get Jewel！";
            else getJewelText.text = $"current jewel drop rate:+{jewelDropRate}%";
        }
    }

    private void UpdateFairyFashionImage()
    {
        for (int i = 0; i < fairyImages.Length; i++)
        {
            fairyImages[i].SetActive(saveLoadManager.LoadFairyFashionIndex() == i);
        }
    }

}