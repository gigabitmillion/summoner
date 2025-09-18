using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FinishPanel : MonoBehaviour
{
    [SerializeField] private Button yesBtn;
    [SerializeField] private Button noBtn;

    [SerializeField] private GameObject parentObj;

    private void Start()
    {
        yesBtn.onClick.AddListener(() =>
        {
            // アプリケーション終了
            Application.Quit();
            return;
        });

        noBtn.onClick.AddListener(() =>
        {
            parentObj.SetActive(false);
        });
    }
}
