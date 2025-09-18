using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventPanel : MonoBehaviour
{
    private GameManager gameManager;
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private TweenManager tweenManager;
    private ParamCalculator paramCalculator;

    [SerializeField] private SummonedGenerator summonedGenerator;

    [SerializeField] private Button closeBtn;

    [SerializeField] private TextMeshProUGUI chocoText;
    [SerializeField] private TextMeshProUGUI chocoSumText;

    [SerializeField] private GameObject parentObj;

    [SerializeField] private GameObject[] iconBase;
    [SerializeField] private TextMeshProUGUI sizeLvText;
    [SerializeField] private TextMeshProUGUI speedLvText;
    [SerializeField] private Button[] lvUpBtn;
    [SerializeField] private TextMeshProUGUI[] costTitle;
    //[SerializeField] private ScrollView3 scroll;

    [SerializeField] private Button fairyBtn;
    [SerializeField] private GameObject[] fairyImages;

    [SerializeField] private Button rankingBtn;
    [SerializeField] private GameObject rankingPanel;

    private string lvupText;
    private string getText;
    private string doneText;

    private const int eventCost = 5;

    private bool isPushed;

    private void OnEnable()
    {
        if (gameManager == null) gameManager = GameManager.Instance;
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;
        if (tweenManager == null) tweenManager = TweenManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        saveLoadManager.isActiveBonusPanel = 6;

        isPushed = false;

        rankingPanel.SetActive(false);

        if (saveLoadManager.languageJpn)
        {
            lvupText = "レベルアップ";
            getText = "獲得";
            doneText = "獲得済";
        }
        else
        {
            lvupText ="Lv.UP";
            getText = "Get";
            doneText = "Done";
        }

        UpdateFairyFashionImage();

        UpdateEventContentUIAll();
    }

    void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveBonusPanel = 0;
            rankingPanel.SetActive(false);      //ランキングパネル開いていた場合用
            gameManager.isOpeningPanel = false; //ランキングパネル開いていた場合用
            isPushed = false;
            parentObj.SetActive(false);
        });

        for (int i = 0; i < lvUpBtn.Length; i++)
        {
            int index = i; // Important: create a local copy of the index for the lambda capture
            lvUpBtn[i].onClick.AddListener(() => PushLvUpBtn(index));
        }

        fairyBtn.onClick.AddListener(() =>
        {
            if (saveLoadManager.LoadIfOpenedfairyFashionChoco() == false) return;
            if (isPushed) return;
            isPushed = true;
            soundManager.PlaySound(soundManager.fairy);
            int index = saveLoadManager.LoadFairyFashionIndex();
            index++;
            if (index == 2) index = 0;
            saveLoadManager.SaveFairyFashionIndex(index);
            UpdateFairyFashionImage();
            isPushed = false;
        });

        rankingBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            if (rankingPanel.activeSelf) return;
            isPushed = true;
            rankingPanel.SetActive(true);
            isPushed = false;
        });
    }

    private void PushLvUpBtn(int i)
    {
        if (isPushed) return;
        if (saveLoadManager.LoadChoco() < eventCost) return;
        isPushed = true;
        soundManager.PlaySound(soundManager.levelup);
        tweenManager.PushUIEffect(iconBase[i].transform);
        tweenManager.PushUIEffect(lvUpBtn[i].transform);
        //scroll.SaveScrollPosition();
        LevelUp(i);
        isPushed = false;
    }

    private void LevelUp(int i)
    {
        saveLoadManager.SaveAddChoco(-eventCost);

        switch(i)
        {
            case 0:
                {
                    saveLoadManager.SaveIfOpenedBahamut(true);
                    paramCalculator.UpdateParam();
                    summonedGenerator.InstantiateSummoned();
                    StartCoroutine(summonedGenerator.ActivateSummonEffect());
                    saveLoadManager.isActiveBonusPanel = 0;
                    parentObj.SetActive(false);
                    break;
                }
            case 1: saveLoadManager.SaveBahamutSizeLv(saveLoadManager.LoadBahamutSizeLv()+1); break;
            case 2: saveLoadManager.SaveBahamutSpeedLv(saveLoadManager.LoadBahamutSpeedLv()+1); break;
            case 3: saveLoadManager.SaveIfOpenedFastFairy(true); break;
            case 4: saveLoadManager.SaveIfOpenedTargetRock(true); break;
            case 5: saveLoadManager.SaveIfOpenedFairyFashionChoco(true); break;
            case 6: saveLoadManager.SaveIfOpenedHeartChoco(true); break;
            case 7: saveLoadManager.SaveIfOpenedOverkillSkip(true); break;
        }

        UpdateEventContentUIAll();
    }

    private void UpdateEventContentUIAll()
    {
        chocoText.text = $"{saveLoadManager.LoadChoco()}";
        chocoSumText.text = $"{saveLoadManager.LoadChocoSum()}";

        int index = 0;

        if (saveLoadManager.LoadIfOpenedBahamut()) BtnOff(index);
        else BtnOn(index);

        index++;

        if (saveLoadManager.LoadBahamutSizeLv() == 5) BtnOff(index);
        else BtnOn(index);

        index++;

        if (saveLoadManager.LoadBahamutSpeedLv() == 3) BtnOff(index);
        else BtnOn(index);

        index++;

        if (saveLoadManager.LoadIfOpenedFastFairy()) BtnOff(index);
        else BtnOn(index);

        index++;

        if (saveLoadManager.LoadIfOpendTargetRock()) BtnOff(index);
        else BtnOn(index);

        index++;

        if (saveLoadManager.LoadIfOpenedfairyFashionChoco()) BtnOff(index);
        else BtnOn(index);

        index++;

        if (saveLoadManager.LoadIfOpenedHeartChoco()) BtnOff(index);
        else BtnOn(index);

        index++;

        if (saveLoadManager.LoadIfOpenedOverkillSkip()) BtnOff(index);
        else BtnOn(index);
    }

    private void BtnOff(int index)
    {
        lvUpBtn[index].colors = SetButtonColor(lvUpBtn[index], Color.black, false);

        if (index == 1) sizeLvText.text = $"Lv.{saveLoadManager.LoadBahamutSizeLv()}";
        else if (index == 2) speedLvText.text = $"Lv.{saveLoadManager.LoadBahamutSpeedLv()}";

        costTitle[index].text = doneText;
    }

    private void BtnOn(int index)
    {
        lvUpBtn[index].colors = SetButtonColor(lvUpBtn[index], Color.white, true);

        if(index==1)
        {
            sizeLvText.text = $"Lv.{saveLoadManager.LoadBahamutSizeLv()}";
            costTitle[index].text = lvupText;
        }
        else if(index==2)
        {
            speedLvText.text = $"Lv.{saveLoadManager.LoadBahamutSpeedLv()}";
            costTitle[index].text = lvupText;
        }
        else
        {
            costTitle[index].text = getText;
        }
    }

    private ColorBlock SetButtonColor(Button button, Color color, bool interactable)
    {
        ColorBlock colors = button.colors;
        colors.normalColor = color;
        button.interactable = interactable;
        return colors;
    }

    private void UpdateFairyFashionImage()
    {
        for (int i = 0; i < fairyImages.Length; i++)
        {
            fairyImages[i].SetActive(saveLoadManager.LoadFairyFashionIndex() == i);
        }
    }
}