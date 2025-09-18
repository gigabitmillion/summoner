using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReviewPanel : MonoBehaviour
{
    private SaveLoadManager saveLoadManager;
    private ReviewRequest reviewRequest;

    [SerializeField] private Button yesBtn;
    [SerializeField] private Button noBtn;

    [SerializeField] private GameObject parentObj;

    private void OnEnable()
    {
        if(saveLoadManager==null) saveLoadManager = SaveLoadManager.Instance;
        if(reviewRequest==null) reviewRequest = ReviewRequest.Instance;
    }

    private void Start()
    {
        yesBtn.onClick.AddListener(() =>
        {
            reviewRequest.SendReviewRequest();
            parentObj.SetActive(false);
        });

        noBtn.onClick.AddListener(() =>
        {
            parentObj.SetActive(false);
        });
    }
}
