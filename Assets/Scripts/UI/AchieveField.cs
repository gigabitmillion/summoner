using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AchieveField : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;

    [SerializeField] private TextMeshProUGUI achieveText;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;

        SetAchievePhase();

        int lvIndex = saveLoadManager.LoadEnemyLvMax();

        if (lvIndex % 10 == 0 && lvIndex < 310)
        {
            achieveText.text = FetchBossNameText(lvIndex);
        }
        else
        {
            int phase = saveLoadManager.LoadAchievePhase();

            if (phase == 33) this.gameObject.SetActive(false);

            achieveText.text = FetchAchieveText(phase);
        }
    }

    private void SetAchievePhase()
    {
        int phase = saveLoadManager.LoadAchievePhase();

        if (phase == 0 && saveLoadManager.LoadEnemyLvMax() == 1) return;
        else if (phase == 33) return;
        else if (phase < 1 && saveLoadManager.LoadEnemyLvMax() > 1) saveLoadManager.SaveAchievePhase(1);
        else if (phase < 2 && saveLoadManager.LoadFireArrowLv() > 1) saveLoadManager.SaveAchievePhase(2);
        else if (phase < 3 && saveLoadManager.LoadIfOpenedSummon(0) == true) saveLoadManager.SaveAchievePhase(3);
        else if (phase < 4 && saveLoadManager.LoadEnemyLvMax() > 10) saveLoadManager.SaveAchievePhase(4);
        else if (phase < 5 && saveLoadManager.LoadEnemyLvMax() > 20) saveLoadManager.SaveAchievePhase(5);
        else if (phase < 6 && saveLoadManager.LoadEnemyLvMax() > 30) saveLoadManager.SaveAchievePhase(6);
        else if (phase < 7 && saveLoadManager.LoadEnemyLvMax() > 40) saveLoadManager.SaveAchievePhase(7);
        else if (phase < 8 && saveLoadManager.LoadEnemyLvMax() > 50) saveLoadManager.SaveAchievePhase(8);
        else if (phase < 9 && saveLoadManager.LoadEnemyLvMax() > 60) saveLoadManager.SaveAchievePhase(9);
        else if (phase < 10 && saveLoadManager.LoadEnemyLvMax() > 70) saveLoadManager.SaveAchievePhase(10);
        else if (phase < 11 && saveLoadManager.LoadEnemyLvMax() > 80) saveLoadManager.SaveAchievePhase(11);
        else if (phase < 12 && saveLoadManager.LoadEnemyLvMax() > 90) saveLoadManager.SaveAchievePhase(12);
        else if (phase < 13 && saveLoadManager.LoadEnemyLvMax() > 100) saveLoadManager.SaveAchievePhase(13);
        else if (phase < 14 && saveLoadManager.LoadEnemyLvMax() > 110) saveLoadManager.SaveAchievePhase(14);
        else if (phase < 15 && saveLoadManager.LoadEnemyLvMax() > 120) saveLoadManager.SaveAchievePhase(15);
        else if (phase < 16 && saveLoadManager.LoadEnemyLvMax() > 130) saveLoadManager.SaveAchievePhase(16);
        else if (phase < 17 && saveLoadManager.LoadEnemyLvMax() > 140) saveLoadManager.SaveAchievePhase(17);
        else if (phase < 18 && saveLoadManager.LoadEnemyLvMax() > 150) saveLoadManager.SaveAchievePhase(18);
        else if (phase < 19 && saveLoadManager.LoadEnemyLvMax() > 160) saveLoadManager.SaveAchievePhase(19);
        else if (phase < 20 && saveLoadManager.LoadEnemyLvMax() > 170) saveLoadManager.SaveAchievePhase(20);
        else if (phase < 21 && saveLoadManager.LoadEnemyLvMax() > 180) saveLoadManager.SaveAchievePhase(21);
        else if (phase < 22 && saveLoadManager.LoadEnemyLvMax() > 190) saveLoadManager.SaveAchievePhase(22);
        else if (phase < 23 && saveLoadManager.LoadEnemyLvMax() > 200) saveLoadManager.SaveAchievePhase(23);
        else if (phase < 24 && saveLoadManager.LoadEnemyLvMax() > 210) saveLoadManager.SaveAchievePhase(24);
        else if (phase < 25 && saveLoadManager.LoadEnemyLvMax() > 220) saveLoadManager.SaveAchievePhase(25);
        else if (phase < 26 && saveLoadManager.LoadEnemyLvMax() > 230) saveLoadManager.SaveAchievePhase(26);
        else if (phase < 27 && saveLoadManager.LoadEnemyLvMax() > 240) saveLoadManager.SaveAchievePhase(27);
        else if (phase < 28 && saveLoadManager.LoadEnemyLvMax() > 250) saveLoadManager.SaveAchievePhase(28);
        else if (phase < 29 && saveLoadManager.LoadEnemyLvMax() > 260) saveLoadManager.SaveAchievePhase(29);
        else if (phase < 30 && saveLoadManager.LoadEnemyLvMax() > 270) saveLoadManager.SaveAchievePhase(30);
        else if (phase < 31 && saveLoadManager.LoadEnemyLvMax() > 280) saveLoadManager.SaveAchievePhase(31);
        else if (phase < 32 && saveLoadManager.LoadEnemyLvMax() > 290) saveLoadManager.SaveAchievePhase(32);
        else if (phase < 33 && saveLoadManager.LoadEnemyLvMax() > 300) saveLoadManager.SaveAchievePhase(33);
    }


    private string FetchBossNameText(int index)
    {
        if (saveLoadManager.languageJpn)
        {
            switch (index)
            {
                case 10: return "ボス: ボストロール";
                case 20: return "ボス: ガーゴイル";
                case 30: return "ボス: 古代の機械兵";
                case 40: return "ボス: 死神";
                case 50: return "ボス: ドラゴン";
                case 60: return "ボス: 強化トロル";
                case 70: return "ボス: ゴーレム";
                case 80: return "ボス: 強化ゴーレム";
                case 90: return "ボス: 死霊騎士";
                case 100: return "ボス: 暗黒騎士王";
                case 110: return "ボス: デビルウィザード";
                case 120: return "ボス: ウインドドラゴン";
                case 130: return "ボス: 九尾の狐";
                case 140: return "ボス: 裁きの王";
                case 150: return "ボス: 不幸を望むもの";
                case 160: return "ボス: 闇の魔導書";
                case 170: return "ボス: ダークドラゴンパピー";
                case 180: return "ボス: ダークムーンライトラビット";
                case 190: return "ボス: ダーククリスタルフォックス";
                case 200: return "ボス: ダークフォレストオウル";
                case 210: return "ボス: ダークフラワースピリット";
                case 220: return "ボス: ダークスターダストキャット";
                case 230: return "ボス: ダークマジカルコアラ";
                case 240: return "ボス: ダークドリーミングペガサス";
                case 250: return "ボス: ダークフレイムサラマンダー";
                case 260: return "ボス: ダークギャラクシーホエール";
                case 270: return "ボス: ダークホープフェニックス";
                case 280: return "ボス: ダークフェアリー";
                case 290: return "ボス: 魔女パンドラ";
                case 300: return "ボス: 人智を超越せしもの";
                default: return "";
            }
        }
        else
        {
            switch (index)
            {
                case 10: return "BOSS: Boss Troll";
                case 20: return "BOSS: Gargoyle";
                case 30: return "BOSS: Ancient Mech Soldier";
                case 40: return "BOSS: Grim Reaper";
                case 50: return "BOSS: Dragon";
                case 60: return "BOSS: Enhanced Troll";
                case 70: return "BOSS: Golem";
                case 80: return "BOSS: Enhanced Golem";
                case 90: return "BOSS: Death Knight";
                case 100: return "BOSS: Dark Knight King";
                case 110: return "BOSS: Devil Wizard";
                case 120: return "BOSS: Wind Dragon";
                case 130: return "BOSS: Nine-Tailed Fox";
                case 140: return "BOSS: King of Judgment";
                case 150: return "BOSS: Seeker of Misfortune";
                case 160: return "BOSS: Book of Dark Magic";
                case 170: return "BOSS: Dark Dragon Puppy";
                case 180: return "BOSS: Dark Moonlight Rabbit";
                case 190: return "BOSS: Dark Crystal Fox";
                case 200: return "BOSS: Dark Forest Owl";
                case 210: return "BOSS: Dark Flower Spirit";
                case 220: return "BOSS: Dark Stardust Cat";
                case 230: return "BOSS: Dark Magical Koala";
                case 240: return "BOSS: Dark Dreaming Pegasus";
                case 250: return "BOSS: Dark Flame Salamander";
                case 260: return "BOSS: Dark Galaxy Whale";
                case 270: return "BOSS: Dark Hope Phoenix";
                case 280: return "BOSS: Dark Fairy";
                case 290: return "BOSS: Witch Pandora";
                case 300: return "BOSS: Transcender of Human Intelligence";
                default: return "";
            }
        }
    }

    private string FetchAchieveText(int index)
    {
        if (saveLoadManager.languageJpn)
        {
            switch (index)
            {
                case 0: return "次の目標: レベル1の敵をタップして倒す";
                case 1: return "次の目標: ファイヤーアローレベルを上げる";
                case 2: return "次の目標: 幻獣ドラゴンパピーを召喚する";
                case 3: return "次の目標: レベル10 ボストロールを討伐する";
                case 4: return "次の目標: レベル20 ガーゴイルを討伐する";
                case 5: return "次の目標: レベル30 古代の機械兵を討伐する";
                case 6: return "次の目標: レベル40 死神を討伐する";
                case 7: return "次の目標: レベル50 ドラゴンを討伐する";
                case 8: return "次の目標: レベル60 強化トロルを討伐する";
                case 9: return "次の目標: レベル70 ゴーレムを討伐する";
                case 10: return "次の目標: レベル80 強化ゴーレムを討伐する";
                case 11: return "次の目標: レベル90 死霊騎士を討伐する";
                case 12: return "次の目標: レベル100 暗黒騎士王を討伐する";
                case 13: return "次の目標: レベル110 デビルウィザードを討伐する";
                case 14: return "次の目標: レベル120 ウインドドラゴンを討伐する";
                case 15: return "次の目標: レベル130 九尾の狐を討伐する";
                case 16: return "次の目標: レベル140 裁きの王を討伐する";
                case 17: return "次の目標: レベル150 不幸を望むものを討伐する";
                case 18: return "次の目標: レベル160 ボスを討伐する";
                case 19: return "次の目標: レベル170 ボスを討伐する";
                case 20: return "次の目標: レベル180 ボスを討伐する";
                case 21: return "次の目標: レベル190 ボスを討伐する";
                case 22: return "次の目標: レベル200 ボスを討伐する";
                case 23: return "次の目標: レベル210 ボスを討伐する";
                case 24: return "次の目標: レベル220 ボスを討伐する";
                case 25: return "次の目標: レベル230 ボスを討伐する";
                case 26: return "次の目標: レベル240 ボスを討伐する";
                case 27: return "次の目標: レベル250 ボスを討伐する";
                case 28: return "次の目標: レベル260 ボスを討伐する";
                case 29: return "次の目標: レベル270 ボスを討伐する";
                case 30: return "次の目標: レベル280 ボスを討伐する";
                case 31: return "次の目標: レベル290 ボスを討伐する";
                case 32: return "次の目標: レベル300 ボスを討伐する";
                case 33: return "";
                //case 18: return "次回アップデートをお待ち下さい！";
                default: return "";
            }
        }
        else
        {
            switch (index)
            {
                case 0:  return "Next goal: Tap and defeat a level 1 enemy";
                case 1:  return "Next goal: Upgrade Fire Arrow level";
                case 2:  return "Next goal: Summon the Phantom Beast Dragon Puppy";
                case 3:  return "Next goal: Defeat the level 10  Boss Troll";
                case 4:  return "Next goal: Defeat the level 20  Gargoyle";
                case 5:  return "Next goal: Defeat the level 30  Ancient Mech Soldier";
                case 6:  return "Next goal: Defeat the level 40  Grim Reaper";
                case 7:  return "Next goal: Defeat the level 50  Dragon";
                case 8:  return "Next goal: Defeat the level 60  Enhanced Troll";
                case 9:  return "Next goal: Defeat the level 70  Golem";
                case 10: return "Next goal: Defeat the level 80  Enhanced Golem";
                case 11: return "Next goal: Defeat the level 90  Death Knight";
                case 12: return "Next goal: Defeat the level 100 Dark Knight King";
                case 13: return "Next goal: Defeat the level 110 Devil Wizard";
                case 14: return "Next goal: Defeat the level 120 Wind Dragon";
                case 15: return "Next goal: Defeat the level 130 Nine-Tailed Fox";
                case 16: return "Next goal: Defeat the level 140 King of Judgment";
                case 17: return "Next goal: Defeat the level 150 Seeker of Misfortune";
                case 18: return "Next goal: Defeat the level 160 Boss";
                case 19: return "Next goal: Defeat the level 170 Boss";
                case 20: return "Next goal: Defeat the level 180 Boss";
                case 21: return "Next goal: Defeat the level 190 Boss";
                case 22: return "Next goal: Defeat the level 200 Boss";
                case 23: return "Next goal: Defeat the level 210 Boss";
                case 24: return "Next goal: Defeat the level 220 Boss";
                case 25: return "Next goal: Defeat the level 230 Boss";
                case 26: return "Next goal: Defeat the level 240 Boss";
                case 27: return "Next goal: Defeat the level 250 Boss";
                case 28: return "Next goal: Defeat the level 260 Boss";
                case 29: return "Next goal: Defeat the level 270 Boss";
                case 30: return "Next goal: Defeat the level 280 Boss";
                case 31: return "Next goal: Defeat the level 290 Boss";
                case 32: return "Next goal: Defeat the level 300 Boss";
                case 33: return "";
                default: return "";
            }
        }
    }
}
