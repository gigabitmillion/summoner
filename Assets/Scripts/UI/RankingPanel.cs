using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingPanel : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private FirebaseManager firebaseManager;

    [SerializeField] private Button closeBtn;

    [SerializeField] private TextMeshProUGUI rankText;

    private bool isPushed;

    private void OnEnable()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (firebaseManager == null) firebaseManager = FirebaseManager.Instance;

        gameManager.isOpeningPanel = true;

        isPushed = false;
        UpdateRanking();
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            isPushed = false;
            gameManager.isOpeningPanel = false;
            this.gameObject.SetActive(false);
        });
    }

    private void UpdateRanking()
    {
        firebaseManager.GetUserID();
        firebaseManager.SubmitScore(saveLoadManager.LoadChocoSum());

        // GetRankingPercentageメソッドを呼び出す際にコールバック関数を渡す
        firebaseManager.GetRankingPercentage((percentage) => {
            rankText.text = percentage;
        });
    }
}