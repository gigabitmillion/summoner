using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HeartPanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private BGMManager bgmManager;
    private TweenManager tweenManager;
    private AdmobManager admobManager;

    [SerializeField] private GameObject[] summonedObj;
    [SerializeField] private TextMeshProUGUI[] summonedLvText;
    [SerializeField] private TextMeshProUGUI[] heartText;

    [SerializeField] private Button prestigeBtn;
    [SerializeField] private Button adBtn;
    [SerializeField] private GameObject parentObj;

    [SerializeField] private SummonedGenerator summonedGenerator;
    [SerializeField] private EnemyGenerator enemyGenerator;

    private List<int> summonedLvTemp;
    private List<int> summonedHeartTemp;

    private bool isPushed;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (bgmManager == null) bgmManager = BGMManager.Instance;
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (admobManager == null) admobManager = AdmobManager.Instance;

        saveLoadManager.SaveIsActiveHeartPanel(true);
        adBtn.gameObject.SetActive(!saveLoadManager.LoadIsFinishedHeartAd());

        bgmManager.StopBGM();
        CleanUpScene();
        soundManager.PlaySound(soundManager.fairy);

        isPushed = false;

        SetParameter();
    }

    private void CleanUpScene()
    {
        foreach (var summoned in summonedGenerator.allSummoned)
        {
            summoned.ReturnToPoolSummonObj();
        }

        foreach (var enemy in enemyGenerator.allEnemies)
        {
            Destroy(enemy);
        }

        enemyGenerator.StopGenerate();
    }

    private void SetParameter()
    {
        summonedLvTemp = new List<int>();
        summonedHeartTemp = new List<int>();

        for (int i = 0; i < saveLoadManager.openedSummon.Count ; i++) // 0‚©‚ç10‚Ü‚Å‚Ì11‚Â‚Ì—v‘f‚ðÝ’è
        {
            summonedObj[i].SetActive(saveLoadManager.LoadIfOpenedSummon(i));
            summonedLvTemp.Add(saveLoadManager.LoadSummonedLevel(i));
            int heart = summonedLvTemp[i] / 10;
            if (saveLoadManager.LoadIfOpenedSummon(i)) if (heart == 0) heart = 1; //Œ¶b‰ð•ú‚³‚ê‚Ä‚ê‚ÎÅ’áS‚P
            summonedHeartTemp.Add(heart);
            summonedLvText[i].text = summonedLvTemp[i].ToString();
            heartText[i].text = "0";
        }

        if (saveLoadManager.LoadIsFinishedHeartAd()) DoubleUpHeart(); 

        StartCoroutine(AnimateText());
    }

    private IEnumerator AnimateText()
    {
        yield return saveLoadManager.wait10;

        soundManager.PlaySound(soundManager.charge);

        for (int i = 0; i < saveLoadManager.openedSummon.Count; i++) // 0‚©‚ç10‚Ü‚Å‚Ì11‚Â‚Ì—v‘f‚ðÝ’è
        {
            tweenManager.CountUpText(summonedLvTemp[i], 0, summonedLvText[i]);
            tweenManager.CountUpText(0, summonedHeartTemp[i], heartText[i]);
        }
    }

    private void DoubleUpHeart()
    {
        soundManager.PlaySound(soundManager.fairy);

        for (int i = 0; i < saveLoadManager.openedSummon.Count; i++) // 0‚©‚ç10‚Ü‚Å‚Ì11‚Â‚Ì—v‘f‚ðÝ’è
        {
            summonedHeartTemp[i] = summonedHeartTemp[i] * 2;
            heartText[i].text = summonedHeartTemp[i].ToString();
        }
    }

    void Start()
    {
        prestigeBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            GoPrestige();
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
        for (int i = 0; i < saveLoadManager.openedSummon.Count; i++) // 0‚©‚ç10‚Ü‚Å‚Ì11‚Â‚Ì—v‘f‚ðÝ’è
        {
            saveLoadManager.AddSummonedHeart(i, (float)summonedHeartTemp[i]);
        }

        saveLoadManager.ExecutePrestige();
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
            saveLoadManager.SaveIsFinishedHeartAd(true);
            DoubleUpHeart();
            adBtn.gameObject.SetActive(false);
            isPushed = false;
        }
    }
}