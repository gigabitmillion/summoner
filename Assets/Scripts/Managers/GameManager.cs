using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

/// <summary>
/// ゲーム全体を管理
/// </summary>
public class GameManager : MonoBehaviour
{
	public static GameManager Instance { get; private set; }

	private SaveLoadManager saveLoadManager;
	private BGMManager bgmManager;
	private AdmobManager admobManager;
	private LocalPushNotificationManager localPushNotificationManager;

	private bool isGameReloadProcess = false;
	public bool isOpeningPanel = false;
	public bool isPlayingAd = false;

	void Awake()
	{
		if (Instance == null) Instance = this;
		else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
	}

	private void Start()
	{
		saveLoadManager = SaveLoadManager.Instance;
		bgmManager = BGMManager.Instance;
		admobManager = AdmobManager.Instance;
		localPushNotificationManager = LocalPushNotificationManager.Instance;

		if (bgmManager == null) bgmManager = BGMManager.Instance;

		saveLoadManager.LoadData();
		bgmManager.PlayBGM(bgmManager.lostPlace);
		SetStage();
	}

    private void Update()
    {
		if (isGameReloadProcess == false) return;
		if (isOpeningPanel) return;
		if (isPlayingAd) return;
		isGameReloadProcess = false;

		DOTween.KillAll();
		SceneManager.UnloadSceneAsync("Battle");
		SetStage();
	}

	private void SetStage()
    {
		//ステージシーンを追加読み込み
		SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Additive);

		int lv = saveLoadManager.LoadEnemyLvMax();

		if (lv % 10 == 0 && lv % 50 != 0)	bgmManager.PlayBGM(bgmManager.retroBattle);
		else if (lv % 50 == 0)				bgmManager.PlayBGM(bgmManager.battleField);
		else if (lv % 10 == 1)				bgmManager.PlayBGM(bgmManager.lostPlace);
        else								bgmManager.CheckAndPlayBGM(bgmManager.lostPlace);
	}


	public void ReloadScene()
	{
		StartCoroutine(Reload());
	}

	public IEnumerator Reload()
	{
		yield return saveLoadManager.wait30;

		ReloadSceneShort();
	}

	public void ReloadSceneShort()
    {
		isGameReloadProcess = true;
		//DOTween.KillAll();
		//SceneManager.UnloadSceneAsync("Battle");
		//SetStage();
	}

	public void CloseBattleScene()
	{
		DOTween.KillAll();
		SceneManager.UnloadSceneAsync("Battle");
	}

	public void GameReset()
	{
		DOTween.KillAll();
		admobManager.OffBanner();
		admobManager.OffReword();
		SceneManager.LoadScene("Manager");
	}

	public void SetIsOpeningPanel(bool boolean)
    {
		isOpeningPanel = boolean;
    }

	public void SetIsPlayingAd(bool boolean)
	{
		isPlayingAd = boolean;
	}

	/// <summary>
	/// ホームキーを押したときアプリ終了時などはfalseが変える
	/// </summary>
	/// <param name="focus"></param>
	private void OnApplicationFocus(bool focus)
	{
		if (!focus)
		{
			if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance; // SaveLoadManagerがnullの場合再取得

			if (saveLoadManager.LoadFairyCallLv() != 0)
			{
				saveLoadManager.SaveLastDateTime();
				if (localPushNotificationManager == null) localPushNotificationManager = LocalPushNotificationManager.Instance;
				localPushNotificationManager.SettingPushNotification(86400);
			}
			Debug.Log($"アプリが選択されなくなった(バックグラウンドに行った)");
		}
		else
		{
			if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance; // SaveLoadManagerがnullの場合再取得
			saveLoadManager.SaveHasClaimedOfflineBonus(false);
			Debug.Log($"アプリが選択された");
		}
	}

	/// <summary>
	/// ゲームを終了した時の処理
	/// </summary>
	/// <param name="quit"></param>
	private void OnApplicationQuit()
	{
		if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance; // SaveLoadManagerがnullの場合再取得
		if (saveLoadManager.LoadFairyCallLv() != 0)
        {
			saveLoadManager.SaveLastDateTime();
			if (localPushNotificationManager == null) localPushNotificationManager = LocalPushNotificationManager.Instance;
			localPushNotificationManager.SettingPushNotification(86400);
		}
		Debug.Log($"アプリが終了した");
	}
}
