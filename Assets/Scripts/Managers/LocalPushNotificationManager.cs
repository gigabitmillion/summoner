using System.Collections.Generic;
using UnityEngine;
using System;

/*
[Serializable]
public struct PushNotificationSettings
{
    [Header("タイトル")]
    public string title;
    [Header("メッセージ")]
    public string message;
    [Header("表示するバッジのカウント")]
    public int badgeCount;
    [Header("何秒後に表示するか")]
    public int elapsedTime;

}
*/

public class LocalPushNotificationManager : MonoBehaviour
{
    public static LocalPushNotificationManager Instance { get; private set; }

    /*
    [SerializeField, Header("チャンネルID(なんでもOK)")] private string _channelId = "ChatFriendChannel";
    [SerializeField, Header("チャンネル名(なんでもOK)")] private string _channelName = "DevelopChatFriend";
    [SerializeField, Header("通知の説明文(メモ用なのでユーザーは観ることが出来ない)")] private string _description = "説明文";

    [SerializeField, Header("通知設定リスト")] private List<PushNotificationSettings> _pushNotificationSettingsList;

    private void Start()
    {
        SettingPushNotification();
    }

    */

    private void Awake()
    {
        if (Instance == null) { Instance = this; }
        else { Destroy(gameObject); }// すでに存在する場合は新たに生成されたものを破棄する
    }


    //プッシュ通知を設定する
    public void SettingPushNotification(int t)
    {
        //チャンネルの登録
        LocalPushNotificationController.RegisterChannel("channelId", "channelName", "description"); //

        //通知のクリア
        LocalPushNotificationController.AllClear();

        //プッシュ通知の登録
        LocalPushNotificationController.AddSchedule("きまぐれ幻獣", "放置ボーナスが一杯になりました！", 1, t, "channelId");

        /*
        //プッシュ通知の設定をすべて登録する
        foreach (var setting in _pushNotificationSettingsList)
        {
            LocalPushNotificationController.AddSchedule(setting.title, setting.message, setting.badgeCount, setting.elapsedTime, _channelId);
        }
        */
    }
}