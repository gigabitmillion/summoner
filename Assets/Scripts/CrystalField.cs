using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CrystalField : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;

    [SerializeField] private TextMeshProUGUI crystalText;
    [SerializeField] private TextMeshProUGUI crystalText2;
    private int currentCrystal;

    [SerializeField] private GameObject helpInfoObj;
    [SerializeField] private Button helpInfoBtn;
    
    private void Start()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager == null) soundManager = SoundManager.Instance;

        if (saveLoadManager.LoadPrestigeCount()==0 && saveLoadManager.LoadEnemyLvMax() < 10 ) //未転生かつステージ10未満なら非表示
        {
            this.gameObject.SetActive(false);
        }

        helpInfoBtn.onClick.AddListener(() =>
        {
            soundManager.PlaySound(soundManager.kachi);
            saveLoadManager.isActiveHelpInfoPanel = 1;
            helpInfoObj.SetActive(true);
        });


        UpdateCrystalText();
    }

    public void UpdateCrystalText()
    {
        currentCrystal = saveLoadManager.LoadCrystal();
        crystalText.text = $"{currentCrystal}";
        if(crystalText2!=null) crystalText2.text = $"{currentCrystal}";
    }
}