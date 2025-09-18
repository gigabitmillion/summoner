using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffPanelManager : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;

    [SerializeField] private GameObject[] buffPanel;
    private int isActiveBuffPanel;

    private void OnEnable()
    {
        if (saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;

        isActiveBuffPanel = saveLoadManager.isActiveBuffPanel;

        for (int i = 1; i < 5; i++)
        {
            if (i == isActiveBuffPanel) buffPanel[i-1].SetActive(true);
            else buffPanel[i-1].SetActive(false);
        }
    }
}
