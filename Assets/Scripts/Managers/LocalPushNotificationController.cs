#if UNITY_ANDROID
using Unity.Notifications.Android;
#endif
#if UNITY_IOS
using Unity.Notifications.iOS;
#endif
using System;

public static class LocalPushNotificationController
{
    // Androidのプッシュ通知用のチャンネルを登録    
    public static void RegisterChannel(string channelId, string title, string description)
    {
#if UNITY_ANDROID
        // チャンネルの登録
        var channel = new AndroidNotificationChannel()
        {
            Id = channelId,                 //idを設定
            Name = title,                   //タイトルを設定
            Importance = Importance.High,   //重要度を設定
            Description = description,      //通知の説明を設定
        };

        //チャンネル設定を登録
        AndroidNotificationCenter.RegisterNotificationChannel(channel);
#endif
    }





    /// 通知をすべてクリア   
    public static void AllClear()
    {
#if UNITY_ANDROID
        // Androidの通知をすべて削除
        AndroidNotificationCenter.CancelAllScheduledNotifications();
        AndroidNotificationCenter.CancelAllNotifications();
#endif
#if UNITY_IOS
        // iOSの通知をすべて削除
        iOSNotificationCenter.RemoveAllScheduledNotifications();
        iOSNotificationCenter.RemoveAllDeliveredNotifications();
        // バッジを消去
        iOSNotificationCenter.ApplicationBadge = 0;
#endif
    }





    // プッシュ通知を登録   
    public static void AddSchedule(string title, string message, int badgeCount, int elapsedTime, string channelId)
    {
#if UNITY_ANDROID
        SetAndroidNotification(title, message, badgeCount, elapsedTime, channelId);
#endif
#if UNITY_IOS
        SetIOSNotification(title, message, badgeCount, elapsedTime);
#endif
    }



#if UNITY_IOS
    // 通知を登録(iOS)
    static private void SetIOSNotification(string title, string message, int badgeCount, int elapsedTime)
    {
        // 通知を作成
        iOSNotificationCenter.ScheduleNotification(new iOSNotification()
        {
            Identifier = $"_notification_{badgeCount}",
            Title = title,
            Body = message,
            ShowInForeground = false,
            Badge = badgeCount,
            Trigger = new iOSNotificationTimeIntervalTrigger()
            {
                TimeInterval = new TimeSpan(0, 0, elapsedTime),
                Repeats = false
            }
        });
    }
#endif



#if UNITY_ANDROID

    // 通知を登録(Android)   
    static private void SetAndroidNotification(string title, string message, int badgeCount, int elapsedTime, string cannelId)
    {
        // 通知を作成
        var notification = new AndroidNotification
        {
            Title = title,          //タイトルを設定
            Text = message,         //メッセージの内容を設定
            Number = badgeCount,    //バッジの数を設定(アプリアイコンに表示される)

            //Androidのアイコンを設定
            SmallIcon = "small_icon",
            LargeIcon = "large_icon",
            FireTime = DateTime.Now.AddSeconds(elapsedTime) //通知を表示する時間を設定
        };

        // 通知を送信
        AndroidNotificationCenter.SendNotification(notification, cannelId);

    }
#endif
}