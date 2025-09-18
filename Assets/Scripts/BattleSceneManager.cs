using UnityEngine;
using UnityEngine.SceneManagement;

public class BattleSceneManager : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private ParamCalculator paramCalculator;

    [SerializeField] private GameObject fairyPanelObj;
    [SerializeField] private GameObject getJewelPanelObj;
    [SerializeField] private GameObject dailyBonusPanelObj;
    [SerializeField] private GameObject memoryPanelObj;
    [SerializeField] private GameObject settingPanelObj;
    [SerializeField] private GameObject eventPanelObj;
    [SerializeField] private GameObject prestigePanel;

    [SerializeField] private GameObject finishPanel;

    [SerializeField] private GameObject heartPanelObj;
    [SerializeField] private GameObject reviewPanelObj;
    [SerializeField] private GameObject helpPanelSummonObj;
    [SerializeField] private GameObject helpInfoPanelObj;
    [SerializeField] private GameObject hardInfoPanelObj;
    [SerializeField] private GameObject hardModePanelObj;

    [SerializeField] private EnemyGenerator enemyGenerator;
    [SerializeField] private SummonedGenerator summonedGenerator;

    private void Awake()
    {
        // シーンがアクティブかどうかを確認、ManagerSceneがアクティブでない場合、ManagerSceneに遷移する
        if (!SceneManager.GetSceneByName("Manager").isLoaded) LoadManagerScene();

        saveLoadManager = SaveLoadManager.Instance;
        paramCalculator = ParamCalculator.Instance;

        SetInitialParam();

        //レガシーチェック　ver1.30  1/20リリース以前からのプレイヤーかどうか
        if (saveLoadManager.LoadIfCheckLegacy()==false)
        {
            saveLoadManager.SaveIfCheckLegacy(true);

            if(saveLoadManager.LoadEnemyLvMax() == 1 && saveLoadManager.LoadPrestigeCount() == 0) //転生回数ゼロかつレベル1ならレガシーではない
            {
                saveLoadManager.SaveIsLegacy(false);
            }
            else
            {
                saveLoadManager.SaveIsLegacy(true);
            }
        }

        //転生後の幻獣の心付与画面だった場合は付与
        if (saveLoadManager.LoadIsActiveHeartPanel()) { heartPanelObj.SetActive(true); return; }

        SetGameObject();
    }

    private void Start()
    {
        switch(saveLoadManager.isActiveBonusPanel)
        {
            case 0: break;
            case 1: fairyPanelObj.SetActive(true); break;
            case 2: getJewelPanelObj.SetActive(true); break;
            case 3: dailyBonusPanelObj.SetActive(true); break;
            case 4: memoryPanelObj.SetActive(true); break;
            case 5: settingPanelObj.SetActive(true); break;
            case 6: eventPanelObj.SetActive(true); break;
            case 7: prestigePanel.SetActive(true); break;
        }

        if (saveLoadManager.ifActiveHelpPanelSummon) helpPanelSummonObj.SetActive(true);

        if (saveLoadManager.ifActiveHelpInfoPanel) helpInfoPanelObj.SetActive(true);

        if (saveLoadManager.ifActiveHardInfoPanel) hardInfoPanelObj.SetActive(true);

        if (saveLoadManager.ifActiveHardModePanel) hardModePanelObj.SetActive(true);

        if (saveLoadManager.LoadIfUnlockedHardMode()==true &&
            saveLoadManager.LoadIfShownHardInfoPanel()==false)
        {
            hardInfoPanelObj.SetActive(true);
        }
    }

    private void Update()
    {
        // プラットフォームがアンドロイドかチェック
        if (Application.platform == RuntimePlatform.Android)
        {
            // エスケープキー取得
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                finishPanel.SetActive(true);
            }
        }
    }

    private void SetInitialParam()
    {
        if (saveLoadManager.LoadEnemyLvMax() == 1) //エネミー最高レベルが1の場合、
        {
            if (saveLoadManager.LoadPrestigeCount() != 0) //転生していたら
            {
                //転生後コイン獲得
                saveLoadManager.SaveAddCoin(paramCalculator.FetchPrestigeCoin());

                //転生回数2以上でまだレビュー依頼出ていなければレビュー依頼表示
                if (saveLoadManager.LoadIsFinishedReviewRequest() == false && 
                    saveLoadManager.LoadPrestigeCount() > 1)
                {
                    saveLoadManager.SaveIsFinishedReviewRequest(true);
                    reviewPanelObj.SetActive(true);
                }

                //ハードモード解放されており既にハードモードじゃなければハードモードメニュー表示
                if (saveLoadManager.LoadIfUnlockedHardMode() == true && saveLoadManager.LoadIsHardMode()== false)
                {
                    hardModePanelObj.SetActive(true);
                }
            }
            paramCalculator.UpdateParam();
        }
        else if ((saveLoadManager.LoadEnemyLvMax()-1) % 100 == 0) //レベル1以外でエネミーLv-1が100の倍数だったら
        {
            //まだレビュー依頼出ていなければレビュー依頼表示
            if (saveLoadManager.LoadIsFinishedReviewRequest() == false)
            {
                saveLoadManager.SaveIsFinishedReviewRequest(true);
                reviewPanelObj.SetActive(true);
            }
        }

        /*
        if (saveLoadManager.LoadEnemyLvMax() == 1) //初回起動、エネミー最高レベルが1の場合、
        {
            saveLoadManager.SetSummonedInitial();     //召喚獣のイニシャルセット

            if (saveLoadManager.LoadPrestigeCount() == 0) //転生していなければ
            {
                saveLoadManager.SetJewelInitial();
            }
            else //転生してたら
            {
                //転生後コイン獲得
                saveLoadManager.SaveAddCoin(paramCalculator.FetchPrestigeCoin());

                //転生回数2以上でまだレビュー依頼出ていなければレビュー依頼表示
                if (saveLoadManager.LoadIsFinishedReviewRequest() == false &&
                    saveLoadManager.LoadPrestigeCount() > 1)
                {
                    saveLoadManager.SaveIsFinishedReviewRequest(true);
                    reviewPanelObj.SetActive(true);
                }
            }
            paramCalculator.UpdateParam();
        }
        */

        //saveLoadManager.SaveSummonedLevel(0, 1); //デバッグ用　召喚獣0にレベル1を設定
    }

    private void SetGameObject()
    {
        enemyGenerator.InstantiateEnemy();
        summonedGenerator.InstantiateSummoned();
    }

    public void LoadManagerScene()
    {
        SceneManager.LoadScene("Manager");
    }
}
