using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FooterBtn : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private SoundManager soundManager;
    private ParamCalculator paramCalculator;

    [SerializeField] private Button[] buffBtn;
    [SerializeField] private Button eventBtn;

    [SerializeField] private GameObject[] info;
    [SerializeField] private GameObject[] buffPanel;
    [SerializeField] private GameObject eventPanel;
    [SerializeField] private GameObject jewelStackObj;

    private bool isPushed;

    private void OnEnable()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;
        if (soundManager==null) soundManager = SoundManager.Instance;
        if (paramCalculator == null) paramCalculator = ParamCalculator.Instance;

        isPushed = false;

        //if (saveLoadManager.LoadPrestigeCount() == 0 && saveLoadManager.LoadEnemyLvMax() < 20) eventBtn.gameObject.SetActive(false);

        SetInActiveBtn();
    }

    void Start()
    {
        for (int i = 0; i < buffBtn.Length; i++)
        {
            int index = i; // Important: create a local copy of the index for the lambda capture
            buffBtn[i].onClick.AddListener(() => PushBuffBtn(index));
        }

        /*
        eventBtn.onClick.AddListener(() =>
        {
            if (isPushed) return;
            isPushed = true;
            eventPanel.SetActive(true);
            StartCoroutine(ProtectMesh());
        });
        */
    }

    private void PushBuffBtn(int index)
    {
        if (isPushed) return;
        isPushed = true;

        soundManager.PlaySound(soundManager.mekuru);
        saveLoadManager.isActiveBuffPanel = index+1;
        buffPanel[index].SetActive(true);
        isPushed = false;
    }

    private void SetInActiveBtn()
    {
        if (saveLoadManager.LoadPrestigeCount() == 0) //転生がまだであれば
        {
            if (saveLoadManager.LoadEnemyLvMax() == 1) //敵レベル1
            {
                for (int i = 0; i < buffBtn.Length; i++) { buffBtn[i].colors = SetButtonColor(buffBtn[i], Color.black, false); }
            }
            else if (saveLoadManager.LoadEnemyLvMax() == 2) //敵レベル2
            {
                for (int i = 1; i < buffBtn.Length; i++) { buffBtn[i].colors = SetButtonColor(buffBtn[i], Color.black, false); }
            }
            else if (saveLoadManager.LoadEnemyLvMax() > 2 && saveLoadManager.LoadEnemyLvMax() < 10) //敵レベル3～9)
            {
                for (int i = 2; i < buffBtn.Length; i++) { buffBtn[i].colors = SetButtonColor(buffBtn[i], Color.black, false); }
            }
            else
            {
                ShowInfo(3, !saveLoadManager.LoadIsBoost()); //ブースト中でなければinfo表示
            }
        }
        else //転生済
        {
            ShowInfo(3, !saveLoadManager.LoadIsBoost()); //ブースト中でなければinfo表示
        }

        //info[0].SetActive(saveLoadManager.fireArrowLv == 1 && saveLoadManager.coin >= paramCalculator.FetchFireArrowCost());
    }

    private ColorBlock SetButtonColor(Button button, Color color, bool interactable)
    {
        ColorBlock colors = button.colors;
        colors.normalColor = color;
        button.interactable = interactable;
        return colors;
    }

    public void ShowInfo(int index, bool boolian)
    {
        info[index].SetActive(boolian);
    }

    private IEnumerator ProtectMesh()
    {
        yield return saveLoadManager.wait2;
        isPushed = false;
    }
}