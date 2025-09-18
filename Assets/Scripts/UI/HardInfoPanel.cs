using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HardInfoPanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;

    [SerializeField] private Button closeBtn;

    [SerializeField] private GameObject parentObj;

    private void OnEnable()
    {
        if(saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;

        saveLoadManager.ifActiveHardInfoPanel = true;
    }

    private void Start()
    {
        closeBtn.onClick.AddListener(() =>
        {
            saveLoadManager.ifActiveHardInfoPanel = false;
            saveLoadManager.SaveIfShownHardInfoPanel(true);
            parentObj.SetActive(false);
        });
    }
}
