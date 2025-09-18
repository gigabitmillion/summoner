using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CreditPanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;

    [SerializeField] private Button closeBtn;

    [SerializeField] private GameObject parentObj;

    private void OnEnable()
    {
        if(saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;
        if(soundManager==null) soundManager = SoundManager.Instance;
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            parentObj.SetActive(false);
        });
    }
}
