using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    SaveLoadManager saveLoadManager;

    public AudioClip lostPlace;   //ペリチューン　Lost_Place
    public AudioClip retroBattle; //ペリチューン　RetroRPG_Battle2　ボス10戦
    public AudioClip battleField; //ペリチューン　BattleField5      ボス50戦

    AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
    }

    private void Start()
    {
        saveLoadManager = SaveLoadManager.Instance;

        // AudioSourceのComponentを取得
        audioSource = GetComponent<AudioSource>();

        // AudioSourceが取得できなかった場合、新たに追加する
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }
    public void PlayBGM(AudioClip clip)
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance; // SaveLoadManagerがnullの場合再取得
        if (saveLoadManager.bgmOn == false) return;

        // AudioSourceのComponentを取得
        audioSource = GetComponent<AudioSource>();

        // AudioSourceが取得できなかった場合、新たに追加する
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.volume = saveLoadManager.bgmVolume;
            audioSource.loop = true;
        }

        // 現在再生中のBGMを停止する
        if (audioSource.isPlaying == true) audioSource.Stop();

        audioSource.volume = saveLoadManager.bgmVolume;
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void StopBGM()
    {
        // AudioSourceがnullでないことを確認してBGMストップ
        if (audioSource != null) audioSource.Stop();
    }

    public void CheckAndPlayBGM(AudioClip clip)
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance; // SaveLoadManagerがnullの場合再取得
        if (saveLoadManager.bgmOn == false) return;

        // AudioSourceのComponentを取得
        audioSource = GetComponent<AudioSource>();

        // AudioSourceが取得できなかった場合、新たに追加する
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.volume = saveLoadManager.bgmVolume;
            audioSource.loop = true;
        }

        // すでにBGMが再生中の場合、何もせずにリターン
        if (audioSource.isPlaying) return;

        audioSource.volume = saveLoadManager.bgmVolume;
        audioSource.clip = clip;
        audioSource.Play();
    }



    /// <summary>
    /// スライドバー値の変更イベント
    /// </summary>
    /// <param name="newSliderValue">スライドバーの値(自動的に引数に値が入る)</param>
    public void BGMSliderOnValueChange(float newSliderValue)
    {
        // 音楽の音量をスライドバーの値に変更
        audioSource.volume = newSliderValue;
    }
}