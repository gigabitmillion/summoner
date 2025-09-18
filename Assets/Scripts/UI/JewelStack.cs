using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class JewelStack : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private TweenManager tweenManager;

    [SerializeField] private Button jewelStackBtn;

    [SerializeField] private GameObject getJewelPanel;
    [SerializeField] private GameObject jewelImage;
    [SerializeField] private TextMeshProUGUI stackCountText;


    private bool isPushed;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager==null) soundManager = SoundManager.Instance;
        if (tweenManager == null) tweenManager = TweenManager.Instance;

        isPushed = false;
        SetJewelStackStatus();
    }

    private void SetJewelStackStatus()
    {
        int stackNum = saveLoadManager.LoadJewelStackCount();

        if(stackNum > 0)
        {
            jewelImage.SetActive(true);
            stackCountText.text = $"{stackNum}";
        }
        else
        {
            jewelImage.SetActive(false);
        }
    }

    void Start()
    {
        jewelStackBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            PushJewelStackBtn();
        });
    }

    private void PushJewelStackBtn()
    {
        soundManager.PlaySound(soundManager.mekuru);
        saveLoadManager.SaveJewelStackCount(saveLoadManager.LoadJewelStackCount() - 1);
        saveLoadManager.isBoxJewel = true;
        getJewelPanel.SetActive(true);
        SetJewelStackStatus();
        isPushed = false;
    }

    public void IncreaseJewelStack()
    {
        jewelImage.SetActive(true);
        saveLoadManager.SaveJewelStackCount(saveLoadManager.LoadJewelStackCount() + 1);
        SetJewelStackStatus();
        tweenManager.PunchObj(jewelImage);
    }
}