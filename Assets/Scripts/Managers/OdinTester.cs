using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OdinTester : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private ParamCalculator paramCalculator;

    private void Start()
    {
        gameManager = GameManager.Instance;
        saveLoadManager = SaveLoadManager.Instance;
        paramCalculator = ParamCalculator.Instance;
    }

    [Button("1京コイン獲得")]
    private void A()
    {
        saveLoadManager.SaveAddCoin(1e16);
    }

    [Button("コイン1001倍")]
    private void A2()
    {
        saveLoadManager.SaveAddCoin(saveLoadManager.LoadCoin()*1001);
    }

    [Button("fireArrow最強威力")]
    private void A0()
    {
        saveLoadManager.SaveFireArrowLv(1000);
        saveLoadManager.SaveFireArrowCriLv(70); //Max値は20
        saveLoadManager.SaveFireArrowCriDamageLv(1000*1000000);
        saveLoadManager.SaveBlessLv(10000);
        saveLoadManager.SaveJewelLevel(0, 99999); //ガーネット
        saveLoadManager.SaveJewelLevel(6, 99999); //ルビー
        saveLoadManager.SaveJewelLevel(8,25); //サファイア
        saveLoadManager.SaveJewelLevel(10, 99999); //トパーズ

        for (int i = 0; i < 11; i++)
        {
            saveLoadManager.SaveSummonedLevel(i,1000);
            saveLoadManager.AddSummonedHeart(i,9999900);
        }
    }

    [Button("fireArrowLv1000")]
    private void A1()
    {
        saveLoadManager.SaveFireArrowLv(1000);
    }

    [Button("Garnet99999")]
    private void A3()
    {
        saveLoadManager.SaveJewelLevel(0,99999);
    }


    [Button("幻獣11体解放")]
    private void B()
    {
        for (int i = 0; i < 11; i++)
        {
            saveLoadManager.SaveSummonedLevel(i, 1);
        }
    }

    [Button("幻獣1000レベル")]
    private void B1()
    {
        for (int i = 0; i < 11; i++)
        {
            saveLoadManager.SaveSummonedLevel(i, saveLoadManager.LoadSummonedLevel(i)+1000);
        }
    }

    [Button("フェニックス戻す")]
    private void B2()
    {
        saveLoadManager.SaveSummonedLevel(10, 0);
        saveLoadManager.SaveOpendSummon(10, false);
    }

    [Button("エネミーレベル50")]
    private void C00()
    {
        saveLoadManager.SaveEnemyLvMax(50);
    }

    [Button("エネミーレベル100")]
    private void C0()
    {
        saveLoadManager.SaveEnemyLvMax(100);
    }

    [Button("エネミーレベル100加算")]
    private void C()
    {
        saveLoadManager.SaveEnemyLvMax(saveLoadManager.LoadEnemyLvMax()+100);
    }

    [Button("エネミーレベル10加算")]
    private void C1()
    {
        saveLoadManager.SaveEnemyLvMax(saveLoadManager.LoadEnemyLvMax()+10);
    }

    [Button("転生カウントアップ")]
    private void D()
    {
        saveLoadManager.SavePrestigeCountUp();
    }

    [Button("バハムート解放")]
    private void D1()
    {
        saveLoadManager.SaveHelpBahamutLv(1);
        //saveLoadManager.SaveIfOpenedBahamut(true);
    }

    [Button("バハムート封印")]
    private void D11()
    {
        saveLoadManager.SaveHelpBahamutLv(0);
        //saveLoadManager.SaveIfOpenedBahamut(false);
    }

    [Button("きまぐれブースターリセット")]
    private void D12()
    {
        saveLoadManager.InitiateWhimBoosterIndices();
    }

    [Button("ブーストオールリセット")]
    private void D13()
    {
        saveLoadManager.SaveIsBoost(false);

        for (int i = 0; i < saveLoadManager.LoadIsBoostByNum().Length; i++)
        {
            saveLoadManager.SaveIsBoostByNum(i,false);
            saveLoadManager.SaveEndTimeBoostByNum(i, DateTime.UtcNow);
        }
    }

    [Button("チョコ100個獲得")]
    private void D2()
    {
        saveLoadManager.SaveAddChoco(100);
    }

    [Button("チョコ1000個獲得")]
    private void D21()
    {
        saveLoadManager.SaveAddChoco(1000);
    }

    [Button("ペリドットレベル1アップ")]
    private void D3()
    {
        saveLoadManager.SaveJewelLevel(7,saveLoadManager.LoadJewelLevel(7)+1);
    }

    [Button("ドラゴンパピー幻獣の心10アップ")]
    private void D4()
    {
        saveLoadManager.AddSummonedHeart(0,10);
    }

    [Button("ドラゴンパピー幻獣の心10000アップ")]
    private void D41()
    {
        saveLoadManager.AddSummonedHeart(0, 10000);
    }

    [Button("クリスタル5個獲得")]
    private void E01()
    {
        saveLoadManager.SaveAddCrystal(5);
    }

    [Button("クリスタル150個獲得")]
    private void E011()
    {
        saveLoadManager.SaveAddCrystal(156);
    }

    [Button("ジルコン獲得")]
    private void E02()
    {
        saveLoadManager.SaveJewelLevel(15, saveLoadManager.LoadJewelLevel(15) + 1);
    }

    [Button("ハードモード解放")]
    private void E021()
    {
        saveLoadManager.SaveIfUnlockedHardMode(true);
    }

    [Button("テストパラメータver152_Tファル")]
    private void E03()
    {
        saveLoadManager.SaveJewelLevel(10, saveLoadManager.LoadJewelLevel(10) + 28326);
        saveLoadManager.AddSummonedHeart(0, 99999);
    }

    [Button("パラメータ更新")]
    private void E0()
    {
        paramCalculator.UpdateParam();
    }

    [Button("リロード")]
    private void E()
    {
        gameManager.GameReset();
    }
}
