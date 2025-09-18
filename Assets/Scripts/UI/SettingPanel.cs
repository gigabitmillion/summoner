using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingPanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private BGMManager bgmManager;
    private SoundManager soundManager;
    private ReviewRequest reviewRequest;

    [SerializeField] private GameObject creditPanel;

    [SerializeField] private Button closeBtn;
    //[SerializeField] private Toggle bgmToggle;
    //[SerializeField] private Toggle seToggle;
    //[SerializeField] private Toggle vibToggle;
    [SerializeField] private Button webBtn;
    [SerializeField] private Button snsBtn;
    [SerializeField] private Button reviewBtn;
    [SerializeField] private Button creditBtn;
    [SerializeField] private Button claimBtn;
    [SerializeField] private Button faqBtn;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider seSlider;

    [SerializeField] private GameObject parentObj;

    private void OnEnable()
    {
        if(saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;
        if(bgmManager==null) bgmManager = BGMManager.Instance;
        if(soundManager==null) soundManager = SoundManager.Instance;
        if(reviewRequest==null) reviewRequest = ReviewRequest.Instance;

        //bgmToggle.isOn = saveLoadManager.bgmOn;
        //seToggle.isOn = saveLoadManager.seOn;
        //vibToggle.isOn = saveLoadManager.vibOn;

        saveLoadManager.isActiveBonusPanel = 5;

        bgmSlider.value = saveLoadManager.bgmVolume;
        seSlider.value = saveLoadManager.seVolume;
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.SaveSetting();
            saveLoadManager.isActiveBonusPanel = 0;
            parentObj.SetActive(false);
        });


        /*
        bgmToggle.onValueChanged.AddListener(isOn =>
        {
            soundManager.PlaySound(soundManager.kachi);

            if (isOn)
            {
                saveLoadManager.bgmOn = true;
                int lv = saveLoadManager.LoadEnemyLvMax();
                if (lv % 10 == 0 && lv % 50 != 0) bgmManager.PlayBGM(bgmManager.retroBattle);
                else if (lv % 50 == 0) bgmManager.PlayBGM(bgmManager.battleField);
                else if (lv % 10 == 1) bgmManager.PlayBGM(bgmManager.lostPlace);
                else bgmManager.CheckAndPlayBGM(bgmManager.lostPlace);
            }
            else
            {
                saveLoadManager.bgmOn = false;
                bgmManager.StopBGM();
            }
        });

        seToggle.onValueChanged.AddListener(isOn =>
        {
            soundManager.PlaySound(soundManager.kachi);

            if (isOn) saveLoadManager.seOn = true;
            else saveLoadManager.seOn = false;
        });

        vibToggle.onValueChanged.AddListener(isOn =>
        {
            soundManager.PlaySound(soundManager.kachi);

            if (isOn) saveLoadManager.vibOn = true;
            else saveLoadManager.vibOn = false;
        });
        */

        webBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
#if UNITY_ANDROID
            Application.OpenURL("https://play.google.com/store/apps/dev?id=8895619426552086233&hl=ja");
#elif UNITY_IOS
            Application.OpenURL("https://apps.apple.com/jp/developer/naoki-hashimoto/id1689052682");
#else
            Application.OpenURL("https://gigabit.stars.ne.jp/");
#endif
            //Application.OpenURL("http://gigabit.stars.ne.jp/");
        });

        snsBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            Application.OpenURL("https://twitter.com/gigabit_million");
        });

        reviewBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            reviewRequest.SendReviewRequest();
        });

        creditBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            creditPanel.SetActive(true);
            parentObj.SetActive(false);
        });

        claimBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            Application.OpenURL("https://docs.google.com/forms/d/e/1FAIpQLSfMSQCyUi4Qzm_kGFmsnV8V0lUp1stLOeVSd72AaoTcAHACiQ/viewform?usp=sf_link");
        });

        faqBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            Application.OpenURL("https://gigabit.stars.ne.jp/note_kimagure.html");
        });

        bgmSlider.onValueChanged.AddListener((value) =>
        {
            saveLoadManager.bgmVolume = value;
            bgmManager.BGMSliderOnValueChange(value); // BGMManager内でAudioSourceのボリュームを設定するメソッド
        });

        seSlider.onValueChanged.AddListener((value) =>
        {
            saveLoadManager.seVolume = value;
            soundManager.SESliderOnValueChange(value); // SoundManager内でAudioSourceのボリュームを設定するメソッド
        });
    }
}
