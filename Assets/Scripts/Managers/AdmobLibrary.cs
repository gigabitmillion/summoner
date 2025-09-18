using GoogleMobileAds.Api;
using System;
using System.Globalization;
using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// adMobを使用するためのクラス
/// </summary>
public class AdmobLibrary
{
	private BannerView _bannerView;
	private InterstitialAd _interstitialAd;
	private RewardedAd _rewardedAd;
	public Action<double> OnReward;

	public bool closedInterstititalAd; //インタースティシャル広告が正常に閉じられた監視フラグ
	public bool errorInterstititalAd; //インタースティシャル広告がエラーした監視フラグ
	public bool closedRewordAD; //Reword広告が正常に閉じられた監視フラグ
	public bool errorRewordAD;  //Reword広告がエラーした監視フラグ

	/// <summary>
	/// 初回に呼ぶ
	/// </summary>
	public void FirstSetting()
	{
		//13歳以下を対象と「する」場合はfalse
		RequestConfiguration request = new RequestConfiguration
		{
			TagForChildDirectedTreatment = TagForChildDirectedTreatment.False
		};
		MobileAds.SetRequestConfiguration(request);

		MobileAds.Initialize((InitializationStatus initStatus) =>
		{
			InitInterstitial();  //MobileAds SDKのイニシャライズで呼ばれるコールバック
		});
	}

	/// <summary>
	/// バナー広告を生成
	/// </summary>
	/// <param name="size"></param>
	/// <param name="position"></param>
	public void RequestBanner(AdSize size, AdPosition position)
	{
		//本番ID
		#if UNITY_ANDROID
				string adUnitId = "ca-app-pub-7077474870362633/5401487609";
#elif UNITY_IOS
				string adUnitId = "ca-app-pub-7077474870362633/9885573818";
#else
				string adUnitId = "unexpected_platform";
#endif

		/*
		//テストID
#if UNITY_ANDROID
		string adUnitId = "ca-app-pub-3940256099942544/6300978111";
#elif UNITY_IOS
		string adUnitId = "ca-app-pub-3940256099942544/2934735716";
#else
		string adUnitId = "unexpected_platform";
#endif
		*/
		/*
		int x = 50; // X座標（画面の左端からの距離）
		int y = 40; // Y座標（画面の上端からの距離）
		//this._bannerView = new BannerView(adUnitId, size, x, y);
		*/


		// Create a 320x50 banner at the top of the screen.
		//this._bannerView = new BannerView(adUnitId, size, position); //positionにはGoogleMobileAds.Api.AdPosition.Topが渡される

		// アダプティブバナーのサイズを指定
		AdSize adSize = AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth);
		this._bannerView = new BannerView(adUnitId, adSize, position);

		// Create an empty ad request.
		AdRequest request = new AdRequest();

