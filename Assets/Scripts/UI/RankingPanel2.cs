using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingPanel2 : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private NumConverter numConverter;
    private FirebaseManager firebaseManager;

    [SerializeField] private Button closeBtn;

    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI rankingText;
    [SerializeField] private TextMeshProUGUI paramText;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (numConverter == null) numConverter = NumConverter.Instance;
        if (firebaseManager == null) firebaseManager = FirebaseManager.Instance;
    }


    void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            this.gameObject.SetActive(false);
        });
    }

    public void InitializeRankingPanel(int index)
    {
        titleText.text = FetchTitleText(index);
        paramText.text = FetchParamText(index);

        // GetRankingPercentageメソッドを呼び出す際にコールバック関数を渡す
        string fieldName = FetchRankingText(index);
        firebaseManager.GetRankingPercentageFromFirestore(fieldName, (percentage) => {
            rankingText.text = percentage;
        });
    }

    private string FetchTitleText(int index)
    {
        string text = "";
        switch (index)
        {
            case 0: text = "最大敵レベル ランキング"; break;
            case 1: text = "最大敵レベル(HARD)ランキング"; break;
            case 2: text = "最大コイン数 ランキング"; break;
            case 3: text = "最大ダメージ ランキング"; break;
            case 4: text = "転生回数 ランキング"; break;
            case 5: text = "魔石レベル合計 ランキング"; break;
            case 6: text = "累計クリスタル ランキング"; break;
        }
        return text;
    }

    private string FetchParamText(int index)
    {
        string text = "";
        switch (index)
        {
            case 0: text = saveLoadManager.LoadEnemyLvMaxHighScore().ToString(); break;
            case 1: text = saveLoadManager.LoadEnemyLvMaxHighScoreHard().ToString(); break;
            case 2: text = $"{numConverter.ConvertFormatJpnNumTextTopDigitPlus(saveLoadManager.LoadCoinHighScore())}"; break;
            case 3: text = $"{numConverter.ConvertFormatJpnNumTextTopDigitPlus(saveLoadManager.LoadDamageHighScore())}"; break;
            case 4: text = saveLoadManager.LoadPrestigeCount().ToString(); break;
            case 5: text = saveLoadManager.FetchJewelLevelTotal().ToString(); break;
            case 6: text = saveLoadManager.LoadCrystalSum().ToString(); break;
        }
        return text;
    }

    private string FetchRankingText(int index)
    {
        string text = "";
        switch (index)
        {
            case 0: text = "HighScoreEnemyLevel"; break;
            case 1: text = "HighScoreEnemyLevelHard"; break;
            case 2: text = "HighScoreCoin"; break;
            case 3: text = "HighScoreDamage"; break;
            case 4: text = "PrestigeCount"; break;
            case 5: text = "TotalJewelLevel"; break;
            case 6: text = "CrystalSum"; break;
        }
        return text;
    }
}