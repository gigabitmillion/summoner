using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Extensions;
using Firebase.Firestore;
using System;
using System.Linq;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance { get; private set; }

    private SaveLoadManager saveLoadManager;

    private FirebaseAuth auth;
    private DatabaseReference databaseReference;
    private FirebaseFirestore db;
    private string userId;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); // すでに存在するインスタンスがある場合、新たなインスタンスを破棄する
    }

    void Start()
    {
        saveLoadManager = SaveLoadManager.Instance;

        // Firebaseの依存関係を確認し、必要なら修正する
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == DependencyStatus.Available)
            {
                // Firebaseが使用可能な状態であれば、Firebaseの機能を初期化する
                InitializeFirebaseFeatures();
            }
            else
            {
                // Firebaseの依存関係が解決できなかった場合はエラーをログに記録
                Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            }
        });
    }

    private void InitializeFirebaseFeatures()
    {
        // ここでFirebaseの機能を初期化する（例：AnalyticsやAuthのセットアップ）

        // Firebaseの依存関係が解決されていることを確認後、このメソッドが呼ばれます。

        // Firebase Authenticationのインスタンスを取得
        auth = FirebaseAuth.DefaultInstance;

        // Firebase Realtime DatabaseのURL。これはFirebaseコンソールから取得したものを指定します。
        string databaseUrl = "https://summoner-c2fb5-default-rtdb.firebaseio.com/";

        // FirebaseDatabaseのインスタンスを取得し、URLを指定します。
        databaseReference = FirebaseDatabase.GetInstance(databaseUrl).RootReference;

        db = FirebaseFirestore.DefaultInstance;

        // 以降、Firebaseの他の機能（例えば、Cloud Firestore, Firebase Storageなど）を
        // 初期化するコードをここに追加できます。

        // 例：ユーザーのサインイン状態を監視する
        //auth.StateChanged += AuthStateChanged;
        //AuthStateChanged(this, null);
    }

    /*
    // Firebase Authの状態変更イベントのハンドラ
    private void AuthStateChanged(object sender, EventArgs eventArgs)
    {
        if (auth.CurrentUser != null)
        {
            // ユーザーがサインインしている場合
            Debug.Log($"User is signed in with UID: {auth.CurrentUser.UserId}");
        }
        else
        {
            // ユーザーがサインアウトしている場合
            Debug.Log("User is signed out.");
        }
    }
    */

    public void GetUserID()
    {
        // Easy Saveを使って保存されたユーザーIDをロードする
        userId = saveLoadManager.LoadUserID();

        if (string.IsNullOrEmpty(userId))
        {
            // ユーザーIDがなければ新しい匿名ユーザーを作成
            auth.SignInAnonymouslyAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    // 匿名サインイン時にエラーが発生した場合はログに記録
                    Debug.LogError("SignInAnonymouslyAsync encountered an error: " + task.Exception);
                    return;
                }

                // タスクが成功した場合は新しいユーザーのIDを取得し保存
                FirebaseUser newUser = task.Result.User;
                userId = newUser.UserId;
                saveLoadManager.SaveUserID(userId);
            });
        }
    }

    public void SubmitScore(int score)
    {
        // ユーザーIDが空でなければスコアをFirebase Databaseに送信

        userId = saveLoadManager.LoadUserID();

        if (!string.IsNullOrEmpty(userId))
        {
            databaseReference.Child("scores").Child(userId).SetValueAsync(score);
        }
    }

    public void GetRankingPercentage(Action<string> callback)
    {
        // "scores"下のデータを非同期で取得し、ランキングのパーセンテージを計算
        databaseReference.Child("scores").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted || task.IsCanceled)
            {
                // データベースの読み込みに失敗した場合はエラーをログに記録
                Debug.LogError("Database read failed: " + task.Exception);
                callback("Error");
                return;
            }

            // 成功した場合、スナップショットから全プレイヤー数と自分よりスコアが高いプレイヤー数を計算
            DataSnapshot snapshot = task.Result;
            int totalPlayers = (int)snapshot.ChildrenCount;
            int betterScores = 0;

            // プレイヤーのスコアを一度だけ読み込む
            if (!snapshot.HasChild(userId))
            {
                callback("User score not found");
                return;
            }
            int playerScore = int.Parse(snapshot.Child(userId).Value.ToString());

            foreach (DataSnapshot childSnapshot in snapshot.Children)
            {
                int currentScore = int.Parse(childSnapshot.Value.ToString());
                if (currentScore > playerScore)
                {
                    betterScores++;
                }
            }
            // ランキングのパーセンテージを計算し、ログに記録
            float rankingPercentage = ((float)(totalPlayers - betterScores - 1) / (totalPlayers - 1)) * 100;
            rankingPercentage = 100 - rankingPercentage;
            if (rankingPercentage < 1) rankingPercentage = 1;

            Debug.Log($"You are in the top {rankingPercentage}% of players.");
            callback($"{(int)Math.Round(rankingPercentage)}%");
        });
    }

    public void UploadToFirestore()
    {
        if (saveLoadManager == null) saveLoadManager = SaveLoadManager.Instance;

        // Ensure the Firestore instance is available
        if (db == null)
        {
            Debug.LogError("Firestore is not initialized.");
            return;
        }

        // ジュエルレベル配列の読み込み
        List<int> jewelLevels = saveLoadManager.LoadJewelLevelList();

        // 合計ジュエルレベルの計算
        int totalJewelLevel = jewelLevels.Sum();

        // SummonedHeartの読み込み
        List<float> summonedHearts = new List<float>();
        for (int i = 0; i < 11; i++)
        {
            summonedHearts.Add((int)(saveLoadManager.LoadSummonedHeart(i)*100f));
        }

        // Create a dictionary to hold the data
        Dictionary<string, object> memoryPanelData = new Dictionary<string, object>()
        {
            {"UserID", saveLoadManager.LoadUserID()},
            {"LastLoginDate", saveLoadManager.LoadLastLoginDate()},

            {"HighScoreEnemyLevel", saveLoadManager.LoadEnemyLvMaxHighScore()},
            {"HighScoreSkip", saveLoadManager.LoadSkipHighScore()},
            {"HighScoreSkip2", saveLoadManager.LoadSkipHighScore2()},
            {"HighScoreSkip3", saveLoadManager.LoadSkipHighScore3()},
            {"HighScoreEnemyLevelHard", saveLoadManager.LoadEnemyLvMaxHighScoreHard()},
            {"HighScoreSkipHard", saveLoadManager.LoadSkipHighScoreHard()},
            {"HighScoreSkip2Hard", saveLoadManager.LoadSkipHighScore2Hard()},
            {"HighScoreSkip3Hard", saveLoadManager.LoadSkipHighScore3Hard()},
            {"HighScoreCoin", saveLoadManager.LoadCoinHighScore()},
            {"HighScoreDamage", saveLoadManager.LoadDamageHighScore()},
            {"PrestigeCount", saveLoadManager.LoadPrestigeCount()},
            {"CrystalSum", saveLoadManager.LoadCrystalSum()},
            {"ChocoSum", saveLoadManager.LoadChocoSum()},
            {"legacy", saveLoadManager.LoadIsLegacy()},
            {"JewelLevels", jewelLevels},
            {"TotalJewelLevel", totalJewelLevel},
            {"SummonedHearts", summonedHearts},

            {"consecutiveLoginDays", saveLoadManager.LoadConsecutiveLoginDays()},
        };

        // Unique document ID, in this case, the user's ID
        string documentId = saveLoadManager.LoadUserID();

        // Reference to the collection where data will be stored
        CollectionReference collectionRef = db.Collection("MemoryPanelData");

        // Upload the data
        collectionRef.Document(documentId).SetAsync(memoryPanelData).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError("Failed to upload memory panel data: " + task.Exception);
            }
            else
            {
                Debug.Log("Memory panel data successfully uploaded.");
            }
        });
    }

    public void GetRankingPercentageFromFirestore(string fieldName, Action<string> callback)
    {
        // Firestoreコレクションからデータを非同期で取得
        db.Collection("MemoryPanelData").GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            // タスクが失敗またはキャンセルされた場合のエラーハンドリング
            if (task.IsFaulted || task.IsCanceled)
            {
                Debug.LogError("Firestore read failed: " + task.Exception);
                callback("Error");  // エラーをコールバックに渡す
                return;
            }

            QuerySnapshot snapshot = task.Result;
            int totalPlayers = snapshot.Count;  // 全プレイヤーの数
            int betterScores = 0;               // ユーザーより高いスコアを持つプレイヤーの数

            // 現在のユーザーのドキュメントを取得
            if (!snapshot.Documents.Any(d => d.Id == userId))
            {
                // ユーザーデータが見つからなかった場合のエラーハンドリング
                Debug.LogError("User data not found in Firestore.");
                callback("User data not found");
                return;
            }

            // 指定されたフィールドがユーザードキュメントに存在するか確認
            DocumentSnapshot userDoc = snapshot.Documents.First(d => d.Id == userId);
            if (!userDoc.ContainsField(fieldName))
            {
                // フィールドが存在しなかった場合のエラーハンドリング
                Debug.LogError($"Field '{fieldName}' not found in user document.");
                callback("Field not found");
                return;
            }

            int playerValue = userDoc.GetValue<int>(fieldName);  // ユーザーのフィールド値を取得

            // 他のプレイヤーのドキュメントを調べてスコアを比較
            foreach (DocumentSnapshot document in snapshot.Documents)
            {
                if (document.ContainsField(fieldName))
                {
                    int currentValue = document.GetValue<int>(fieldName);  // 現在のプレイヤーのスコアを取得
                    if (currentValue > playerValue)
                    {
                        betterScores++;  // ユーザーより高いスコアを持つプレイヤーをカウント
                    }
                }
            }

            // ランキングのパーセンテージを計算
            float rankingPercentage = ((float)(totalPlayers - betterScores - 1) / (totalPlayers - 1)) * 100;
            rankingPercentage = 100 - rankingPercentage;  // 上位パーセンテージを求める
            if (rankingPercentage < 1) rankingPercentage = 1;  // パーセンテージが1未満の場合の処理

            Debug.Log($"You are in the top {rankingPercentage}% for {fieldName}.");
            callback($"{(int)Math.Round(rankingPercentage)}%");
        });
    }
}