		this._bannerView.LoadAd(request);　//バナーの読み込み
	}

	/// <summary>
	/// バナー広告削除
	/// </summary>
	public void DestroyBanner()
	{
		if (this._bannerView != null)
		{
			_bannerView.Destroy();
		}
	}

	/// <summary>
	/// インタースティシャル読み込み
	/// </summary>
	public void InitInterstitial()
	{
		// 本番ID
#if UNITY_ANDROID
		string adUnitId = "ca-app-pub-7077474870362633/1147343988";
#elif UNITY_IOS
        string adUnitId = "ca-app-pub-7077474870362633/9156899787";
#else
        string adUnitId = "unexpected_platform";
#endif

		/*
		//テストID
#if UNITY_ANDROID
		string adUnitId = "ca-app-pub-3940256099942544/1033173712";
#elif UNITY_IOS
        string adUnitId = "ca-app-pub-3940256099942544/5135589807";
#else
        string adUnitId = "unexpected_platform";
#endif
		*/
		// Initialize an InterstitialAd.

		var adRequest = new AdRequest
		{
			Keywords = new HashSet<string> { "unity-admob-sample" }
		};

		if (_interstitialAd != null) //古いインタースティシャルアドが残っていたらDestroy
		{
			_interstitialAd.Destroy();
			_interstitialAd = null;
		}

		//インタースティシャル広告の読み込み
		InterstitialAd.Load(adUnitId, adRequest,
			(InterstitialAd ad, LoadAdError error) =>
			{
				// if error is not null, the load request failed.
				if (error != null || ad == null)
				{
					Debug.LogError("interstitial ad failed to load an ad " +
								   "with error : " + error);
					return;
				}

				// Debug.Log("Interstitial ad loaded with response : " + ad.GetResponseInfo());

				// Raised when the ad is estimated to have earned money.
				ad.OnAdPaid += (AdValue adValue) =>
				{
					Debug.Log(String.Format("Interstitial ad paid {0} {1}.",
						adValue.Value,
						adValue.CurrencyCode));
				};
				// Raised when an impression is recorded for an ad.
				ad.OnAdImpressionRecorded += () => { Debug.Log("Interstitial ad recorded an impression."); };

				// Raised when a click is recorded for an ad.
				ad.OnAdClicked += () => { Debug.Log("Interstitial ad was clicked."); };
				
				// Raised when an ad opened full screen content.
				ad.OnAdFullScreenContentOpened += () => { Debug.Log("Interstitial ad full screen content opened."); };
				
				// Raised when the ad closed full screen content.
				ad.OnAdFullScreenContentClosed += () =>
				{
					closedInterstititalAd = true;
					Debug.Log("Interstitial ad full screen content closed.");
					InitInterstitial();
				};

				// Raised when the ad failed to open full screen content.
				ad.OnAdFullScreenContentFailed += (AdError error) =>
				{
					errorInterstititalAd = true;
					Debug.LogError("Interstitial ad failed to open full screen content " +
								   "with error : " + error);
					InitInterstitial();
				};
				_interstitialAd = ad;
			});
	}

	/// <summary>
	/// インタースティシャルを出す
	/// </summary>
	public void PlayInterstitial()
	{
		if (_interstitialAd != null && _interstitialAd.CanShowAd())
		{
			Debug.Log("Showing interstitial ad.");
			_interstitialAd.Show();
		}
		else
		{
			Debug.LogError("Interstitial ad is not ready yet.");
			errorInterstititalAd = true;
		}
	}

	/// <summary>
	/// インタースティシャル削除
	/// </summary>
	public void DestroyInterstitial()
	{
		if (this._interstitialAd != null)
		{
			this._interstitialAd.Destroy();
		}
	}

	/// <summary>
	/// リワード広告
	/// </summary>
	private void InitRewarded()
	{
		//本番ID
		string adUnitId;
#if UNITY_ANDROID
		adUnitId = "ca-app-pub-7077474870362633/1110888802";
#elif UNITY_IOS
		adUnitId = "ca-app-pub-7077474870362633/7440493432";
#else
		adUnitId = "unexpected_platform";
#endif
		/*
		//テストID
		string adUnitId;
#if UNITY_ANDROID
		adUnitId = "ca-app-pub-3940256099942544/5224354917";
#elif UNITY_IOS
		adUnitId = "ca-app-pub-3940256099942544/1712485313";
#else
		adUnitId = "unexpected_platform";
#endif
		*/

		var adRequest = new AdRequest();

		RewardedAd.Load(adUnitId, adRequest,
			(RewardedAd ad, LoadAdError error) =>
			{
				// if error is not null, the load request failed.
				if (error != null || ad == null)
				{
					Debug.LogError("rewarded ad failed to load an ad " +
								   "with error : " + error);
					return;
				}

				// Debug.Log("Rewarded ad loaded with response : " + ad.GetResponseInfo());

				ad.OnAdPaid += (AdValue adValue) =>  // Raised when the ad is estimated to have earned money.
				{
					Debug.Log(String.Format("Rewarded ad paid {0} {1}.",
						adValue.Value,
						adValue.CurrencyCode));
				};

				ad.OnAdImpressionRecorded += () =>  // Raised when an impression is recorded for an ad.
				{
					Debug.Log("Rewarded ad recorded an impression.");
				};

				ad.OnAdClicked += () =>  // Raised when a click is recorded for an ad.
				{
					Debug.Log("Rewarded ad was clicked.");
				};
		
				ad.OnAdFullScreenContentOpened += () =>   // Raised when an ad opened full screen content.
				{
					Debug.Log("Rewarded ad full screen content opened.");
				};

				ad.OnAdFullScreenContentClosed += () =>   // Raised when the ad closed full screen content.
				{
					Debug.Log("Rewarded ad full screen content closed.");
					closedRewordAD = true;
					InitRewarded();
				};

				ad.OnAdFullScreenContentFailed += (AdError error) =>  // Raised when the ad failed to open full screen content.
				{
					Debug.LogError("Rewarded interstitial ad failed to open full screen content " +
								   "with error : " + error);
					errorRewordAD = true;
					InitRewarded();
				};

				this._rewardedAd = ad;
			});
	}

	/// <summary>
	/// リワード広告をロード
	/// </summary>
	public void LoadReward()
	{
		InitRewarded();
	}

	/// <summary>
	/// リワード広告を作成
	/// </summary>
	public void ShowReward()
	{
		if (_rewardedAd != null && _rewardedAd.CanShowAd())
		{
			_rewardedAd.Show((Reward reward) =>
			{
				// TODO: Reward the user.
				Debug.Log(String.Format("Reward ", reward.Type, reward.Amount));
				OnReward?.Invoke(reward.Amount);
			});
		}
		else
		{
			errorRewordAD = true;
			Debug.LogError("Rewarded ad is not ready yet.");
			LoadReward();
		}
	}

	/// <summary>
	/// リワード削除
	/// </summary>
	public void DestroyReward()
	{
		if (this._rewardedAd != null)
		{
			this._rewardedAd.Destroy();
		}
	}
}