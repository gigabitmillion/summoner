using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeaderBtn : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;

    [SerializeField] private Button settingBtn;
    [SerializeField] private GameObject settingPanel;
    [SerializeField] private Button memoryBtn;
    [SerializeField] private GameObject memoryPanel;

    private bool isPushed;

    private void Start()
    {
        saveLoadManager = SaveLoadManager.Instance;

        settingBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            settingPanel.SetActive(true);
            StartCoroutine(ProtectMesh());
        });

        memoryBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            memoryPanel.SetActive(true);
            StartCoroutine(ProtectMesh());
        });
    }

    private IEnumerator ProtectMesh()
    {
        yield return saveLoadManager.wait2;
        isPushed = false;
    }
}
