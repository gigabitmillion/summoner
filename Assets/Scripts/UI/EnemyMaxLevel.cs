using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EnemyMaxLevel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    [SerializeField] private TextMeshProUGUI maxLvText;
    [SerializeField] private GameObject hardText;

    void Start()
    {
        saveLoadManager = SaveLoadManager.Instance;

        maxLvText.text = saveLoadManager.LoadEnemyLvMax().ToString();

        hardText.SetActive(saveLoadManager.LoadIsHardMode());
    }
}
