using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DailyBonus : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;

    [SerializeField] private Button bonusBtn;
    [SerializeField] private GameObject dailyBonusPanel;

    private bool isGotDailyBonus;
    private bool isPushed;

    void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;

        if (saveLoadManager.LoadPrestigeCount() ==0 && saveLoadManager.LoadEnemyLvMax()<11) this.gameObject.SetActive(false);

        // 今日デイリーボーナスを獲得したかどうかを確認
        isGotDailyBonus = ifGetDailyBonusToday();

        if (isGotDailyBonus) this.gameObject.SetActive(false);

        bonusBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            PushDailyBonus();
        });
    }

    private void PushDailyBonus()
    {
        soundManager.PlaySound(soundManager.fairy);
        CheckAndRewardConsecutiveLogin(); // このメソッドを呼び出して、連続ログインをチェックし報酬を与える
        dailyBonusPanel.SetActive(true);
        saveLoadManager.SavelastGetDailyBonusDay();
        isPushed = false;
        this.gameObject.SetActive(false);
    }

    public bool ifGetDailyBonusToday()
    {
        DateTime today = DateTime.UtcNow.Date; // 現在の日付（時間部分は無視）
        DateTime lastBonusDay = saveLoadManager.LoadlastGetDailyBonusDay().Date; // 最後にボーナスを獲得した日付（時間部分は無視）
        return today == lastBonusDay;
    }

    private void CheckAndRewardConsecutiveLogin()
    {
        DateTime today = DateTime.UtcNow.Date;
        DateTime lastLogin = saveLoadManager.LoadLastLoginDate().Date;
        int consecutiveDays = saveLoadManager.LoadConsecutiveLoginDays();

        if (today - lastLogin == TimeSpan.FromDays(1))
        {
            // 前回のログインが昨日の場合、連続ログイン日数をインクリメント
            consecutiveDays++;
        }
        else if (today != lastLogin)
        {
            // 前回のログインが昨日以前で、かつ今日ではない場合、連続ログイン日数をリセット
            // つながる時間を解放していないことが条件
            if (saveLoadManager.LoadConnectTimeLv() == 0)
            {
                consecutiveDays = 1;
            }
        }

        saveLoadManager.SaveConsecutiveLoginDays(consecutiveDays);
        saveLoadManager.SaveLastLoginDate(today);
    }
}
