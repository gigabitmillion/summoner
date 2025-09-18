using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    SaveLoadManager saveLoadManager;

    public AudioClip hit;       //効果音ラボ　パンチの衣擦れ(2)　　Enemy hit
    public AudioClip defeat;    //効果音ラボ　全力で踏み込む　   　Enemy defeat
    public AudioClip fireArrow; //効果音ラボ　火炎魔法1        　　Shot fireArrow
    public AudioClip spawn;     //効果音ラボ　パンチの素振り2  　　Enemy Spawn
    public AudioClip mekuru;    //効果音ラボ　　　　　　　　　　　 スワイプスクリーン
    public AudioClip kachi;     //効果音ラボ　　　　　　　　　　　 アイテム使用時
    public AudioClip summon;    //効果音ラボ  ワープ　　　　　　　 召喚時
    public AudioClip get;       //効果音ラボ  決定ボタンを押す10　 魔石獲得時
    public AudioClip fairy;     //効果音ラボ　ステータス治療　　　 フェアリー登場時
    public AudioClip charge;    //効果音ラボ　体力回復             幻獣の心パネル
    public AudioClip levelup;   //効果音ラボ　決定ボタンを押す26　 レベルアップ

    AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する

        saveLoadManager = SaveLoadManager.Instance;
    }

    private void Start()
    {
        // AudioSourceのComponentを取得
        audioSource = GetComponent<AudioSource>();

        // AudioSourceが取得できなかった場合、新たに追加する
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

    }
    public void PlaySound(AudioClip clip)
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance; // SaveLoadManagerがnullの場合再取得

        if (saveLoadManager.seOn == false) return;

        audioSource.volume = saveLoadManager.seVolume;
        audioSource.PlayOneShot(clip);
    }

    /// <summary>
    /// スライドバー値の変更イベント
    /// </summary>
    /// <param name="newSliderValue">スライドバーの値(自動的に引数に値が入る)</param>
    public void SESliderOnValueChange(float newSliderValue)
    {
        // 音楽の音量をスライドバーの値に変更
        audioSource.volume = newSliderValue;
    }
}