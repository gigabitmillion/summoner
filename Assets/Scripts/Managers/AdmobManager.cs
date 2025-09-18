using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdmobManager : MonoBehaviour
{
    public static AdmobManager Instance { get; private set; }

    SaveLoadManager saveLoadManager;

    /// <summary>
    /// アドモブのクラス
    /// </summary>
    private AdmobLibrary _admobLibrary;

    private bool calledReword; //Rewordが付与された監視用フラグ

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
    }

    void Start()
    {
        if (saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;

        if (_admobLibrary == null)
        {
            _admobLibrary = new AdmobLibrary();
            _admobLibrary.FirstSetting();
        }

        //Admobバナー作成
        OnBanner();

        //インタースティシャルの読み込み
        //PreLoadInterstitial();
        //saveLoadManager.isFinishedInterstitial = false;

        //Rewordの事前読み込み
        PreReward();

        //リワードの返り
        _admobLibrary.OnReward += (double value) =>
        {
            calledReword = true;
        };
    }

    //Reword発火の監視
    private void Update()
    {
        if(_admobLibrary==null) _admobLibrary = new AdmobLibrary();

        /*
        if (_admobLibrary.closedInterstititalAd)
        {
            _admobLibrary.closedInterstititalAd = false;
            saveLoadManager.ResetAdCount();
            saveLoadManager.isFinishedInterstitial = true; //XXXが監視
        }

        if (_admobLibrary.errorInterstititalAd)
        {
            _admobLibrary.errorInterstititalAd = false;
            saveLoadManager.isFinishedInterstitial = true; //XXXが監視
        }
        */

        if (calledReword && _admobLibrary.closedRewordAD)
        {
            calledReword = false;
            _admobLibrary.closedRewordAD = false;
            saveLoadManager.isFinishedReword = true; //GetJewelPanelが監視
        }

        if (_admobLibrary.errorRewordAD)
        {
            _admobLibrary.errorRewordAD = false;
            saveLoadManager.isErrorReword = true; //GetJewelPanelが監視
        }
    }

    //バナー　　　終始出しっぱなし
    public void OnBanner() 
    {
        //Admobバナー作成
        _admobLibrary.RequestBanner(GoogleMobileAds.Api.AdSize.Banner, GoogleMobileAds.Api.AdPosition.Bottom);
    }
    public void OffBanner()
    {
        //バナー削除
        _admobLibrary.DestroyBanner();
    }
    public void PreLoadInterstitial()
    {
        _admobLibrary.InitInterstitial();
    }

    //インタースティシャル　特定のチャットからタイトルへ戻る時
    public void OnInterstitial() 
    {
        _admobLibrary.PlayInterstitial();
    }
    public void OffInterstitial()
    {
        _admobLibrary.DestroyInterstitial();
    }

    //リワード報酬　タイトルで読み込み、報酬獲得時に広告ロード
    public void PreReward()
    {
        _admobLibrary.LoadReward();
    }

    //リワード報酬　AdPanelのステージ解放ボタン押下時
    public void OnReward()
    {
        _admobLibrary.ShowReward();
    }

    public void CheckAdCount()
    {
        //saveLoadManager.SaveAdCount();
        StartCoroutine(BranchAdCount());
    }

    private IEnumerator BranchAdCount()
    {
        yield return saveLoadManager.wait1;

        if (saveLoadManager.adCount >= 3)
        {
            OnInterstitial();
        }
        else
        {
            saveLoadManager.isFinishedInterstitial = true;
        }
    }

    public void OffReword()
    {
        //リワード削除
        _admobLibrary.DestroyReward();
    }
}
