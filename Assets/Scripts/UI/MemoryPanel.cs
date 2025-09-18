using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class MemoryPanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private NumConverter numConverter;
    private FirebaseManager firebaseManager;

    [SerializeField] private Fairy fairy;

    [SerializeField] private Button closeBtn;
    [SerializeField] private Button shareBtn;

    [SerializeField] private GameObject parentObj;

    [SerializeField] private TextMeshProUGUI highScoreEnemyLvTxt;
    [SerializeField] private TextMeshProUGUI highScoreSkipTxt;
    [SerializeField] private TextMeshProUGUI highScoreSkipTxt2;
    [SerializeField] private TextMeshProUGUI highScoreSkipTxt3;
    [SerializeField] private TextMeshProUGUI highScoreEnemyLvHardTxt;
    [SerializeField] private TextMeshProUGUI highScoreSkipHardTxt;
    [SerializeField] private TextMeshProUGUI highScoreSkipHardTxt2;
    [SerializeField] private TextMeshProUGUI highScoreSkipHardTxt3;
    [SerializeField] private TextMeshProUGUI highScoreCoinTxt;
    [SerializeField] private TextMeshProUGUI highScoreDamageTxt;
    [SerializeField] private TextMeshProUGUI prestigeCountTxt;
    [SerializeField] private TextMeshProUGUI jewelAllLvTxt;
    [SerializeField] private TextMeshProUGUI crystalSumTxt;
    [SerializeField] private TextMeshProUGUI chocoSumTxt;
    [SerializeField] private GameObject legacyMark;

    [SerializeField] private TextMeshProUGUI[] jewelLvTxt;
    [SerializeField] private TextMeshProUGUI[] jewelLvTxt2;
    [SerializeField] private GameObject[] summonImages;
    [SerializeField] private TextMeshProUGUI[] heartLvTxt;
    [SerializeField] private GameObject heartArea;

    [SerializeField] private Button fairyBtn;
    [SerializeField] private GameObject[] fairyImages;

    [SerializeField] private Button[] rankingBtns;
    [SerializeField] private GameObject rankingPanelObj;
    [SerializeField] private RankingPanel2 rankingPanel2;

    private bool isPushed;

    private void OnEnable()
    {
        if(saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;
        if(soundManager==null) soundManager = SoundManager.Instance;
        if (numConverter == null) numConverter = NumConverter.Instance;
        if (firebaseManager == null) firebaseManager = FirebaseManager.Instance;

        saveLoadManager.isActiveBonusPanel = 4;

        //幻獣の心の表示操作
        if (saveLoadManager.LoadPrestigeCount() == 0)
        {
            heartArea.SetActive(false);
        }
        else
        {
            heartArea.SetActive(true);

            for (int i = 0; i <summonImages.Length; i++)
            {
                summonImages[i].SetActive(saveLoadManager.LoadSummonedHeart(i)>0);
            }

            for (int i = 0; i < heartLvTxt.Length; i++)
            {
                float heart = saveLoadManager.LoadSummonedHeart(i);
                if (heart > 999.99)
                {
                    heartLvTxt[i].text = "MAX";
                }
                else
                {
                    heartLvTxt[i].text = $"{(int)Math.Round(heart * 100)}";
                }
            }

            //UpdateFairyFashionImage();
        }

        UpdateFairyFashionImage();

        //レガシーマークの表示操作
        legacyMark.SetActive(saveLoadManager.LoadIsLegacy());

        highScoreEnemyLvTxt.text = saveLoadManager.LoadEnemyLvMaxHighScore().ToString();
        highScoreSkipTxt.text = saveLoadManager.LoadSkipHighScore().ToString();
        highScoreSkipTxt2.text = saveLoadManager.LoadSkipHighScore2().ToString();
        highScoreSkipTxt3.text = saveLoadManager.LoadSkipHighScore3().ToString();

        if(saveLoadManager.LoadIfUnlockedHardMode())
        {
            highScoreEnemyLvHardTxt.text = saveLoadManager.LoadEnemyLvMaxHighScoreHard().ToString();
            highScoreSkipHardTxt.text = saveLoadManager.LoadSkipHighScoreHard().ToString();
            highScoreSkipHardTxt2.text = saveLoadManager.LoadSkipHighScore2Hard().ToString();
            highScoreSkipHardTxt3.text = saveLoadManager.LoadSkipHighScore3Hard().ToString();
        }
        else
        {
            highScoreEnemyLvHardTxt.text = "未開放";
            highScoreSkipHardTxt.gameObject.SetActive(false);
            highScoreSkipHardTxt2.gameObject.SetActive(false);
            highScoreSkipHardTxt3.gameObject.SetActive(false);
            rankingBtns[1].gameObject.SetActive(false);
        }

        highScoreCoinTxt.text = $"{numConverter.ConvertFormatJpnNumTextTopDigitPlus(saveLoadManager.LoadCoinHighScore())}";
        highScoreDamageTxt.text = $"{numConverter.ConvertFormatJpnNumTextTopDigitPlus(saveLoadManager.LoadDamageHighScore())}";
        prestigeCountTxt.text = saveLoadManager.LoadPrestigeCount().ToString();
        crystalSumTxt.text = saveLoadManager.LoadCrystalSum().ToString();
        chocoSumTxt.text = saveLoadManager.LoadChocoSum().ToString();

        //ジュエルレベルのテキスト表示
        int totalJewelLevel = 0;
        for (int i = 0; i < jewelLvTxt.Length; i++)
        {
            int lv = saveLoadManager.LoadJewelLevel(i);

            if (lv >= saveLoadManager.jewelMaxLv[i]) jewelLvTxt[i].text = "MAX";
            else jewelLvTxt[i].text = $"{lv}";

            totalJewelLevel += lv;
        }

        for (int i = 0; i < jewelLvTxt2.Length; i++)
        {
            int index = i + jewelLvTxt.Length;
            int lv = saveLoadManager.LoadJewelLevel(index);

            if (lv >= saveLoadManager.jewelMaxLv[index]) jewelLvTxt2[i].text = "MAX";
            else jewelLvTxt2[i].text = $"{lv}";

            totalJewelLevel += lv;
        }

        jewelAllLvTxt.text = totalJewelLevel.ToString();

        firebaseManager.GetUserID();
        firebaseManager.UploadToFirestore();
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveBonusPanel = 0;
            fairy.InitializeFairyFashion();
            parentObj.SetActive(false);
        });

        shareBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            StartCoroutine(TakeScreenshotAndSave());
        });

        fairyBtn.onClick.AddListener(() =>
        {
            if (saveLoadManager.LoadIfOpenedfairyFashionChoco() == false && saveLoadManager.LoadFairyFashionPareoLv()==0) return;
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.fairy);
            int index = saveLoadManager.LoadFairyFashionIndex();

            if(index==0)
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

            saveLoadManager.SaveFairyFashionIndex(index);
            UpdateFairyFashionImage();
            isPushed = false;
        });

        for (int i = 0; i < rankingBtns.Length; i++)
        {
            int index = i; // Important: create a local copy of the index for the lambda capture
            rankingBtns[i].onClick.AddListener(() => PushRankingBtns(index));
        }
    }

    private void PushRankingBtns(int index)
    {
        rankingPanelObj.SetActive(true);
        rankingPanel2.InitializeRankingPanel(index);
    }

    private IEnumerator TakeScreenshotAndSave()
    {
        yield return new WaitForEndOfFrame();
        Texture2D screenImage = new Texture2D(Screen.width, Screen.height);

        //Get Image from screen
        screenImage.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenImage.Apply();

        //Convert to png
        byte[] imageBytes = screenImage.EncodeToPNG();
        string img_name = "ScreenShot.png";
        string destination_path = Application.persistentDataPath + "/" + img_name; ;
        System.IO.File.WriteAllBytes(destination_path, imageBytes);

        //Call Share Function
        shareScreenshot(destination_path);
    }

    private void shareScreenshot(string path)
    {
        SunShineNativeShare.instance.ShareSingleFile(path, SunShineNativeShare.TYPE_IMAGE, "#きまぐれ幻獣 \n Android:https://play.google.com/store/apps/details?id=com.gigabit.WhimSummon \n iOS:https://apps.apple.com/us/app/whim-beast-summoner-idle-game/id6474344642", "きまぐれ幻獣");
    }

    private void UpdateFairyFashionImage()
    {
        for (int i = 0; i < fairyImages.Length; i++)
        {
            fairyImages[i].SetActive(saveLoadManager.LoadFairyFashionIndex() == i);
        }
    }
}
