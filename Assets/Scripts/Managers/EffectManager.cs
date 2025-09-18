using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance { get; private set; }

    [SerializeField] private GameObject summonEffectPrefab;

    private Vector3 spawnPosition;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
    }

    public void GenerateSummonEffect(GameObject obj)
    {
        spawnPosition = obj.transform.position;
        spawnPosition.z -= 1;
        GameObject swordEffect = Instantiate(summonEffectPrefab, spawnPosition, Quaternion.identity, this.transform);
        swordEffect.SetActive(true);
        Destroy(swordEffect, 1.0f);
    }
}
